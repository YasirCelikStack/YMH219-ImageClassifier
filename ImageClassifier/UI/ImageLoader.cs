namespace ImageClassifier.UI
{
    /// <summary>
    /// Resmi PictureBox'ta göstermek için yükler.
    /// Image.FromFile dosyayı kilitler; bunun yerine baytları belleğe alıp
    /// bir kopya Bitmap oluşturuyoruz, böylece dosya serbest kalır.
    /// </summary>
    public static class ImageLoader
    {
        /// <summary>Resmi yükler; resim değilse/bozuksa null döner.</summary>
        public static Image? TryLoad(string path, out string? error)
        {
            error = null;
            try
            {
                byte[] bytes = File.ReadAllBytes(path);
                using var ms = new MemoryStream(bytes);
                using var original = Image.FromStream(ms);
                return new Bitmap(original);
            }
            catch (ArgumentException)
            {
                error = "Dosya bir resim olarak açılamadı (bozuk ya da desteklenmeyen biçim).";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or OutOfMemoryException)
            {
                error = "Dosya okunamadı: " + ex.Message;
            }
            return null;
        }
    }
}
