using System.Text.Json;

namespace ImageClassifier.ML
{
    /// <summary>
    /// Eğitilen modelle birlikte kaydedilen bilgiler (model-info.json).
    /// En önemlisi <see cref="Labels"/>: modelin Score dizisindeki sınıf sırası.
    /// </summary>
    public sealed class ModelInfo
    {
        /// <summary>Score[i] → Labels[i]</summary>
        public List<string> Labels { get; set; } = new();

        public DateTime TrainedAt { get; set; }
        public string Architecture { get; set; } = "";
        public int Epochs { get; set; }
        public int TrainImageCount { get; set; }
        public int TestImageCount { get; set; }
        public double DurationSeconds { get; set; }

        /// <summary>Test setinde doğru tahmin oranı (0-1).</summary>
        public double Accuracy { get; set; }

        /// <summary>Sınıf başına doğrulukların ortalaması (0-1).</summary>
        public double MacroAccuracy { get; set; }

        public double LogLoss { get; set; }
        public string DatasetFolder { get; set; } = "";

        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        public void Save(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
        }

        /// <summary>Dosya yoksa ya da bozuksa null döner (uygulama yine de çalışır).</summary>
        public static ModelInfo? TryLoad(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                return JsonSerializer.Deserialize<ModelInfo>(File.ReadAllText(path));
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        public string Summary =>
            $"{Labels.Count} sınıf · doğruluk %{Accuracy * 100:0.#} · " +
            $"{TrainImageCount} eğitim / {TestImageCount} test resmi · {TrainedAt:dd.MM.yyyy HH:mm}";
    }
}
