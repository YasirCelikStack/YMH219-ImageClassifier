namespace ImageClassifier.ML
{
    /// <summary>
    /// Veri setindeki İngilizce klasör adlarını arayüzde Türkçe göstermek için.
    /// Bilinmeyen bir etiket (ör. kendi veri setiniz) olduğu gibi gösterilir.
    /// </summary>
    public static class LabelNames
    {
        private static readonly Dictionary<string, string> Turkish = new(StringComparer.OrdinalIgnoreCase)
        {
            ["daisy"] = "Papatya",
            ["dandelion"] = "Karahindiba",
            ["roses"] = "Gül",
            ["sunflowers"] = "Ayçiçeği",
            ["tulips"] = "Lale",
            ["siamese cat"] = "Siyam kedisi",
            ["tabby cat"] = "Tekir kedi",
            ["tiger"] = "Kaplan",
            ["zebra"] = "Zebra",
        };

        public static string ToDisplay(string label) =>
            Turkish.TryGetValue(label, out var tr) ? tr : label;

        /// <summary>Ör. "Gül (roses)" — sözlükte yoksa sadece etiketin kendisi.</summary>
        public static string ToDisplayWithOriginal(string label) =>
            Turkish.TryGetValue(label, out var tr) ? $"{tr} ({label})" : label;
    }
}
