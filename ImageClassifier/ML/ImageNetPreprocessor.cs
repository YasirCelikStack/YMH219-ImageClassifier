using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ImageClassifier.ML
{
    /// <summary>
    /// Resmi ImageNet modellerinin beklediği sayı dizisine çevirir:
    /// 224×224'e boyutlandır → piksel değerini [0,1]'e getir →
    /// her kanalı ImageNet ortalamasıyla kaydırıp standart sapmaya böl.
    /// </summary>
    public static class ImageNetPreprocessor
    {
        // ImageNet veri setinin kanal ortalamaları ve standart sapmaları (R, G, B)
        private static readonly float[] Mean = { 0.485f, 0.456f, 0.406f };
        private static readonly float[] Std = { 0.229f, 0.224f, 0.225f };

        public static float[] ToTensor(byte[] imageBytes, int size)
        {
            using var ms = new MemoryStream(imageBytes);
            using var original = Image.FromStream(ms);
            using var resized = new Bitmap(size, size, PixelFormat.Format24bppRgb);

            using (var g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(original, 0, 0, size, size);
            }

            // Pikselleri tek seferde oku (GetPixel'den çok daha hızlı)
            var rect = new Rectangle(0, 0, size, size);
            BitmapData data = resized.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            byte[] row = new byte[data.Stride * size];
            try
            {
                Marshal.Copy(data.Scan0, row, 0, row.Length);
            }
            finally
            {
                resized.UnlockBits(data);
            }

            int plane = size * size;
            var tensor = new float[3 * plane];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int i = y * data.Stride + x * 3;   // Bellekte sıra B, G, R
                    int p = y * size + x;
                    tensor[p] = (row[i + 2] / 255f - Mean[0]) / Std[0];             // R
                    tensor[plane + p] = (row[i + 1] / 255f - Mean[1]) / Std[1];     // G
                    tensor[2 * plane + p] = (row[i] / 255f - Mean[2]) / Std[2];     // B
                }
            }
            return tensor;
        }

        /// <summary>Ham skorları (logit) toplamı 1 olan olasılıklara çevirir.</summary>
        public static float[] Softmax(float[] logits)
        {
            if (logits.Length == 0) return logits;
            float max = logits.Max();   // taşmayı önlemek için en büyüğü çıkar
            var exp = logits.Select(v => MathF.Exp(v - max)).ToArray();
            float sum = exp.Sum();
            return exp.Select(v => v / sum).ToArray();
        }
    }
}
