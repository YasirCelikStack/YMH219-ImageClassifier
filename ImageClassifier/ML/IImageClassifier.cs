namespace ImageClassifier.ML
{
    /// <summary>
    /// Bir resmi sınıflandırabilen her model için ortak arayüz.
    /// Form ve toplu tahmin, hangi modelin kullanıldığını bilmeden bu arayüz
    /// üzerinden çalışır (çok biçimlilik / polymorphism).
    /// </summary>
    public interface IImageClassifier : IDisposable
    {
        /// <summary>Arayüzde gösterilecek kısa ad.</summary>
        string Name { get; }

        /// <summary>Model kullanıma hazır mı?</summary>
        bool IsLoaded { get; }

        /// <summary>Modelin bildiği sınıflar.</summary>
        IReadOnlyList<string> Labels { get; }

        /// <summary>Üst bardaki durum etiketi için kısa özet.</summary>
        string StatusText { get; }

        /// <summary>
        /// Resim dosyasını sınıflandırır. Dosya geçersizse
        /// <see cref="InvalidImageException"/>, model yoksa <see cref="ModelLoadException"/> fırlatır.
        /// </summary>
        PredictionResult Predict(string imagePath);
    }
}
