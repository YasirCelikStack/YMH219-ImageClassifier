using System.Diagnostics;
using ImageClassifier.Data;
using Microsoft.ML;

namespace ImageClassifier.ML
{
    /// <summary>
    /// Eğitilmiş modeli yükler ve tahmin yapar (modeli "tüketir").
    /// </summary>
    public sealed class ImageClassifierService : IDisposable
    {
        private readonly MLContext _ml = new();
        private readonly object _lock = new();   // PredictionEngine çok iş parçacıklı güvenli değil
        private PredictionEngine<ModelInput, ModelOutput>? _engine;

        public ModelInfo? Info { get; private set; }
        public bool IsLoaded => _engine != null;

        /// <summary>Modelin bildiği sınıflar (Score sırasıyla).</summary>
        public IReadOnlyList<string> Labels => Info?.Labels ?? (IReadOnlyList<string>)Array.Empty<string>();

        /// <summary>
        /// model.zip dosyasını yükler. Dosya yoksa ya da bozuksa
        /// <see cref="ModelLoadException"/> fırlatır.
        /// </summary>
        public void Load(ModelPaths paths)
        {
            if (!File.Exists(paths.ModelFile))
                throw new ModelLoadException(
                    "Eğitilmiş model bulunamadı.\nÖnce 'Eğitim' sekmesinden modeli eğitin.\n\n" +
                    $"Aranan dosya: {paths.ModelFile}");

            PredictionEngine<ModelInput, ModelOutput> engine;
            try
            {
                ITransformer model = _ml.Model.Load(paths.ModelFile, out _);
                engine = _ml.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);
            }
            catch (Exception ex)
            {
                throw new ModelLoadException(
                    "Model dosyası açılamadı (bozuk ya da farklı bir sürümle kaydedilmiş olabilir).\n" +
                    "Modeli yeniden eğitmeyi deneyin.\n\nAyrıntı: " + ex.Message, ex);
            }

            lock (_lock)
            {
                _engine?.Dispose();
                _engine = engine;
                Info = ModelInfo.TryLoad(paths.InfoFile);
            }
        }

        /// <summary>Tek bir resim dosyası için tahmin.</summary>
        public PredictionResult Predict(string imagePath)
        {
            // Dosyayı önce doğrula: yoksa/bozuksa InvalidImageException
            byte[] bytes = ImageFileValidator.ReadValidatedBytes(imagePath);

            ModelOutput output;
            var watch = Stopwatch.StartNew();
            lock (_lock)
            {
                if (_engine == null)
                    throw new ModelLoadException("Model yüklenmedi. Önce modeli eğitin ya da yükleyin.");

                try
                {
                    output = _engine.Predict(new ModelInput { Image = bytes, ImagePath = imagePath });
                }
                catch (Exception ex)
                {
                    // TensorFlow resmi çözemezse (ör. bozuk JPEG) buraya düşer
                    throw new InvalidImageException("Resim modele verilemedi: " + ex.Message, ex);
                }
            }
            watch.Stop();

            return BuildResult(imagePath, output, watch.Elapsed);
        }

        /// <summary>
        /// Bir klasördeki tüm resimleri tahmin eder. Alt klasör adı modelin bildiği
        /// bir etiketse onu "gerçek etiket" kabul eder (doğruluk hesaplamak için).
        /// Hatalı dosyalar atlanmaz, hata mesajıyla listeye eklenir.
        /// </summary>
        public List<BatchItem> PredictFolder(string folder, IProgress<(int done, int total)>? progress = null)
        {
            if (!Directory.Exists(folder))
                throw new DirectoryNotFoundException($"Klasör bulunamadı:\n{folder}");

            var files = Directory.EnumerateFiles(folder, "*.*", SearchOption.AllDirectories)
                .Where(ImageFileValidator.HasSupportedExtension)
                .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var known = new HashSet<string>(Labels, StringComparer.OrdinalIgnoreCase);
            var results = new List<BatchItem>(files.Count);

            for (int i = 0; i < files.Count; i++)
            {
                string file = files[i];
                string parent = Path.GetFileName(Path.GetDirectoryName(file)) ?? "";
                string? actual = known.Contains(parent) ? parent : null;

                try
                {
                    results.Add(new BatchItem(Predict(file), file, actual, null));
                }
                catch (InvalidImageException ex)
                {
                    results.Add(new BatchItem(null, file, actual, ex.Message));
                }

                progress?.Report((i + 1, files.Count));
            }
            return results;
        }

        /// <summary>
        /// Modelin ham çıktısını (Score dizisi) etiketlerle eşleştirip sıralar.
        /// </summary>
        private PredictionResult BuildResult(string path, ModelOutput output, TimeSpan duration)
        {
            float[] score = output.Score;
            var labels = Labels;
            List<ClassScore> scores;

            if (labels.Count == score.Length && score.Length > 0)
            {
                scores = score.Select((p, i) => new ClassScore(labels[i], p))
                              .OrderByDescending(s => s.Probability)
                              .ToList();

                // Güvenlik kontrolü: en yüksek skor modelin tahminiyle aynı sınıfı göstermeli
                if (!string.Equals(scores[0].Label, output.PredictedLabel, StringComparison.Ordinal))
                    scores = new List<ClassScore> { new(output.PredictedLabel, score.Max()) };
            }
            else
            {
                // Etiket listesi yok/uyuşmuyor: sadece tahmin ve en yüksek skoru göster
                scores = new List<ClassScore> { new(output.PredictedLabel, score.Length > 0 ? score.Max() : 0f) };
            }

            return new PredictionResult(path, output.PredictedLabel, scores[0].Probability, scores, duration);
        }

        public void Dispose()
        {
            lock (_lock)
            {
                _engine?.Dispose();
                _engine = null;
            }
        }
    }

    /// <summary>Model bulunamadığında/açılamadığında fırlatılır.</summary>
    public class ModelLoadException : Exception
    {
        public ModelLoadException(string message) : base(message) { }
        public ModelLoadException(string message, Exception inner) : base(message, inner) { }
    }
}
