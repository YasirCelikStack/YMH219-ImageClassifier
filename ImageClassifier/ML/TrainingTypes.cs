namespace ImageClassifier.ML
{
    /// <summary>Eğitim ayarları (arayüzden değiştirilebilir).</summary>
    public sealed record TrainingSettings
    {
        /// <summary>Veri setinin üzerinden kaç tur geçilecek (erken durdurma daha önce bitirebilir).</summary>
        public int Epochs { get; init; } = 50;

        /// <summary>Bir adımda işlenen resim sayısı.</summary>
        public int BatchSize { get; init; } = 10;

        public float LearningRate { get; init; } = 0.01f;

        /// <summary>Verinin ne kadarı teste ayrılsın (0.2 = %20).</summary>
        public double TestFraction { get; init; } = 0.2;

        /// <summary>Aynı tohum = aynı karıştırma = tekrarlanabilir sonuç.</summary>
        public int Seed { get; init; } = 1;
    }

    /// <summary>Eğitimin hangi aşamasında olduğumuz.</summary>
    public enum TrainingPhase
    {
        Preparing,      // veri yükleniyor
        Bottleneck,     // resimlerin özellikleri çıkarılıyor (MobileNetV2 ile)
        Training,       // son katman eğitiliyor (epoch'lar)
        Evaluating,     // test setinde ölçülüyor
        Saving,
        Done
    }

    /// <summary>Eğitim sırasında arayüze gönderilen ilerleme bilgisi.</summary>
    public sealed record TrainingProgress(TrainingPhase Phase, int Current, int Total, string Message);

    /// <summary>Sınıf başına test sonucu.</summary>
    public sealed record ClassMetric(string Label, double Precision, double Recall, int TestCount);

    /// <summary>Eğitim bittiğinde dönen rapor.</summary>
    public sealed record TrainingReport(
        ModelInfo Info,
        IReadOnlyList<ClassMetric> PerClass,
        string ConfusionTable);
}
