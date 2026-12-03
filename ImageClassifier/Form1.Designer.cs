namespace ImageClassifier
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _flower.Dispose();
                _general.Dispose();
                pictureBox.Image?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            headerPanel = new Panel();
            modePanel = new FlowLayoutPanel();
            lblMode = new Label();
            rbFlower = new RadioButton();
            rbGeneral = new RadioButton();
            lblModelStatus = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            tabControl = new TabControl();
            tabPredict = new TabPage();
            predictLayout = new TableLayoutPanel();
            imagePanel = new Panel();
            pictureBox = new PictureBox();
            imageButtons = new FlowLayoutPanel();
            btnSelectImage = new Button();
            btnSampleImage = new Button();
            lblImageInfo = new Label();
            resultPanel = new Panel();
            scoreBars = new UI.ScoreBarsView();
            lblAllScores = new Label();
            lblDuration = new Label();
            lblUncertain = new Label();
            lblConfidence = new Label();
            lblPredicted = new Label();
            lblResultCaption = new Label();
            tabTrain = new TabPage();
            txtLog = new TextBox();
            trainTop = new TableLayoutPanel();
            lblDatasetCaption = new Label();
            txtDatasetPath = new TextBox();
            btnBrowseDataset = new Button();
            lblDatasetSummary = new Label();
            trainSettings = new FlowLayoutPanel();
            lblEpochs = new Label();
            numEpochs = new NumericUpDown();
            lblBatch = new Label();
            numBatch = new NumericUpDown();
            btnTrain = new Button();
            btnReloadModel = new Button();
            trainProgressPanel = new TableLayoutPanel();
            progressTrain = new ProgressBar();
            lblTrainPhase = new Label();
            tabBatch = new TabPage();
            listBatch = new ListView();
            colFile = new ColumnHeader();
            colPredicted = new ColumnHeader();
            colConfidence = new ColumnHeader();
            colActual = new ColumnHeader();
            colResult = new ColumnHeader();
            batchTop = new FlowLayoutPanel();
            btnBatchFolder = new Button();
            btnBatchTest = new Button();
            btnExportCsv = new Button();
            progressBatch = new ProgressBar();
            lblBatchSummary = new Label();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            headerPanel.SuspendLayout();
            modePanel.SuspendLayout();
            tabControl.SuspendLayout();
            tabPredict.SuspendLayout();
            predictLayout.SuspendLayout();
            imagePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            imageButtons.SuspendLayout();
            resultPanel.SuspendLayout();
            tabTrain.SuspendLayout();
            trainTop.SuspendLayout();
            trainSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numEpochs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBatch).BeginInit();
            trainProgressPanel.SuspendLayout();
            tabBatch.SuspendLayout();
            batchTop.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // headerPanel
            //
            headerPanel.BackColor = Color.FromArgb(30, 41, 59);
            headerPanel.Controls.Add(modePanel);
            headerPanel.Controls.Add(lblModelStatus);
            headerPanel.Controls.Add(lblSubtitle);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1180, 72);
            headerPanel.TabIndex = 0;
            //
            // modePanel
            //
            modePanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            modePanel.Controls.Add(lblMode);
            modePanel.Controls.Add(rbFlower);
            modePanel.Controls.Add(rbGeneral);
            modePanel.Location = new Point(560, 22);
            modePanel.Name = "modePanel";
            modePanel.Size = new Size(316, 30);
            modePanel.WrapContents = false;
            //
            // lblMode
            //
            lblMode.AutoSize = true;
            lblMode.ForeColor = Color.FromArgb(148, 163, 184);
            lblMode.Margin = new Padding(3, 6, 3, 0);
            lblMode.Name = "lblMode";
            lblMode.Text = "Model:";
            //
            // rbFlower
            //
            rbFlower.AutoSize = true;
            rbFlower.Checked = true;
            rbFlower.ForeColor = Color.White;
            rbFlower.Margin = new Padding(6, 4, 3, 0);
            rbFlower.Name = "rbFlower";
            rbFlower.TabStop = true;
            rbFlower.Text = "Çiçek (eğitilen)";
            rbFlower.CheckedChanged += rbMode_CheckedChanged;
            //
            // rbGeneral
            //
            rbGeneral.AutoSize = true;
            rbGeneral.ForeColor = Color.White;
            rbGeneral.Margin = new Padding(6, 4, 3, 0);
            rbGeneral.Name = "rbGeneral";
            rbGeneral.Text = "Genel (1000 sınıf)";
            rbGeneral.CheckedChanged += rbMode_CheckedChanged;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(18, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "ML.NET Görüntü Sınıflandırıcı";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(21, 44);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "MobileNetV2 ile transfer learning · Nesne Tabanlı Programlama (YMH 219)";
            //
            // lblModelStatus
            //
            lblModelStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblModelStatus.BackColor = Color.FromArgb(220, 38, 38);
            lblModelStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblModelStatus.ForeColor = Color.White;
            lblModelStatus.Location = new Point(888, 20);
            lblModelStatus.Name = "lblModelStatus";
            lblModelStatus.Size = new Size(272, 32);
            lblModelStatus.Text = "Model yok";
            lblModelStatus.TextAlign = ContentAlignment.MiddleCenter;
            //
            // tabControl
            //
            tabControl.Controls.Add(tabPredict);
            tabControl.Controls.Add(tabTrain);
            tabControl.Controls.Add(tabBatch);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 72);
            tabControl.Name = "tabControl";
            tabControl.Padding = new Point(16, 6);
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1180, 646);
            tabControl.TabIndex = 1;
            //
            // tabPredict
            //
            tabPredict.BackColor = Color.White;
            tabPredict.Controls.Add(predictLayout);
            tabPredict.Name = "tabPredict";
            tabPredict.Padding = new Padding(12);
            tabPredict.Text = "Tahmin";
            //
            // predictLayout
            //
            predictLayout.ColumnCount = 2;
            predictLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            predictLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            predictLayout.Controls.Add(imagePanel, 0, 0);
            predictLayout.Controls.Add(resultPanel, 1, 0);
            predictLayout.Dock = DockStyle.Fill;
            predictLayout.Name = "predictLayout";
            predictLayout.RowCount = 1;
            predictLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //
            // imagePanel
            //
            imagePanel.Controls.Add(pictureBox);
            imagePanel.Controls.Add(imageButtons);
            imagePanel.Dock = DockStyle.Fill;
            imagePanel.Name = "imagePanel";
            imagePanel.Padding = new Padding(0, 0, 12, 0);
            //
            // pictureBox
            //
            pictureBox.AllowDrop = true;
            pictureBox.BackColor = Color.FromArgb(241, 245, 249);
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.Name = "pictureBox";
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.TabStop = false;
            pictureBox.DragDrop += pictureBox_DragDrop;
            pictureBox.DragEnter += pictureBox_DragEnter;
            pictureBox.Paint += pictureBox_Paint;
            //
            // imageButtons
            //
            imageButtons.Controls.Add(btnSelectImage);
            imageButtons.Controls.Add(btnSampleImage);
            imageButtons.Controls.Add(lblImageInfo);
            imageButtons.Dock = DockStyle.Bottom;
            imageButtons.Name = "imageButtons";
            imageButtons.Padding = new Padding(0, 8, 0, 0);
            imageButtons.Size = new Size(600, 54);
            imageButtons.WrapContents = false;
            //
            // btnSelectImage
            //
            btnSelectImage.BackColor = Color.FromArgb(37, 99, 235);
            btnSelectImage.FlatAppearance.BorderSize = 0;
            btnSelectImage.FlatStyle = FlatStyle.Flat;
            btnSelectImage.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSelectImage.ForeColor = Color.White;
            btnSelectImage.Name = "btnSelectImage";
            btnSelectImage.Size = new Size(150, 38);
            btnSelectImage.Text = "Resim Seç...";
            btnSelectImage.UseVisualStyleBackColor = false;
            btnSelectImage.Click += btnSelectImage_Click;
            //
            // btnSampleImage
            //
            btnSampleImage.FlatStyle = FlatStyle.Flat;
            btnSampleImage.Name = "btnSampleImage";
            btnSampleImage.Size = new Size(150, 38);
            btnSampleImage.Text = "Rastgele Test Resmi";
            btnSampleImage.Click += btnSampleImage_Click;
            //
            // lblImageInfo
            //
            lblImageInfo.AutoSize = true;
            lblImageInfo.ForeColor = Color.DimGray;
            lblImageInfo.Margin = new Padding(8, 11, 3, 0);
            lblImageInfo.Name = "lblImageInfo";
            lblImageInfo.Text = "Resmi sürükleyip bırakabilirsiniz.";
            //
            // resultPanel
            //
            resultPanel.BackColor = Color.White;
            resultPanel.BorderStyle = BorderStyle.FixedSingle;
            resultPanel.Controls.Add(scoreBars);
            resultPanel.Controls.Add(lblAllScores);
            resultPanel.Controls.Add(lblDuration);
            resultPanel.Controls.Add(lblUncertain);
            resultPanel.Controls.Add(lblConfidence);
            resultPanel.Controls.Add(lblPredicted);
            resultPanel.Controls.Add(lblResultCaption);
            resultPanel.Dock = DockStyle.Fill;
            resultPanel.Name = "resultPanel";
            resultPanel.Padding = new Padding(16);
            //
            // lblResultCaption
            //
            lblResultCaption.Dock = DockStyle.Top;
            lblResultCaption.ForeColor = Color.DimGray;
            lblResultCaption.Name = "lblResultCaption";
            lblResultCaption.Size = new Size(400, 22);
            lblResultCaption.Text = "TAHMİN EDİLEN KATEGORİ";
            //
            // lblPredicted
            //
            lblPredicted.Dock = DockStyle.Top;
            lblPredicted.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblPredicted.ForeColor = Color.FromArgb(30, 41, 59);
            lblPredicted.Name = "lblPredicted";
            lblPredicted.Size = new Size(400, 52);
            lblPredicted.Text = "—";
            //
            // lblConfidence
            //
            lblConfidence.Dock = DockStyle.Top;
            lblConfidence.Font = new Font("Segoe UI", 12F);
            lblConfidence.ForeColor = Color.FromArgb(37, 99, 235);
            lblConfidence.Name = "lblConfidence";
            lblConfidence.Size = new Size(400, 30);
            lblConfidence.Text = "Güven skoru: —";
            //
            // lblUncertain
            //
            lblUncertain.Dock = DockStyle.Top;
            lblUncertain.ForeColor = Color.FromArgb(180, 83, 9);
            lblUncertain.Name = "lblUncertain";
            lblUncertain.Size = new Size(400, 40);
            lblUncertain.Text = "";
            //
            // lblDuration
            //
            lblDuration.Dock = DockStyle.Top;
            lblDuration.ForeColor = Color.DimGray;
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(400, 24);
            lblDuration.Text = "";
            //
            // lblAllScores
            //
            lblAllScores.Dock = DockStyle.Top;
            lblAllScores.ForeColor = Color.DimGray;
            lblAllScores.Name = "lblAllScores";
            lblAllScores.Padding = new Padding(0, 8, 0, 0);
            lblAllScores.Size = new Size(400, 34);
            lblAllScores.Text = "TÜM SINIFLARIN OLASILIKLARI";
            //
            // scoreBars
            //
            scoreBars.BackColor = Color.White;
            scoreBars.Dock = DockStyle.Fill;
            scoreBars.ForeColor = Color.FromArgb(30, 41, 59);
            scoreBars.Name = "scoreBars";
            scoreBars.Padding = new Padding(0, 4, 0, 0);
            //
            // tabTrain
            //
            tabTrain.BackColor = Color.White;
            tabTrain.Controls.Add(txtLog);
            tabTrain.Controls.Add(trainProgressPanel);
            tabTrain.Controls.Add(trainSettings);
            tabTrain.Controls.Add(trainTop);
            tabTrain.Name = "tabTrain";
            tabTrain.Padding = new Padding(12);
            tabTrain.Text = "Eğitim";
            //
            // trainTop
            //
            trainTop.ColumnCount = 3;
            trainTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            trainTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            trainTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            trainTop.Controls.Add(lblDatasetCaption, 0, 0);
            trainTop.Controls.Add(txtDatasetPath, 1, 0);
            trainTop.Controls.Add(btnBrowseDataset, 2, 0);
            trainTop.Controls.Add(lblDatasetSummary, 1, 1);
            trainTop.Dock = DockStyle.Top;
            trainTop.Name = "trainTop";
            trainTop.RowCount = 2;
            trainTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            trainTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            trainTop.Size = new Size(1148, 66);
            //
            // lblDatasetCaption
            //
            lblDatasetCaption.Anchor = AnchorStyles.Left;
            lblDatasetCaption.AutoSize = true;
            lblDatasetCaption.Name = "lblDatasetCaption";
            lblDatasetCaption.Text = "Veri seti:";
            //
            // txtDatasetPath
            //
            txtDatasetPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDatasetPath.Name = "txtDatasetPath";
            txtDatasetPath.ReadOnly = true;
            //
            // btnBrowseDataset
            //
            btnBrowseDataset.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnBrowseDataset.FlatStyle = FlatStyle.Flat;
            btnBrowseDataset.Name = "btnBrowseDataset";
            btnBrowseDataset.Size = new Size(124, 32);
            btnBrowseDataset.Text = "Klasör Seç...";
            btnBrowseDataset.Click += btnBrowseDataset_Click;
            //
            // lblDatasetSummary
            //
            lblDatasetSummary.AutoSize = true;
            lblDatasetSummary.ForeColor = Color.DimGray;
            lblDatasetSummary.Name = "lblDatasetSummary";
            lblDatasetSummary.Text = "";
            //
            // trainSettings
            //
            trainSettings.Controls.Add(lblEpochs);
            trainSettings.Controls.Add(numEpochs);
            trainSettings.Controls.Add(lblBatch);
            trainSettings.Controls.Add(numBatch);
            trainSettings.Controls.Add(btnTrain);
            trainSettings.Controls.Add(btnReloadModel);
            trainSettings.Dock = DockStyle.Top;
            trainSettings.Name = "trainSettings";
            trainSettings.Padding = new Padding(0, 6, 0, 0);
            trainSettings.Size = new Size(1148, 54);
            trainSettings.WrapContents = false;
            //
            // lblEpochs
            //
            lblEpochs.AutoSize = true;
            lblEpochs.Margin = new Padding(3, 12, 3, 0);
            lblEpochs.Name = "lblEpochs";
            lblEpochs.Text = "Epoch:";
            //
            // numEpochs
            //
            numEpochs.Margin = new Padding(3, 9, 18, 0);
            numEpochs.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numEpochs.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numEpochs.Name = "numEpochs";
            numEpochs.Size = new Size(70, 25);
            numEpochs.Value = new decimal(new int[] { 50, 0, 0, 0 });
            //
            // lblBatch
            //
            lblBatch.AutoSize = true;
            lblBatch.Margin = new Padding(3, 12, 3, 0);
            lblBatch.Name = "lblBatch";
            lblBatch.Text = "Batch boyutu:";
            //
            // numBatch
            //
            numBatch.Margin = new Padding(3, 9, 18, 0);
            numBatch.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            numBatch.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numBatch.Name = "numBatch";
            numBatch.Size = new Size(70, 25);
            numBatch.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // btnTrain
            //
            btnTrain.BackColor = Color.FromArgb(22, 163, 74);
            btnTrain.FlatAppearance.BorderSize = 0;
            btnTrain.FlatStyle = FlatStyle.Flat;
            btnTrain.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnTrain.ForeColor = Color.White;
            btnTrain.Name = "btnTrain";
            btnTrain.Size = new Size(160, 38);
            btnTrain.Text = "Modeli Eğit";
            btnTrain.UseVisualStyleBackColor = false;
            btnTrain.Click += btnTrain_Click;
            //
            // btnReloadModel
            //
            btnReloadModel.FlatStyle = FlatStyle.Flat;
            btnReloadModel.Name = "btnReloadModel";
            btnReloadModel.Size = new Size(160, 38);
            btnReloadModel.Text = "Kayıtlı Modeli Yükle";
            btnReloadModel.Click += btnReloadModel_Click;
            //
            // trainProgressPanel
            //
            trainProgressPanel.ColumnCount = 2;
            trainProgressPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            trainProgressPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            trainProgressPanel.Controls.Add(progressTrain, 0, 0);
            trainProgressPanel.Controls.Add(lblTrainPhase, 1, 0);
            trainProgressPanel.Dock = DockStyle.Top;
            trainProgressPanel.Name = "trainProgressPanel";
            trainProgressPanel.RowCount = 1;
            trainProgressPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            trainProgressPanel.Size = new Size(1148, 36);
            //
            // progressTrain
            //
            progressTrain.Dock = DockStyle.Fill;
            progressTrain.Margin = new Padding(3, 8, 3, 8);
            progressTrain.Name = "progressTrain";
            //
            // lblTrainPhase
            //
            lblTrainPhase.Anchor = AnchorStyles.Left;
            lblTrainPhase.AutoSize = true;
            lblTrainPhase.ForeColor = Color.DimGray;
            lblTrainPhase.Name = "lblTrainPhase";
            lblTrainPhase.Text = "Hazır";
            //
            // txtLog
            //
            txtLog.BackColor = Color.FromArgb(15, 23, 42);
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Consolas", 9.75F);
            txtLog.ForeColor = Color.FromArgb(226, 232, 240);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            //
            // tabBatch
            //
            tabBatch.BackColor = Color.White;
            tabBatch.Controls.Add(listBatch);
            tabBatch.Controls.Add(batchTop);
            tabBatch.Name = "tabBatch";
            tabBatch.Padding = new Padding(12);
            tabBatch.Text = "Toplu Tahmin";
            //
            // batchTop
            //
            batchTop.Controls.Add(btnBatchFolder);
            batchTop.Controls.Add(btnBatchTest);
            batchTop.Controls.Add(btnExportCsv);
            batchTop.Controls.Add(progressBatch);
            batchTop.Controls.Add(lblBatchSummary);
            batchTop.Dock = DockStyle.Top;
            batchTop.Name = "batchTop";
            batchTop.Size = new Size(1148, 52);
            batchTop.WrapContents = false;
            //
            // btnBatchFolder
            //
            btnBatchFolder.BackColor = Color.FromArgb(37, 99, 235);
            btnBatchFolder.FlatAppearance.BorderSize = 0;
            btnBatchFolder.FlatStyle = FlatStyle.Flat;
            btnBatchFolder.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnBatchFolder.ForeColor = Color.White;
            btnBatchFolder.Name = "btnBatchFolder";
            btnBatchFolder.Size = new Size(200, 38);
            btnBatchFolder.Text = "Klasör Seç ve Tahmin Et";
            btnBatchFolder.UseVisualStyleBackColor = false;
            btnBatchFolder.Click += btnBatchFolder_Click;
            //
            // btnBatchTest
            //
            btnBatchTest.FlatStyle = FlatStyle.Flat;
            btnBatchTest.Name = "btnBatchTest";
            btnBatchTest.Size = new Size(190, 38);
            btnBatchTest.Text = "Test Resimleriyle Dene";
            btnBatchTest.Click += btnBatchTest_Click;
            //
            // btnExportCsv
            //
            btnExportCsv.Enabled = false;
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(160, 38);
            btnExportCsv.Text = "CSV Olarak Kaydet...";
            btnExportCsv.Click += btnExportCsv_Click;
            //
            // progressBatch
            //
            progressBatch.Margin = new Padding(12, 12, 3, 3);
            progressBatch.Name = "progressBatch";
            progressBatch.Size = new Size(160, 18);
            //
            // lblBatchSummary
            //
            lblBatchSummary.AutoSize = true;
            lblBatchSummary.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblBatchSummary.Margin = new Padding(12, 12, 3, 0);
            lblBatchSummary.Name = "lblBatchSummary";
            lblBatchSummary.Text = "";
            //
            // listBatch
            //
            listBatch.Columns.AddRange(new ColumnHeader[] { colFile, colPredicted, colConfidence, colActual, colResult });
            listBatch.Dock = DockStyle.Fill;
            listBatch.FullRowSelect = true;
            listBatch.GridLines = true;
            listBatch.Name = "listBatch";
            listBatch.UseCompatibleStateImageBehavior = false;
            listBatch.View = View.Details;
            listBatch.DoubleClick += listBatch_DoubleClick;
            //
            // columns
            //
            colFile.Text = "Dosya";
            colFile.Width = 380;
            colPredicted.Text = "Tahmin";
            colPredicted.Width = 170;
            colConfidence.Text = "Güven";
            colConfidence.Width = 90;
            colActual.Text = "Gerçek (klasör)";
            colActual.Width = 170;
            colResult.Text = "Sonuç";
            colResult.Width = 260;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1180, 24);
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Hazır";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1180, 742);
            Controls.Add(tabControl);
            Controls.Add(headerPanel);
            Controls.Add(statusStrip);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(1120, 680);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ML.NET Görüntü Sınıflandırıcı — YMH219";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            modePanel.ResumeLayout(false);
            modePanel.PerformLayout();
            tabControl.ResumeLayout(false);
            tabPredict.ResumeLayout(false);
            predictLayout.ResumeLayout(false);
            imagePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            imageButtons.ResumeLayout(false);
            imageButtons.PerformLayout();
            resultPanel.ResumeLayout(false);
            tabTrain.ResumeLayout(false);
            tabTrain.PerformLayout();
            trainTop.ResumeLayout(false);
            trainTop.PerformLayout();
            trainSettings.ResumeLayout(false);
            trainSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numEpochs).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBatch).EndInit();
            trainProgressPanel.ResumeLayout(false);
            trainProgressPanel.PerformLayout();
            tabBatch.ResumeLayout(false);
            batchTop.ResumeLayout(false);
            batchTop.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel headerPanel;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblModelStatus;
        private FlowLayoutPanel modePanel;
        private Label lblMode;
        private RadioButton rbFlower;
        private RadioButton rbGeneral;
        private TabControl tabControl;
        private TabPage tabPredict;
        private TableLayoutPanel predictLayout;
        private Panel imagePanel;
        private PictureBox pictureBox;
        private FlowLayoutPanel imageButtons;
        private Button btnSelectImage;
        private Button btnSampleImage;
        private Label lblImageInfo;
        private Panel resultPanel;
        private UI.ScoreBarsView scoreBars;
        private Label lblAllScores;
        private Label lblDuration;
        private Label lblUncertain;
        private Label lblConfidence;
        private Label lblPredicted;
        private Label lblResultCaption;
        private TabPage tabTrain;
        private TextBox txtLog;
        private TableLayoutPanel trainTop;
        private Label lblDatasetCaption;
        private TextBox txtDatasetPath;
        private Button btnBrowseDataset;
        private Label lblDatasetSummary;
        private FlowLayoutPanel trainSettings;
        private Label lblEpochs;
        private NumericUpDown numEpochs;
        private Label lblBatch;
        private NumericUpDown numBatch;
        private Button btnTrain;
        private Button btnReloadModel;
        private TableLayoutPanel trainProgressPanel;
        private ProgressBar progressTrain;
        private Label lblTrainPhase;
        private TabPage tabBatch;
        private ListView listBatch;
        private ColumnHeader colFile;
        private ColumnHeader colPredicted;
        private ColumnHeader colConfidence;
        private ColumnHeader colActual;
        private ColumnHeader colResult;
        private FlowLayoutPanel batchTop;
        private Button btnBatchFolder;
        private Button btnBatchTest;
        private Button btnExportCsv;
        private ProgressBar progressBatch;
        private Label lblBatchSummary;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
    }
}
