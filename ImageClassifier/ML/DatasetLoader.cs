using ImageClassifier.Data;

namespace ImageClassifier.ML
{
    /// <summary>
    /// Veri seti klasörünü tarar. Beklenen düzen:
    /// <code>
    /// Dataset/
    ///   daisy/   *.jpg
    ///   roses/   *.jpg
    ///   ...
    /// </code>
    /// Her alt klasörün adı, içindeki resimlerin etiketidir.
    /// </summary>
    public static class DatasetLoader
    {
        /// <summary>Eğitime alınması için bir kategoride olması gereken en az resim sayısı.</summary>
        public const int MinImagesPerCategory = 5;

        /// <summary>En az kaç kategori olmalı (föy: en az iki).</summary>
        public const int MinCategories = 2;

        /// <summary>
        /// Klasörü tarayıp veri setini döndürür. Eğitime uygun değilse
        /// <see cref="DatasetException"/> fırlatır.
        /// </summary>
        public static DatasetInfo Load(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                throw new DatasetException($"Veri seti klasörü bulunamadı:\n{folder}");

            var images = new List<ImageData>();
            var counts = new SortedDictionary<string, int>(StringComparer.Ordinal);
            var skipped = new List<string>();

            foreach (var dir in Directory.GetDirectories(folder).OrderBy(d => d, StringComparer.Ordinal))
            {
                string label = Path.GetFileName(dir);
                var files = Directory.GetFiles(dir)
                    .Where(ImageFileValidator.HasSupportedExtension)
                    .OrderBy(f => f, StringComparer.Ordinal)
                    .ToList();

                if (files.Count < MinImagesPerCategory)
                {
                    skipped.Add($"{label} ({files.Count} resim)");
                    continue;
                }

                counts[label] = files.Count;
                images.AddRange(files.Select(f => new ImageData(f, label)));
            }

            if (counts.Count < MinCategories)
            {
                string msg = $"Eğitim için en az {MinCategories} kategori gerekli " +
                             $"(her birinde en az {MinImagesPerCategory} resim).\n" +
                             $"Bulunan uygun kategori sayısı: {counts.Count}.\n\n" +
                             "Klasör düzeni: VeriSeti\\<kategori adı>\\resimler";
                if (skipped.Count > 0)
                    msg += "\n\nAz resim olduğu için atlananlar: " + string.Join(", ", skipped);
                throw new DatasetException(msg);
            }

            return new DatasetInfo(folder, images, counts, skipped);
        }
    }

    /// <summary>Taranan veri setinin özeti.</summary>
    public sealed record DatasetInfo(
        string Folder,
        IReadOnlyList<ImageData> Images,
        IReadOnlyDictionary<string, int> CountsPerLabel,
        IReadOnlyList<string> SkippedCategories)
    {
        public int CategoryCount => CountsPerLabel.Count;
        public int ImageCount => Images.Count;

        public string Summary =>
            $"{CategoryCount} kategori, {ImageCount} resim: " +
            string.Join(", ", CountsPerLabel.Select(kv => $"{LabelNames.ToDisplay(kv.Key)} {kv.Value}"));
    }

    /// <summary>Veri seti eğitime uygun olmadığında fırlatılır.</summary>
    public class DatasetException : Exception
    {
        public DatasetException(string message) : base(message) { }
    }
}
