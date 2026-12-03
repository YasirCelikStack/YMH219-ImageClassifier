using System.Diagnostics;
using System.Net;
using System.Text;
using ImageClassifier.Data;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms;
using Microsoft.ML.Vision;

namespace ImageClassifier.ML
{
    /// <summary>
    /// ML.NET ile görüntü sınıflandırma modelini KODLA eğitir.
    ///
    /// Yöntem: transfer learning. ImageNet'te önceden eğitilmiş MobileNetV2 ağı
    /// resimlerden özellik (bottleneck) çıkarır; biz sadece en son katmanı kendi
    /// kategorilerimiz için eğitiriz. Bu sayede 200 resimle bile iyi sonuç alınır.
    /// </summary>
    public sealed class ModelTrainer
    {
        private readonly ModelPaths _paths;

        public ModelTrainer(ModelPaths paths)
        {
            _paths = paths;
        }

        /// <summary>
        /// Modeli eğitir, test setinde ölçer ve diske kaydeder.
        /// Uzun sürer: arayüz donmasın diye arka planda (Task.Run) çağrılmalı.
        /// </summary>
        public TrainingReport Train(DatasetInfo dataset, TrainingSettings settings,
                                    IProgress<TrainingProgress>? progress = null)
        {
            try
            {
                return TrainCore(dataset, settings, progress);
            }
            catch (Exception ex) when (IsTensorFlowLoadError(ex))
            {
                throw new TrainingException(
                    "TensorFlow kütüphanesi yüklenemedi.\n\n" +
                    "• Proje 64 bit (x64) çalışmalı (csproj'da PlatformTarget=x64 var).\n" +
                    "• Bilgisayarda 'Microsoft Visual C++ Redistributable (x64)' kurulu olmalı.\n\n" +
                    "Ayrıntı: " + ex.Message, ex);
            }
            catch (Exception ex) when (IsDownloadError(ex))
            {
                throw new TrainingException(
                    "Önceden eğitilmiş MobileNetV2 ağı indirilemedi.\n" +
                    "İlk eğitimde internet bağlantısı gerekir (sonra önbellekten kullanılır).\n\n" +
                    "Ayrıntı: " + ex.Message, ex);
            }
        }

        private TrainingReport TrainCore(DatasetInfo dataset, TrainingSettings settings,
                                         IProgress<TrainingProgress>? progress)
        {
            var watch = Stopwatch.StartNew();
            Directory.CreateDirectory(_paths.Folder);
            Directory.CreateDirectory(_paths.WorkspaceFolder);

            // Aynı seed → aynı karıştırma ve bölme → tekrarlanabilir sonuç
            var ml = new MLContext(seed: settings.Seed);

            // 1) Resim listesini IDataView'e çevir ve karıştır
            progress?.Report(new(TrainingPhase.Preparing, 0, 0, $"Veri seti yüklendi: {dataset.Summary}"));
            IDataView allImages = ml.Data.LoadFromEnumerable(dataset.Images);
            allImages = ml.Data.ShuffleRows(allImages, seed: settings.Seed);

            // 2) Ön işleme:
            //    - Label (metin) → LabelAsKey (sayı). ByValue: alfabetik sıra.
            //    - ImagePath → Image (dosyanın ham baytları)
            var preprocessing = ml.Transforms.Conversion
                .MapValueToKey(outputColumnName: "LabelAsKey", inputColumnName: "Label",
                               keyOrdinality: ValueToKeyMappingEstimator.KeyOrdinality.ByValue)
                .Append(ml.Transforms.LoadRawImageBytes(outputColumnName: "Image",
                                                        imageFolder: null,
                                                        inputColumnName: "ImagePath"));
            IDataView prepared = preprocessing.Fit(allImages).Transform(allImages);

            // Score dizisindeki sınıf sırası = anahtar sırası; bunu kaydedeceğiz
            List<string> labels = ReadKeyLabels(prepared, dataset);

            // 3) %80 eğitim / %20 test
            var split = ml.Data.TrainTestSplit(prepared, testFraction: settings.TestFraction, seed: settings.Seed);
            int testCount = CountRows(split.TestSet);
            int trainCount = dataset.ImageCount - testCount;
            progress?.Report(new(TrainingPhase.Preparing, 0, 0,
                $"Eğitim: {trainCount} resim, test: {testCount} resim. Etiketler: {string.Join(", ", labels)}"));

            // 4) Eğitici: MobileNetV2 üzerine transfer learning
            var options = new ImageClassificationTrainer.Options
            {
                FeatureColumnName = "Image",
                LabelColumnName = "LabelAsKey",
                Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
                Epoch = settings.Epochs,
                BatchSize = settings.BatchSize,
                LearningRate = settings.LearningRate,
                ValidationSet = split.TestSet,
                WorkspacePath = _paths.WorkspaceFolder,
                MetricsCallback = metrics => ReportMetrics(metrics, settings, dataset.ImageCount, progress)
            };

            progress?.Report(new(TrainingPhase.Bottleneck, 0, dataset.ImageCount,
                "Eğitim başladı (ilk seferde MobileNetV2 ağı internetten indirilir)..."));

            var trainer = ml.MulticlassClassification.Trainers.ImageClassification(options);
            ITransformer trainerModel = trainer.Fit(split.TrainSet);

            // 5) Test setinde ölç (model bu resimleri eğitimde hiç görmedi)
            progress?.Report(new(TrainingPhase.Evaluating, 0, 0, "Test setinde değerlendiriliyor..."));
            IDataView scoredTest = trainerModel.Transform(split.TestSet);
            var metrics = ml.MulticlassClassification.Evaluate(scoredTest,
                labelColumnName: "LabelAsKey", scoreColumnName: "Score", predictedLabelColumnName: "PredictedLabel");

            // 6) Tahmin sonucunu (anahtar) tekrar metne çeviren adımı ekle ve kaydet
            var keyToText = ml.Transforms.Conversion
                .MapKeyToValue(outputColumnName: "PredictedLabel", inputColumnName: "PredictedLabel")
                .Fit(scoredTest);
            var fullModel = new TransformerChain<ITransformer>(trainerModel, keyToText);

            progress?.Report(new(TrainingPhase.Saving, 0, 0, "Model kaydediliyor..."));
            ml.Model.Save(fullModel, split.TrainSet.Schema, _paths.ModelFile);

            watch.Stop();
            var info = new ModelInfo
            {
                Labels = labels,
                TrainedAt = DateTime.Now,
                Architecture = "MobileNetV2 (transfer learning)",
                Epochs = settings.Epochs,
                TrainImageCount = trainCount,
                TestImageCount = testCount,
                DurationSeconds = watch.Elapsed.TotalSeconds,
                Accuracy = metrics.MicroAccuracy,
                MacroAccuracy = metrics.MacroAccuracy,
                LogLoss = metrics.LogLoss,
                DatasetFolder = dataset.Folder
            };
            info.Save(_paths.InfoFile);

            var perClass = BuildPerClass(metrics.ConfusionMatrix, labels);
            string table = FormatConfusionTable(metrics.ConfusionMatrix, labels);

            progress?.Report(new(TrainingPhase.Done, 1, 1,
                $"Bitti: {watch.Elapsed.TotalSeconds:0} sn, test doğruluğu %{metrics.MicroAccuracy * 100:0.#}"));

            return new TrainingReport(info, perClass, table);
        }

        /// <summary>
        /// MapValueToKey'in oluşturduğu anahtar → etiket listesini şemadan okur.
        /// Okunamazsa alfabetik sıralamaya döner (ByValue ile aynı sonuç).
        /// </summary>
        private static List<string> ReadKeyLabels(IDataView prepared, DatasetInfo dataset)
        {
            try
            {
                VBuffer<ReadOnlyMemory<char>> keys = default;
                prepared.Schema["LabelAsKey"].Annotations.GetValue("KeyValues", ref keys);
                var list = keys.DenseValues().Select(k => k.ToString()).ToList();
                if (list.Count == dataset.CategoryCount)
                    return list;
            }
            catch (Exception)
            {
                // Aşağıdaki yedek yönteme düş
            }
            return dataset.CountsPerLabel.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList();
        }

        private static int CountRows(IDataView data)
        {
            long? count = data.GetRowCount();
            if (count.HasValue) return (int)count.Value;

            // Satır sayısı önceden bilinmiyorsa tek tek say (sadece Label sütununu okuyarak)
            int n = 0;
            using var cursor = data.GetRowCursor(new[] { data.Schema["Label"] });
            while (cursor.MoveNext()) n++;
            return n;
        }

        /// <summary>ML.NET'in eğitim sırasında gönderdiği ölçümleri arayüze iletir.</summary>
        private static void ReportMetrics(ImageClassificationTrainer.ImageClassificationMetrics m,
                                          TrainingSettings settings, int imageCount,
                                          IProgress<TrainingProgress>? progress)
        {
            if (progress == null) return;

            if (m.Train != null)
            {
                // Son katmanın eğitimi: her epoch için bir satır
                progress.Report(new(TrainingPhase.Training, m.Train.Epoch + 1, settings.Epochs, m.ToString() ?? ""));
            }
            else if (m.Bottleneck != null)
            {
                // Özellik çıkarma: her resim için bir satır
                progress.Report(new(TrainingPhase.Bottleneck, m.Bottleneck.Index + 1, imageCount, m.ToString() ?? ""));
            }
        }

        private static List<ClassMetric> BuildPerClass(ConfusionMatrix cm, IReadOnlyList<string> labels)
        {
            var list = new List<ClassMetric>();
            for (int i = 0; i < cm.NumberOfClasses && i < labels.Count; i++)
            {
                int testCount = (int)cm.Counts[i].Sum();
                list.Add(new ClassMetric(labels[i], cm.PerClassPrecision[i], cm.PerClassRecall[i], testCount));
            }
            return list;
        }

        /// <summary>
        /// Karışıklık matrisi: satır = gerçek sınıf, sütun = tahmin.
        /// Köşegen doğru tahminlerdir.
        /// </summary>
        private static string FormatConfusionTable(ConfusionMatrix cm, IReadOnlyList<string> labels)
        {
            int n = Math.Min(cm.NumberOfClasses, labels.Count);
            var names = labels.Take(n).Select(l => Shorten(LabelNames.ToDisplay(l), 11)).ToList();
            const int w = 12;

            var sb = new StringBuilder();
            sb.Append("Gerçek \\ Tahmin".PadRight(16));
            foreach (var name in names) sb.Append(name.PadLeft(w));
            sb.AppendLine();

            for (int r = 0; r < n; r++)
            {
                sb.Append(names[r].PadRight(16));
                for (int c = 0; c < n; c++)
                    sb.Append(((int)cm.Counts[r][c]).ToString().PadLeft(w));
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private static string Shorten(string s, int max) => s.Length <= max ? s : s[..max];

        private static bool IsTensorFlowLoadError(Exception ex) =>
            ex is DllNotFoundException or BadImageFormatException ||
            (ex is TypeInitializationException && ex.ToString().Contains("tensorflow", StringComparison.OrdinalIgnoreCase)) ||
            (ex.InnerException != null && IsTensorFlowLoadError(ex.InnerException));

        private static bool IsDownloadError(Exception ex) =>
            ex is HttpRequestException or WebException ||
            (ex.InnerException != null && IsDownloadError(ex.InnerException));
    }

    /// <summary>Eğitim, anlaşılır bir nedenle başarısız olduğunda fırlatılır.</summary>
    public class TrainingException : Exception
    {
        public TrainingException(string message, Exception inner) : base(message, inner) { }
    }
}
