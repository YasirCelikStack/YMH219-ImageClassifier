namespace ImageClassifier.ML
{
    /// <summary>
    /// Bir klasördeki tüm resimleri verilen modelle tahmin eder.
    /// Hangi model olduğu önemli değil: <see cref="IImageClassifier"/> yeter.
    /// </summary>
    public static class BatchPredictor
    {
        /// <summary>
        /// Alt klasör adı modelin bildiği bir etiketse onu "gerçek etiket" kabul eder
        /// (doğruluk hesaplamak için). Hatalı dosyalar atlanmaz, hata mesajıyla listeye eklenir.
        /// </summary>
        public static List<BatchItem> PredictFolder(IImageClassifier classifier, string folder,
                                                    IProgress<(int done, int total)>? progress = null)
        {
            if (!Directory.Exists(folder))
                throw new DirectoryNotFoundException($"Klasör bulunamadı:\n{folder}");

            var files = Directory.EnumerateFiles(folder, "*.*", SearchOption.AllDirectories)
                .Where(ImageFileValidator.HasSupportedExtension)
                .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var known = new HashSet<string>(classifier.Labels, StringComparer.OrdinalIgnoreCase);
            var results = new List<BatchItem>(files.Count);

            for (int i = 0; i < files.Count; i++)
            {
                string file = files[i];
                string parent = Path.GetFileName(Path.GetDirectoryName(file)) ?? "";
                string? actual = known.Contains(parent) ? parent : null;

                try
                {
                    results.Add(new BatchItem(classifier.Predict(file), file, actual, null));
                }
                catch (InvalidImageException ex)
                {
                    results.Add(new BatchItem(null, file, actual, ex.Message));
                }

                progress?.Report((i + 1, files.Count));
            }
            return results;
        }
    }
}
