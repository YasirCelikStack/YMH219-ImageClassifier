using System.Diagnostics;
using ImageClassifier.Data;
using Microsoft.ML;

namespace ImageClassifier.ML
{
    /// <summary>
    /// Genel tanıma modu: ImageNet'te önceden eğitilmiş MobileNetV2 (ONNX) modelini
    /// ML.NET'in ApplyOnnxModel dönüşümüyle çalıştırır. 1000 kategori tanır
    /// (hayvanlar, araçlar, yiyecekler, eşyalar...). Bu model eğitilmez, sadece tüketilir.
    /// </summary>
    public sealed class ImageNetClassifierService : IImageClassifier
    {
        /// <summary>Kaç sınıfın olasılığı gösterilsin (1000'in hepsi değil).</summary>
        public const int TopK = 5;

        private readonly MLContext _ml = new();
        private readonly object _lock = new();
        private PredictionEngine<ImageNetInput, ImageNetOutput>? _engine;
        private List<string> _labels = new();

        public string Name => "Genel tanıma (ImageNet, 1000 sınıf)";
        public bool IsLoaded => _engine != null;
        public IReadOnlyList<string> Labels => _labels;
        public string StatusText => IsLoaded ? "Genel model hazır · 1000 sınıf" : "Genel model yüklenemedi";

        public static string DefaultFolder => Path.Combine(AppContext.BaseDirectory, "PretrainedModels");

        /// <summary>
        /// ONNX modelini ve etiket listesini yükler.
        /// Sorun olursa <see cref="ModelLoadException"/> fırlatır.
        /// </summary>
        public void Load(string folder)
        {
            string modelFile = Path.Combine(folder, "mobilenetv2-12.onnx");
            string labelsFile = Path.Combine(folder, "imagenet_labels.txt");

            if (!File.Exists(modelFile) || !File.Exists(labelsFile))
                throw new ModelLoadException(
                    "Genel tanıma modeli bulunamadı.\n\nBeklenen dosyalar:\n" +
                    $"{modelFile}\n{labelsFile}");

            // Her satırdaki ilk ad yeterli: "sports car, sport car" → "sports car"
            var labels = File.ReadAllLines(labelsFile)
                .Where(l => l.Trim().Length > 0)
                .Select(l => l.Split(',')[0].Trim())
                .ToList();

            try
            {
                // ONNX modelini ML.NET hattına bağla. Girdi boyutu sabit verilir (1 resim).
                var shapes = new Dictionary<string, int[]>
                {
                    ["input"] = new[] { 1, 3, ImageNetInput.Size, ImageNetInput.Size }
                };
                var pipeline = _ml.Transforms.ApplyOnnxModel(
                    outputColumnName: "output", inputColumnName: "input",
                    modelFile: modelFile, shapeDictionary: shapes);

                // ONNX dönüşümü eğitilmez; Fit sadece şemayı kurar, boş veri yeterli
                var empty = _ml.Data.LoadFromEnumerable(new List<ImageNetInput>());
                ITransformer model = pipeline.Fit(empty);
                var engine = _ml.Model.CreatePredictionEngine<ImageNetInput, ImageNetOutput>(model);

                lock (_lock)
                {
                    _engine?.Dispose();
                    _engine = engine;
                    _labels = labels;
                }
            }
            catch (Exception ex)
            {
                throw new ModelLoadException(
                    "Genel tanıma modeli açılamadı (ONNX Runtime yüklenemedi ya da dosya bozuk).\n\n" +
                    "Ayrıntı: " + ex.Message, ex);
            }
        }

        public PredictionResult Predict(string imagePath)
        {
            byte[] bytes = ImageFileValidator.ReadValidatedBytes(imagePath);

            float[] tensor;
            try
            {
                tensor = ImageNetPreprocessor.ToTensor(bytes, ImageNetInput.Size);
            }
            catch (Exception ex) when (ex is ArgumentException or OutOfMemoryException
                                           or System.Runtime.InteropServices.ExternalException)
            {
                throw new InvalidImageException("Resim çözülemedi (bozuk ya da desteklenmeyen biçim).", ex);
            }

            var watch = Stopwatch.StartNew();
            ImageNetOutput output;
            lock (_lock)
            {
                if (_engine == null)
                    throw new ModelLoadException("Genel tanıma modeli yüklenmedi.");
                output = _engine.Predict(new ImageNetInput { Pixels = tensor });
            }
            watch.Stop();

            float[] probabilities = ImageNetPreprocessor.Softmax(output.Scores);
            var top = probabilities
                .Select((p, i) => new ClassScore(i < _labels.Count ? _labels[i] : $"sınıf {i}", p))
                .OrderByDescending(s => s.Probability)
                .Take(TopK)
                .ToList();

            return new PredictionResult(imagePath, top[0].Label, top[0].Probability, top, watch.Elapsed);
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
}
