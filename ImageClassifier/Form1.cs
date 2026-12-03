using ImageClassifier.ML;
using ImageClassifier.Services;
using ImageClassifier.UI;

namespace ImageClassifier
{
    /// <summary>
    /// Ana pencere. Sadece arayüzle ilgilenir; eğitim <see cref="ModelTrainer"/>'da,
    /// tahmin <see cref="IImageClassifier"/> uygulayan iki serviste:
    /// <see cref="ImageClassifierService"/> (çiçek, eğitilen) ve
    /// <see cref="ImageNetClassifierService"/> (genel, hazır ONNX modeli).
    /// </summary>
    public partial class Form1 : Form
    {
        private static readonly Color ColorOk = Color.FromArgb(22, 163, 74);
        private static readonly Color ColorBad = Color.FromArgb(220, 38, 38);
        private static readonly Color ColorBusy = Color.FromArgb(217, 119, 6);

        private readonly ModelPaths _paths = ModelPaths.Default();
        private readonly ImageClassifierService _flower = new();
        private readonly ImageNetClassifierService _general = new();
        private readonly ModelTrainer _trainer;
        private readonly Random _random = new();

        private string _datasetFolder = Path.Combine(AppContext.BaseDirectory, "Dataset");
        private readonly string _testImagesFolder = Path.Combine(AppContext.BaseDirectory, "TestImages");

        private List<BatchItem> _batchResults = new();
        private IImageClassifier? _batchClassifier;     // toplu tahminde kullanılan model (CSV için)
        private string? _currentImagePath;              // ekrandaki resim (model değişince yeniden tahmin)
        private bool _isTraining;
        private bool _isBusy;

        public Form1()
        {
            InitializeComponent();
            _trainer = new ModelTrainer(_paths);
        }

        /// <summary>Başlıkta seçili olan model. Form bunun hangi sınıf olduğunu bilmek zorunda değil.</summary>
        private IImageClassifier ActiveClassifier => rbGeneral.Checked ? _general : _flower;

        // ───────────────────────────── Açılış ─────────────────────────────

        private void Form1_Load(object? sender, EventArgs e)
        {
            txtDatasetPath.Text = _datasetFolder;
            ScanDataset(showErrors: false);
            TryLoadModel(showErrors: false);
            LoadGeneralModel();

            if (!_flower.IsLoaded)
            {
                Log("Kayıtlı model bulunamadı. 'Modeli Eğit' düğmesine basarak eğitimi başlatın.");
                SetStatus("Model yok: önce 'Eğitim' sekmesinden modeli eğitin.");
                tabControl.SelectedTab = tabTrain;
            }
        }

        /// <summary>Hazır ImageNet modelini yükler; olmazsa Genel seçeneği kapatılır.</summary>
        private void LoadGeneralModel()
        {
            try
            {
                _general.Load(ImageNetClassifierService.DefaultFolder);
                Log("Genel tanıma modeli (ImageNet, 1000 sınıf) yüklendi.");
            }
            catch (ModelLoadException ex)
            {
                rbGeneral.Enabled = false;
                Log("Genel tanıma modeli yüklenemedi: " + ex.Message);
            }
        }

        /// <summary>Kayıtlı modeli yüklemeyi dener ve üstteki durum etiketini günceller.</summary>
        private bool TryLoadModel(bool showErrors)
        {
            try
            {
                _flower.Load(_paths);
                UpdateModelStatus();
                SetStatus("Model yüklendi. " + (_flower.Info?.Summary ?? ""));
                Log("Model yüklendi: " + _paths.ModelFile);
                return true;
            }
            catch (ModelLoadException ex)
            {
                UpdateModelStatus();
                if (showErrors) ShowError("Model yüklenemedi", ex.Message);
                return false;
            }
        }

        private void UpdateModelStatus()
        {
            if (_isTraining)
            {
                lblModelStatus.BackColor = ColorBusy;
                lblModelStatus.Text = "Model eğitiliyor...";
            }
            else
            {
                var active = ActiveClassifier;
                lblModelStatus.BackColor = active.IsLoaded ? ColorOk : ColorBad;
                lblModelStatus.Text = active.StatusText;
            }
        }

        /// <summary>Çiçek/Genel seçimi değişince: durumu güncelle, ekrandaki resmi yeni modelle tahmin et.</summary>
        private async void rbMode_CheckedChanged(object? sender, EventArgs e)
        {
            // İki radyo düğmesi de olay gönderir; sadece seçili olanınkini işle
            if (sender is RadioButton { Checked: false }) return;

            UpdateModelStatus();
            SetStatus("Seçili model: " + ActiveClassifier.Name);
            if (_currentImagePath != null && File.Exists(_currentImagePath))
                await ShowAndPredictAsync(_currentImagePath);
        }

        // ───────────────────────────── Tahmin sekmesi ─────────────────────────────

        private async void btnSelectImage_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Sınıflandırılacak resmi seçin",
                Filter = ImageFileValidator.DialogFilter
            };
            if (Directory.Exists(_testImagesFolder))
                dialog.InitialDirectory = _testImagesFolder;

            if (dialog.ShowDialog(this) == DialogResult.OK)
                await ShowAndPredictAsync(dialog.FileName);
        }

        private async void btnSampleImage_Click(object? sender, EventArgs e)
        {
            if (!Directory.Exists(_testImagesFolder))
            {
                ShowError("Test resmi yok", $"Klasör bulunamadı:\n{_testImagesFolder}");
                return;
            }

            var files = Directory.EnumerateFiles(_testImagesFolder, "*.*", SearchOption.AllDirectories)
                .Where(ImageFileValidator.HasSupportedExtension)
                .ToList();
            if (files.Count == 0)
            {
                ShowError("Test resmi yok", "TestImages klasöründe resim bulunamadı.");
                return;
            }

            await ShowAndPredictAsync(files[_random.Next(files.Count)]);
        }

        private void pictureBox_DragEnter(object? sender, DragEventArgs e)
        {
            e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true && !_isBusy
                ? DragDropEffects.Copy
                : DragDropEffects.None;
        }

        private async void pictureBox_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } files)
                await ShowAndPredictAsync(files[0]);
        }

        /// <summary>PictureBox boşken ortasına ipucu yazısı çizer.</summary>
        private void pictureBox_Paint(object? sender, PaintEventArgs e)
        {
            if (pictureBox.Image != null) return;
            TextRenderer.DrawText(e.Graphics,
                "Resim seçin ya da buraya sürükleyip bırakın",
                Font, pictureBox.ClientRectangle, Color.Gray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        /// <summary>Resmi gösterir, ardından modelden tahmin alıp sonucu yazar.</summary>
        private async Task ShowAndPredictAsync(string path)
        {
            if (_isBusy) return;

            // 1) Resmi göster (bozuksa burada yakalanır)
            var image = ImageLoader.TryLoad(path, out string? loadError);
            if (image == null)
            {
                ShowError("Resim açılamadı", $"{loadError}\n\n{path}");
                return;
            }

            var old = pictureBox.Image;
            pictureBox.Image = image;
            old?.Dispose();
            lblImageInfo.Text = $"{Path.GetFileName(path)} · {image.Width}×{image.Height}";
            _currentImagePath = path;
            ClearResult();

            // 2) Model yoksa kullanıcıyı yönlendir
            IImageClassifier classifier = ActiveClassifier;
            if (!classifier.IsLoaded)
            {
                lblPredicted.Text = "Model yok";
                lblConfidence.Text = classifier == _flower
                    ? "Önce 'Eğitim' sekmesinden modeli eğitin."
                    : "Genel tanıma modeli yüklenemedi (PretrainedModels klasörü).";
                SetStatus("Seçili model kullanıma hazır değil.");
                return;
            }

            // 3) Tahmin (ilk tahminde TensorFlow oturumu açıldığı için 1-2 sn sürebilir)
            SetBusy(true);
            SetStatus("Tahmin ediliyor...");
            try
            {
                PredictionResult result = await Task.Run(() => classifier.Predict(path));
                ShowResult(result, classifier);
                SetStatus($"Tahmin: {result.DisplayLabel} (%{result.Confidence * 100:0.0})");
            }
            catch (InvalidImageException ex)
            {
                ShowError("Geçersiz resim", ex.Message);
                SetStatus("Tahmin yapılamadı.");
            }
            catch (ModelLoadException ex)
            {
                ShowError("Model hatası", ex.Message);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void ShowResult(PredictionResult result, IImageClassifier classifier)
        {
            bool general = classifier == _general;
            lblResultCaption.Text = general ? "TAHMİN — GENEL MODEL (IMAGENET)" : "TAHMİN — ÇİÇEK MODELİ";
            lblAllScores.Text = general
                ? $"EN OLASI {result.Scores.Count} SINIF (1000 sınıf içinden)"
                : "TÜM SINIFLARIN OLASILIKLARI";
            lblPredicted.Text = LabelNames.ToDisplayWithOriginal(result.PredictedLabel);
            lblConfidence.Text = $"Güven skoru: %{result.Confidence * 100:0.0}";
            lblUncertain.Text = result.IsUncertain
                ? "⚠ Model bu resimde kararsız: güven düşük ya da iki sınıf birbirine çok yakın."
                : "";
            lblDuration.Text = $"Tahmin süresi: {result.Duration.TotalMilliseconds:0} ms";
            scoreBars.SetScores(result.Scores);
        }

        private void ClearResult()
        {
            lblResultCaption.Text = "TAHMİN EDİLEN KATEGORİ";
            lblPredicted.Text = "—";
            lblConfidence.Text = "Güven skoru: —";
            lblUncertain.Text = "";
            lblDuration.Text = "";
            scoreBars.Clear();
        }

        // ───────────────────────────── Eğitim sekmesi ─────────────────────────────

        private void btnBrowseDataset_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Veri seti klasörünü seçin (içinde her kategori için bir alt klasör olmalı)",
                UseDescriptionForTitle = true,
                SelectedPath = Directory.Exists(_datasetFolder) ? _datasetFolder : ""
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            _datasetFolder = dialog.SelectedPath;
            txtDatasetPath.Text = _datasetFolder;
            ScanDataset(showErrors: true);
        }

        /// <summary>Veri setini tarayıp özetini gösterir.</summary>
        private DatasetInfo? ScanDataset(bool showErrors)
        {
            try
            {
                var info = DatasetLoader.Load(_datasetFolder);
                lblDatasetSummary.ForeColor = Color.DimGray;
                lblDatasetSummary.Text = info.Summary;
                if (info.SkippedCategories.Count > 0)
                    lblDatasetSummary.Text += "  (atlanan: " + string.Join(", ", info.SkippedCategories) + ")";
                return info;
            }
            catch (DatasetException ex)
            {
                lblDatasetSummary.ForeColor = ColorBad;
                lblDatasetSummary.Text = "Veri seti eğitime uygun değil.";
                if (showErrors) ShowError("Veri seti", ex.Message);
                return null;
            }
        }

        private async void btnTrain_Click(object? sender, EventArgs e)
        {
            var dataset = ScanDataset(showErrors: true);
            if (dataset == null) return;

            if (_paths.ModelExists &&
                MessageBox.Show(this, "Kayıtlı model yeniden eğitilen modelle değiştirilecek. Devam edilsin mi?",
                    "Modeli yeniden eğit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var settings = new TrainingSettings
            {
                Epochs = (int)numEpochs.Value,
                BatchSize = (int)numBatch.Value
            };

            txtLog.Clear();
            Log($"Veri seti: {dataset.Folder}");
            Log($"Ayarlar: {settings.Epochs} epoch, batch {settings.BatchSize}, öğrenme oranı {settings.LearningRate}, test oranı %{settings.TestFraction * 100:0}");
            Log("Not: Eğitim bilgisayara göre 1-5 dakika sürebilir. İlk eğitimde MobileNetV2 ağı indirilir.");
            Log("");

            // Progress<T> arayüz iş parçacığında oluşturulduğu için Report çağrıları
            // otomatik olarak arayüz iş parçacığına taşınır (Invoke gerekmez)
            var progress = new Progress<TrainingProgress>(OnTrainingProgress);

            _isTraining = true;
            SetBusy(true);
            UpdateModelStatus();
            progressTrain.Style = ProgressBarStyle.Marquee;

            try
            {
                // Eski modeli bırak: eğitim aynı dosyaya yazacak
                _flower.Dispose();

                TrainingReport report = await Task.Run(() => _trainer.Train(dataset, settings, progress));
                LogReport(report);

                _isTraining = false;
                TryLoadModel(showErrors: true);
                MessageBox.Show(this,
                    $"Model eğitildi ve kaydedildi.\n\nTest doğruluğu: %{report.Info.Accuracy * 100:0.#}\n" +
                    $"Süre: {report.Info.DurationSeconds:0} saniye",
                    "Eğitim tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tabControl.SelectedTab = tabPredict;
            }
            catch (Exception ex) when (ex is TrainingException or DatasetException)
            {
                Log("HATA: " + ex.Message);
                ShowError("Eğitim başarısız", ex.Message);
            }
            catch (Exception ex)
            {
                Log("HATA: " + ex);
                ShowError("Eğitim başarısız", "Beklenmeyen bir hata oluştu:\n" + ex.Message);
            }
            finally
            {
                _isTraining = false;
                progressTrain.Style = ProgressBarStyle.Continuous;
                SetBusy(false);
                if (!_flower.IsLoaded) TryLoadModel(showErrors: false);  // başarısızsa eski modele dön
                UpdateModelStatus();
            }
        }

        private void OnTrainingProgress(TrainingProgress p)
        {
            string phase = p.Phase switch
            {
                TrainingPhase.Preparing => "Hazırlanıyor",
                TrainingPhase.Bottleneck => "Özellikler çıkarılıyor (MobileNetV2)",
                TrainingPhase.Training => "Son katman eğitiliyor",
                TrainingPhase.Evaluating => "Test ediliyor",
                TrainingPhase.Saving => "Kaydediliyor",
                TrainingPhase.Done => "Tamamlandı",
                _ => ""
            };

            if (p.Total > 0)
            {
                progressTrain.Style = ProgressBarStyle.Continuous;
                progressTrain.Maximum = p.Total;
                progressTrain.Value = Math.Clamp(p.Current, 0, p.Total);
                lblTrainPhase.Text = $"{phase}: {p.Current}/{p.Total}";
            }
            else
            {
                progressTrain.Style = ProgressBarStyle.Marquee;
                lblTrainPhase.Text = phase;
            }

            // Özellik çıkarma her resim için mesaj gönderir; günlüğü boğmamak için 10'da bir yaz
            if (p.Phase != TrainingPhase.Bottleneck || p.Current % 10 == 0 || p.Current == p.Total || p.Current == 0)
                Log(p.Message);
        }

        private void LogReport(TrainingReport report)
        {
            var info = report.Info;
            Log("");
            Log("════════════ EĞİTİM SONUCU ════════════");
            Log($"Test doğruluğu (micro):  %{info.Accuracy * 100:0.0}");
            Log($"Sınıf ortalaması (macro): %{info.MacroAccuracy * 100:0.0}");
            Log($"Log-loss:                 {info.LogLoss:0.000}");
            Log($"Süre:                     {info.DurationSeconds:0} sn");
            Log("");
            Log("Sınıf                Kesinlik   Duyarlılık   Test resmi");
            foreach (var c in report.PerClass)
                Log($"{LabelNames.ToDisplay(c.Label),-20} %{c.Precision * 100,6:0.0}    %{c.Recall * 100,6:0.0}     {c.TestCount,5}");
            Log("");
            Log("Karışıklık matrisi (satır = gerçek, sütun = tahmin):");
            foreach (var line in report.ConfusionTable.Split(Environment.NewLine))
                if (line.Length > 0) Log(line);
            Log($"Model: {_paths.ModelFile}");
        }

        private void btnReloadModel_Click(object? sender, EventArgs e)
        {
            if (TryLoadModel(showErrors: true))
                MessageBox.Show(this, _flower.Info?.Summary ?? "Model yüklendi.", "Model yüklendi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ───────────────────────────── Toplu tahmin sekmesi ─────────────────────────────

        private async void btnBatchFolder_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Tahmin edilecek resimlerin bulunduğu klasörü seçin (alt klasörler de taranır)",
                UseDescriptionForTitle = true
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                await RunBatchAsync(dialog.SelectedPath);
        }

        private async void btnBatchTest_Click(object? sender, EventArgs e) =>
            await RunBatchAsync(_testImagesFolder);

        private async Task RunBatchAsync(string folder)
        {
            IImageClassifier classifier = ActiveClassifier;
            if (!classifier.IsLoaded)
            {
                ShowError("Model yok", classifier == _flower
                    ? "Toplu tahmin için önce modeli eğitin."
                    : "Genel tanıma modeli yüklenemedi.");
                return;
            }

            SetBusy(true);
            listBatch.Items.Clear();
            lblBatchSummary.Text = "Tahmin ediliyor...";
            var progress = new Progress<(int done, int total)>(p =>
            {
                progressBatch.Maximum = Math.Max(1, p.total);
                progressBatch.Value = Math.Min(p.done, progressBatch.Maximum);
            });

            try
            {
                _batchResults = await Task.Run(() => BatchPredictor.PredictFolder(classifier, folder, progress));
                _batchClassifier = classifier;
                FillBatchList(_batchResults);
                lblBatchSummary.Text = (classifier == _general ? "[Genel] " : "[Çiçek] ") + lblBatchSummary.Text;
                btnExportCsv.Enabled = _batchResults.Count > 0;
                SetStatus($"Toplu tahmin bitti: {folder}");
            }
            catch (Exception ex) when (ex is DirectoryNotFoundException or IOException or UnauthorizedAccessException)
            {
                lblBatchSummary.Text = "";
                ShowError("Klasör okunamadı", ex.Message);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void FillBatchList(List<BatchItem> items)
        {
            listBatch.BeginUpdate();
            listBatch.Items.Clear();
            foreach (var item in items)
            {
                var row = new ListViewItem(Path.GetFileName(item.FilePath)) { Tag = item, ToolTipText = item.FilePath };
                if (item.Result != null)
                {
                    row.SubItems.Add(item.Result.DisplayLabel);
                    row.SubItems.Add($"%{item.Result.Confidence * 100:0.0}");
                }
                else
                {
                    row.SubItems.Add("—");
                    row.SubItems.Add("—");
                }
                row.SubItems.Add(item.ActualLabel != null ? LabelNames.ToDisplay(item.ActualLabel) : "?");

                switch (item.IsCorrect)
                {
                    case true:
                        row.SubItems.Add("✓ Doğru");
                        row.BackColor = Color.FromArgb(220, 252, 231);
                        break;
                    case false:
                        row.SubItems.Add("✗ Yanlış");
                        row.BackColor = Color.FromArgb(254, 226, 226);
                        break;
                    default:
                        row.SubItems.Add(item.HasError ? "Hata: " + item.Error : "(gerçek etiket bilinmiyor)");
                        if (item.HasError) row.ForeColor = Color.Gray;
                        break;
                }
                listBatch.Items.Add(row);
            }
            listBatch.EndUpdate();

            int total = items.Count;
            int errors = items.Count(i => i.HasError);
            var known = items.Where(i => i.IsCorrect.HasValue).ToList();
            int correct = known.Count(i => i.IsCorrect == true);

            string summary = $"{total} resim";
            if (known.Count > 0)
                summary += $" · {correct}/{known.Count} doğru (%{100.0 * correct / known.Count:0.#})";
            if (errors > 0)
                summary += $" · {errors} hatalı dosya";
            if (total == 0)
                summary = "Klasörde resim bulunamadı.";
            lblBatchSummary.Text = summary;
        }

        /// <summary>Listedeki bir satıra çift tıklayınca o resmi Tahmin sekmesinde aç.</summary>
        private async void listBatch_DoubleClick(object? sender, EventArgs e)
        {
            if (listBatch.SelectedItems.Count == 0) return;
            if (listBatch.SelectedItems[0].Tag is BatchItem item)
            {
                tabControl.SelectedTab = tabPredict;
                await ShowAndPredictAsync(item.FilePath);
            }
        }

        private void btnExportCsv_Click(object? sender, EventArgs e)
        {
            if (_batchResults.Count == 0) return;

            using var dialog = new SaveFileDialog
            {
                Title = "Tahmin sonuçlarını kaydet",
                Filter = "CSV dosyası (*.csv)|*.csv",
                FileName = $"tahminler_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                PredictionCsvExporter.Save(dialog.FileName, _batchResults,
                    _batchClassifier?.Labels ?? (IReadOnlyList<string>)Array.Empty<string>());
                SetStatus("Kaydedildi: " + dialog.FileName);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ShowError("Kaydedilemedi", ex.Message);
            }
        }

        // ───────────────────────────── Yardımcılar ─────────────────────────────

        /// <summary>Uzun işlem sırasında düğmeleri kapatır (aynı anda iki iş başlamasın).</summary>
        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            foreach (var b in new Control[] { btnSelectImage, btnSampleImage, btnTrain, btnReloadModel,
                                              btnBrowseDataset, btnBatchFolder, btnBatchTest, numEpochs, numBatch, rbFlower })
                b.Enabled = !busy;
            rbGeneral.Enabled = !busy && _general.IsLoaded;
            btnExportCsv.Enabled = !busy && _batchResults.Count > 0;
            UseWaitCursor = busy && !_isTraining;
        }

        private void Log(string message)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        private void SetStatus(string message) => lblStatus.Text = message;

        private void ShowError(string title, string message) =>
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!_isTraining) return;

            var answer = MessageBox.Show(this,
                "Eğitim devam ediyor. Kapatırsanız eğitim yarım kalır ve model kaydedilmez.\nYine de kapatılsın mı?",
                "Eğitim sürüyor", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
                e.Cancel = true;
        }
    }
}
