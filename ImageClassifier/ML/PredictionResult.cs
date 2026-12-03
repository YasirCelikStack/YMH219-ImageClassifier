namespace ImageClassifier.ML
{
    /// <summary>Bir sınıfın olasılığı.</summary>
    public sealed record ClassScore(string Label, float Probability)
    {
        public string DisplayName => LabelNames.ToDisplay(Label);
    }

    /// <summary>Tek bir resim için tahmin sonucu.</summary>
    public sealed record PredictionResult(
        string FilePath,
        string PredictedLabel,
        float Confidence,
        IReadOnlyList<ClassScore> Scores,
        TimeSpan Duration)
    {
        public string FileName => Path.GetFileName(FilePath);
        public string DisplayLabel => LabelNames.ToDisplay(PredictedLabel);

        /// <summary>
        /// Model kararsız mı? (En iyi iki sınıf birbirine çok yakınsa ya da güven düşükse.)
        /// </summary>
        public bool IsUncertain =>
            Confidence < 0.6f ||
            (Scores.Count > 1 && Scores[0].Probability - Scores[1].Probability < 0.15f);
    }

    /// <summary>Toplu tahminde bir satır: tahmin + (varsa) gerçek etiket.</summary>
    public sealed record BatchItem(PredictionResult? Result, string FilePath, string? ActualLabel, string? Error)
    {
        public bool HasError => Error != null;

        /// <summary>Gerçek etiket biliniyorsa tahmin doğru mu? Bilinmiyorsa null.</summary>
        public bool? IsCorrect =>
            Result == null || ActualLabel == null
                ? null
                : string.Equals(Result.PredictedLabel, ActualLabel, StringComparison.OrdinalIgnoreCase);
    }
}
