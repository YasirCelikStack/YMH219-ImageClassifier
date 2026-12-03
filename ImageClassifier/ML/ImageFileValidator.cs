namespace ImageClassifier.ML
{
    /// <summary>
    /// Bir dosyanın modelin okuyabileceği bir resim olup olmadığını kontrol eder.
    /// Sadece uzantıya güvenmez, dosyanın ilk baytlarına (imzasına) da bakar.
    /// </summary>
    public static class ImageFileValidator
    {
        /// <summary>Desteklenen uzantılar (TensorFlow'un çözebildiği biçimler).</summary>
        public static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

        /// <summary>OpenFileDialog için filtre metni.</summary>
        public const string DialogFilter =
            "Resim dosyaları (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tüm dosyalar (*.*)|*.*";

        /// <summary>Bu kadar büyük dosyalar reddedilir (yanlışlıkla seçilen dev dosyalara karşı).</summary>
        public const long MaxFileSizeBytes = 20 * 1024 * 1024;

        public static bool HasSupportedExtension(string path) =>
            SupportedExtensions.Contains(Path.GetExtension(path).ToLowerInvariant());

        /// <summary>
        /// Dosyayı okuyup baytlarını döndürür. Sorun varsa anlaşılır bir mesajla
        /// <see cref="InvalidImageException"/> fırlatır.
        /// </summary>
        public static byte[] ReadValidatedBytes(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new InvalidImageException("Dosya yolu boş.");
            if (!File.Exists(path))
                throw new InvalidImageException($"Dosya bulunamadı:\n{path}");
            if (!HasSupportedExtension(path))
                throw new InvalidImageException(
                    $"Desteklenmeyen dosya türü: {Path.GetExtension(path)}\n" +
                    $"Desteklenenler: {string.Join(", ", SupportedExtensions)}");

            var info = new FileInfo(path);
            if (info.Length == 0)
                throw new InvalidImageException("Dosya boş (0 bayt).");
            if (info.Length > MaxFileSizeBytes)
                throw new InvalidImageException("Dosya çok büyük (20 MB üstü).");

            byte[] bytes;
            try
            {
                bytes = File.ReadAllBytes(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new InvalidImageException($"Dosya okunamadı: {ex.Message}", ex);
            }

            if (!LooksLikeImage(bytes))
                throw new InvalidImageException(
                    "Dosyanın içeriği geçerli bir resim değil (uzantısı resim olsa bile).");

            return bytes;
        }

        /// <summary>Dosya imzası (magic number) kontrolü.</summary>
        public static bool LooksLikeImage(byte[] b)
        {
            if (b.Length < 4) return false;
            bool jpeg = b[0] == 0xFF && b[1] == 0xD8;
            bool png = b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47;
            bool bmp = b[0] == 0x42 && b[1] == 0x4D;                    // "BM"
            bool gif = b[0] == 0x47 && b[1] == 0x49 && b[2] == 0x46;    // "GIF"
            return jpeg || png || bmp || gif;
        }
    }

    /// <summary>Geçersiz/okunamayan resim dosyası için özel hata türü.</summary>
    public class InvalidImageException : Exception
    {
        public InvalidImageException(string message) : base(message) { }
        public InvalidImageException(string message, Exception inner) : base(message, inner) { }
    }
}
