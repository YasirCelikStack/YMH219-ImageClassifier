using System.Globalization;
using System.Text;
using ImageClassifier.ML;

namespace ImageClassifier.Services
{
    /// <summary>
    /// Toplu tahmin sonuçlarını CSV dosyasına yazar.
    /// Ayırıcı ";" ve UTF-8 BOM: Türkçe Excel dosyayı doğru sütunlarla ve
    /// Türkçe karakterlerle açar.
    /// Sınıf sayısı azsa (çiçek modeli) her sınıfın olasılığı ayrı sütun olur;
    /// çoksa (ImageNet, 1000 sınıf) sadece "İlk 3 tahmin" sütunu yazılır.
    /// </summary>
    public static class PredictionCsvExporter
    {
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        /// <summary>Bundan fazla sınıf varsa sınıf başına sütun açılmaz.</summary>
        public const int MaxPerClassColumns = 20;

        public static void Save(string path, IReadOnlyList<BatchItem> items, IReadOnlyList<string> labels)
        {
            var sb = new StringBuilder();
            if (labels.Count > MaxPerClassColumns)
                labels = Array.Empty<string>();

            // Başlık: sabit sütunlar + her sınıfın olasılığı
            var header = new List<string> { "Dosya", "Tahmin", "Güven (%)", "Gerçek", "Doğru mu", "Hata", "İlk 3 tahmin" };
            header.AddRange(labels.Select(l => $"{LabelNames.ToDisplay(l)} (%)"));
            sb.AppendLine(string.Join(";", header.Select(Escape)));

            foreach (var item in items)
            {
                var row = new List<string>
                {
                    item.FilePath,
                    item.Result != null ? LabelNames.ToDisplay(item.Result.PredictedLabel) : "",
                    item.Result != null ? Percent(item.Result.Confidence) : "",
                    item.ActualLabel != null ? LabelNames.ToDisplay(item.ActualLabel) : "",
                    item.IsCorrect switch { true => "Evet", false => "Hayır", null => "" },
                    item.Error ?? "",
                    item.Result != null
                        ? string.Join(" | ", item.Result.Scores.Take(3).Select(x => $"{x.DisplayName} %{Percent(x.Probability)}"))
                        : ""
                };

                foreach (var label in labels)
                {
                    var s = item.Result?.Scores.FirstOrDefault(x => x.Label == label);
                    row.Add(s != null ? Percent(s.Probability) : "");
                }

                sb.AppendLine(string.Join(";", row.Select(Escape)));
            }

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        private static string Percent(float p) => (p * 100).ToString("0.0", Tr);

        /// <summary>İçinde ; " veya satır sonu olan alanları tırnak içine alır.</summary>
        private static string Escape(string field)
        {
            if (field.IndexOfAny(new[] { ';', '"', '\n', '\r' }) < 0) return field;
            return "\"" + field.Replace("\"", "\"\"") + "\"";
        }
    }
}
