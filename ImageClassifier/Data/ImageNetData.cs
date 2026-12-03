using Microsoft.ML.Data;

namespace ImageClassifier.Data
{
    /// <summary>
    /// ONNX modelinin girdisi. Sütun adı ONNX modelindeki giriş adıyla aynı olmalı ("input").
    /// 1×3×224×224 = 150.528 sayı: önce tüm kırmızılar, sonra yeşiller, sonra maviler (NCHW).
    /// </summary>
    public class ImageNetInput
    {
        public const int Size = 224;

        [ColumnName("input")]
        [VectorType(1, 3, Size, Size)]
        public float[] Pixels { get; set; } = Array.Empty<float>();
    }

    /// <summary>ONNX modelinin çıktısı: 1000 sınıfın ham skorları (logit).</summary>
    public class ImageNetOutput
    {
        [ColumnName("output")]
        public float[] Scores { get; set; } = Array.Empty<float>();
    }
}
