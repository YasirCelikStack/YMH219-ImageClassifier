using Microsoft.ML.Data;

namespace ImageClassifier.Data
{
    /// <summary>
    /// Modelin çıktısı: tahmin edilen etiket ve her sınıfın olasılığı.
    /// </summary>
    public class ModelOutput
    {
        /// <summary>En yüksek olasılıklı sınıfın adı (ör. "roses").</summary>
        [ColumnName("PredictedLabel")]
        public string PredictedLabel { get; set; } = "";

        /// <summary>
        /// Her sınıfın olasılığı (toplamı 1). Sıra, eğitimdeki etiket sırasıdır
        /// (etiketler alfabetik sıralanarak anahtara çevrildi).
        /// </summary>
        [ColumnName("Score")]
        public float[] Score { get; set; } = Array.Empty<float>();
    }
}
