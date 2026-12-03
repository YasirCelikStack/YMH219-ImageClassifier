namespace ImageClassifier.ML
{
    /// <summary>
    /// Model dosyalarının nerede tutulacağını tek yerde toplar.
    /// Varsayılan: uygulamanın yanında "Model" klasörü.
    /// </summary>
    public sealed class ModelPaths
    {
        public string Folder { get; }

        /// <summary>Eğitilen ML.NET modeli.</summary>
        public string ModelFile => Path.Combine(Folder, "model.zip");

        /// <summary>Model hakkında bilgi (etiket sırası, doğruluk, tarih...).</summary>
        public string InfoFile => Path.Combine(Folder, "model-info.json");

        /// <summary>TensorFlow'un ara dosyaları (önceden eğitilmiş ağ, önbellekler).</summary>
        public string WorkspaceFolder => Path.Combine(Folder, "workspace");

        public ModelPaths(string folder)
        {
            Folder = folder;
        }

        public static ModelPaths Default() =>
            new(Path.Combine(AppContext.BaseDirectory, "Model"));

        public bool ModelExists => File.Exists(ModelFile);
    }
}
