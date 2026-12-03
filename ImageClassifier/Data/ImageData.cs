namespace ImageClassifier.Data
{
    /// <summary>
    /// Eğitim veri setindeki tek bir resim: dosya yolu ve etiketi (klasör adı).
    /// ML.NET bu sınıfın public özelliklerini sütun olarak okur.
    /// </summary>
    public class ImageData
    {
        public string ImagePath { get; set; } = "";
        public string Label { get; set; } = "";

        public ImageData() { }

        public ImageData(string imagePath, string label)
        {
            ImagePath = imagePath;
            Label = label;
        }
    }
}
