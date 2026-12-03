namespace ImageClassifier.Data
{
    /// <summary>
    /// Tahmin için modele verilen girdi.
    /// Sütun adları eğitimdeki adlarla aynı olmalı: "Image" (resmin baytları) ve "Label".
    /// </summary>
    public class ModelInput
    {
        /// <summary>Resim dosyasının ham baytları (JPEG/PNG/BMP/GIF).</summary>
        public byte[] Image { get; set; } = Array.Empty<byte>();

        /// <summary>Tahminde kullanılmaz; eğitim şemasıyla uyum için boş bırakılır.</summary>
        public string Label { get; set; } = "";

        /// <summary>Eğitim şemasındaki dosya yolu sütunu (tahminde bilgi amaçlı).</summary>
        public string ImagePath { get; set; } = "";
    }
}
