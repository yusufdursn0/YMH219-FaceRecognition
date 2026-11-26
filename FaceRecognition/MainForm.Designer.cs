namespace FaceRecognition
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pbView = new PictureBox();
            lblCamera = new Label();
            numCamera = new NumericUpDown();
            btnStartCamera = new Button();
            btnStopCamera = new Button();
            btnOpenImage = new Button();
            lblFaceCount = new Label();
            grpTrain = new GroupBox();
            lblTrainInfo = new Label();
            btnOpenDataset = new Button();
            lstSamples = new ListBox();
            btnTrain = new Button();
            btnAddSample = new Button();
            txtLabel = new TextBox();
            lblLabel = new Label();
            grpResult = new GroupBox();
            chkSaveFaces = new CheckBox();
            lstResults = new ListBox();
            lblStatus = new Label();
            frameTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pbView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCamera).BeginInit();
            grpTrain.SuspendLayout();
            grpResult.SuspendLayout();
            SuspendLayout();
            //
            // pbView
            //
            pbView.BackColor = Color.Black;
            pbView.BorderStyle = BorderStyle.FixedSingle;
            pbView.Location = new Point(12, 52);
            pbView.Name = "pbView";
            pbView.Size = new Size(640, 480);
            pbView.SizeMode = PictureBoxSizeMode.Zoom;
            pbView.TabIndex = 0;
            pbView.TabStop = false;
            //
            // lblCamera
            //
            lblCamera.AutoSize = true;
            lblCamera.Location = new Point(12, 18);
            lblCamera.Name = "lblCamera";
            lblCamera.Text = "Kamera no:";
            //
            // numCamera
            //
            numCamera.Location = new Point(85, 14);
            numCamera.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numCamera.Name = "numCamera";
            numCamera.Size = new Size(45, 23);
            numCamera.TabIndex = 1;
            //
            // btnStartCamera
            //
            btnStartCamera.Location = new Point(140, 10);
            btnStartCamera.Name = "btnStartCamera";
            btnStartCamera.Size = new Size(120, 32);
            btnStartCamera.TabIndex = 2;
            btnStartCamera.Text = "Kamera Baslat";
            btnStartCamera.UseVisualStyleBackColor = true;
            btnStartCamera.Click += btnStartCamera_Click;
            //
            // btnStopCamera
            //
            btnStopCamera.Location = new Point(266, 10);
            btnStopCamera.Name = "btnStopCamera";
            btnStopCamera.Size = new Size(120, 32);
            btnStopCamera.TabIndex = 3;
            btnStopCamera.Text = "Kamera Durdur";
            btnStopCamera.UseVisualStyleBackColor = true;
            btnStopCamera.Click += btnStopCamera_Click;
            //
            // btnOpenImage
            //
            btnOpenImage.Location = new Point(392, 10);
            btnOpenImage.Name = "btnOpenImage";
            btnOpenImage.Size = new Size(120, 32);
            btnOpenImage.TabIndex = 4;
            btnOpenImage.Text = "Goruntu Sec";
            btnOpenImage.UseVisualStyleBackColor = true;
            btnOpenImage.Click += btnOpenImage_Click;
            //
            // lblFaceCount
            //
            lblFaceCount.AutoSize = true;
            lblFaceCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFaceCount.Location = new Point(530, 17);
            lblFaceCount.Name = "lblFaceCount";
            lblFaceCount.Text = "Algilanan yuz: 0";
            //
            // grpTrain
            //
            grpTrain.Controls.Add(lblTrainInfo);
            grpTrain.Controls.Add(btnOpenDataset);
            grpTrain.Controls.Add(lstSamples);
            grpTrain.Controls.Add(btnTrain);
            grpTrain.Controls.Add(btnAddSample);
            grpTrain.Controls.Add(txtLabel);
            grpTrain.Controls.Add(lblLabel);
            grpTrain.Location = new Point(665, 46);
            grpTrain.Name = "grpTrain";
            grpTrain.Size = new Size(300, 260);
            grpTrain.TabIndex = 5;
            grpTrain.TabStop = false;
            grpTrain.Text = "Ornek Ekleme / Egitim";
            //
            // lblLabel
            //
            lblLabel.AutoSize = true;
            lblLabel.Location = new Point(10, 27);
            lblLabel.Name = "lblLabel";
            lblLabel.Text = "Etiket (isim):";
            //
            // txtLabel
            //
            txtLabel.Location = new Point(95, 23);
            txtLabel.Name = "txtLabel";
            txtLabel.Size = new Size(195, 23);
            txtLabel.TabIndex = 0;
            //
            // btnAddSample
            //
            btnAddSample.Location = new Point(10, 55);
            btnAddSample.Name = "btnAddSample";
            btnAddSample.Size = new Size(138, 32);
            btnAddSample.TabIndex = 1;
            btnAddSample.Text = "Yuzu Ornek Ekle";
            btnAddSample.UseVisualStyleBackColor = true;
            btnAddSample.Click += btnAddSample_Click;
            //
            // btnTrain
            //
            btnTrain.Location = new Point(152, 55);
            btnTrain.Name = "btnTrain";
            btnTrain.Size = new Size(138, 32);
            btnTrain.TabIndex = 2;
            btnTrain.Text = "Modeli Egit";
            btnTrain.UseVisualStyleBackColor = true;
            btnTrain.Click += btnTrain_Click;
            //
            // lstSamples
            //
            lstSamples.Location = new Point(10, 95);
            lstSamples.Name = "lstSamples";
            lstSamples.Size = new Size(280, 94);
            lstSamples.TabIndex = 3;
            //
            // btnOpenDataset
            //
            btnOpenDataset.Location = new Point(10, 195);
            btnOpenDataset.Name = "btnOpenDataset";
            btnOpenDataset.Size = new Size(138, 28);
            btnOpenDataset.TabIndex = 4;
            btnOpenDataset.Text = "Ornek Klasorunu Ac";
            btnOpenDataset.UseVisualStyleBackColor = true;
            btnOpenDataset.Click += btnOpenDataset_Click;
            //
            // lblTrainInfo
            //
            lblTrainInfo.Location = new Point(10, 228);
            lblTrainInfo.Name = "lblTrainInfo";
            lblTrainInfo.Size = new Size(280, 28);
            lblTrainInfo.Text = "Her etiket icin 5-10 ornek eklemeniz onerilir.";
            //
            // grpResult
            //
            grpResult.Controls.Add(chkSaveFaces);
            grpResult.Controls.Add(lstResults);
            grpResult.Location = new Point(665, 312);
            grpResult.Name = "grpResult";
            grpResult.Size = new Size(300, 220);
            grpResult.TabIndex = 6;
            grpResult.TabStop = false;
            grpResult.Text = "Tanima Sonuclari";
            //
            // lstResults
            //
            lstResults.HorizontalScrollbar = true;
            lstResults.Location = new Point(10, 22);
            lstResults.Name = "lstResults";
            lstResults.Size = new Size(280, 154);
            lstResults.TabIndex = 0;
            //
            // chkSaveFaces
            //
            chkSaveFaces.AutoSize = true;
            chkSaveFaces.Location = new Point(10, 188);
            chkSaveFaces.Name = "chkSaveFaces";
            chkSaveFaces.TabIndex = 1;
            chkSaveFaces.Text = "Algilanan yuzleri klasore kaydet";
            chkSaveFaces.UseVisualStyleBackColor = true;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 542);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Durum";
            //
            // frameTimer
            //
            frameTimer.Interval = 40;
            frameTimer.Tick += frameTimer_Tick;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(977, 568);
            Controls.Add(lblStatus);
            Controls.Add(grpResult);
            Controls.Add(grpTrain);
            Controls.Add(lblFaceCount);
            Controls.Add(btnOpenImage);
            Controls.Add(btnStopCamera);
            Controls.Add(btnStartCamera);
            Controls.Add(numCamera);
            Controls.Add(lblCamera);
            Controls.Add(pbView);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - OpenCV ile Yuz Algilama ve Tanima";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)pbView).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCamera).EndInit();
            grpTrain.ResumeLayout(false);
            grpTrain.PerformLayout();
            grpResult.ResumeLayout(false);
            grpResult.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbView;
        private Label lblCamera;
        private NumericUpDown numCamera;
        private Button btnStartCamera;
        private Button btnStopCamera;
        private Button btnOpenImage;
        private Label lblFaceCount;
        private GroupBox grpTrain;
        private Label lblTrainInfo;
        private Button btnOpenDataset;
        private ListBox lstSamples;
        private Button btnTrain;
        private Button btnAddSample;
        private TextBox txtLabel;
        private Label lblLabel;
        private GroupBox grpResult;
        private CheckBox chkSaveFaces;
        private ListBox lstResults;
        private Label lblStatus;
        private System.Windows.Forms.Timer frameTimer;
    }
}
