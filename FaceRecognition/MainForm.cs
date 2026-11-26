using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    public partial class MainForm : Form
    {
        private readonly CameraManager camera = new CameraManager();
        private FaceDetector detector;
        private FaceRecognizerService recognizer;

        private Mat currentFrame;          // ekranda gosterilen son goruntu
        private Rect[] currentFaces = new Rect[0];
        private DateTime lastFaceSave = DateTime.MinValue;

        private readonly string modelPath = Path.Combine(AppContext.BaseDirectory, "Models", "haarcascade_frontalface_default.xml");
        private readonly string datasetPath = Path.Combine(AppContext.BaseDirectory, "Dataset");
        private readonly string detectedPath = Path.Combine(AppContext.BaseDirectory, "DetectedFaces");

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                detector = new FaceDetector(modelPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\nYuz algilama devre disi birakildi.", "Model Hatasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try
            {
                recognizer = new FaceRecognizerService(datasetPath);
                RefreshSampleList();

                // daha once ornek eklendiyse otomatik egitmeyi dene
                if (recognizer.GetSampleCounts().Count(x => x.Value > 0) >= 2)
                    TrainModel(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tanima modulu baslatilamadi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateStatus();
        }

        #region Kamera ve resim

        private void btnStartCamera_Click(object sender, EventArgs e)
        {
            try
            {
                camera.Start((int)numCamera.Value);
                frameTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kamera Hatasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            UpdateStatus();
        }

        private void btnStopCamera_Click(object sender, EventArgs e)
        {
            frameTimer.Stop();
            camera.Stop();
            UpdateStatus();
        }

        private void btnOpenImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Resim dosyalari|*.jpg;*.jpeg;*.png;*.bmp";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                // resim secilirse kamerayi durduruyoruz
                frameTimer.Stop();
                camera.Stop();

                Mat image = Cv2.ImRead(dialog.FileName, ImreadModes.Color);
                if (image.Empty())
                {
                    image.Dispose();
                    MessageBox.Show("Resim okunamadi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ProcessFrame(image);
                UpdateStatus();
            }
        }

        private void frameTimer_Tick(object sender, EventArgs e)
        {
            Mat frame = camera.ReadFrame();
            if (frame == null)
            {
                frameTimer.Stop();
                camera.Stop();
                UpdateStatus();
                MessageBox.Show("Kameradan goruntu alinamadi.", "Kamera Hatasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ProcessFrame(frame);
        }

        #endregion

        /// <summary>
        /// Goruntudeki yuzleri bulur, tanir, dikdortgen cizer ve PictureBox'ta gosterir.
        /// </summary>
        private void ProcessFrame(Mat frame)
        {
            currentFrame?.Dispose();
            currentFrame = frame;

            currentFaces = detector != null ? detector.Detect(frame) : new Rect[0];

            using (Mat display = frame.Clone())
            {
                lstResults.Items.Clear();

                for (int i = 0; i < currentFaces.Length; i++)
                {
                    Rect face = currentFaces[i];
                    PredictionResult result = recognizer.Predict(frame, face);

                    Scalar color = result.Label == "Bilinmiyor" || result.Label == "Egitilmedi"
                        ? Scalar.Orange : Scalar.LimeGreen;

                    Cv2.Rectangle(display, face, color, 2);

                    string text = result.Label;
                    if (recognizer.IsTrained)
                        text += " %" + result.Confidence.ToString("0");

                    Cv2.PutText(display, text, new OpenCvSharp.Point(face.X, Math.Max(20, face.Y - 8)),
                        HersheyFonts.HersheySimplex, 0.7, color, 2);

                    lstResults.Items.Add("Yuz " + (i + 1) + ": " + result.Label +
                        (recognizer.IsTrained ? "  (guven %" + result.Confidence.ToString("0") + ", mesafe " + result.Distance.ToString("0.0") + ")" : ""));
                }

                if (chkSaveFaces.Checked && currentFaces.Length > 0)
                    SaveDetectedFaces(frame);

                ShowImage(display);
            }

            lblFaceCount.Text = "Algilanan yuz: " + currentFaces.Length;
        }

        private void ShowImage(Mat mat)
        {
            Image old = pbView.Image;
            pbView.Image = BitmapConverter.ToBitmap(mat);
            old?.Dispose();
        }

        // Kamera acikken her karede kaydetmesin diye saniyede en fazla bir kez kaydediyoruz
        private void SaveDetectedFaces(Mat frame)
        {
            if ((DateTime.Now - lastFaceSave).TotalSeconds < 1)
                return;
            lastFaceSave = DateTime.Now;

            try
            {
                Directory.CreateDirectory(detectedPath);
                for (int i = 0; i < currentFaces.Length; i++)
                {
                    Rect safe = currentFaces[i].Intersect(new Rect(0, 0, frame.Width, frame.Height));
                    using (Mat roi = new Mat(frame, safe))
                    {
                        string file = Path.Combine(detectedPath, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + "_" + i + ".png");
                        Cv2.ImWrite(file, roi);
                    }
                }
            }
            catch (Exception ex)
            {
                chkSaveFaces.Checked = false;
                MessageBox.Show("Yuzler kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Egitim

        private void btnAddSample_Click(object sender, EventArgs e)
        {
            if (currentFrame == null || currentFaces.Length == 0)
            {
                MessageBox.Show("Goruntude yuz bulunamadi. Once kamerayi acin veya bir resim secin.", "Uyari",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // birden fazla yuz varsa en buyugunu ornek olarak aliyoruz
                Rect biggest = currentFaces.OrderByDescending(r => r.Width * r.Height).First();
                recognizer.AddSample(currentFrame, biggest, txtLabel.Text);
                RefreshSampleList();
                lblTrainInfo.Text = "Ornek eklendi. Degisikliklerin etkili olmasi icin modeli egitin.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTrain_Click(object sender, EventArgs e)
        {
            TrainModel(true);
        }

        private void TrainModel(bool showMessage)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                recognizer.Train();
                lblTrainInfo.Text = "Model egitildi (" + DateTime.Now.ToString("HH:mm:ss") + ")";
                if (showMessage)
                    MessageBox.Show("Model basariyla egitildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblTrainInfo.Text = "Model egitilemedi.";
                if (showMessage)
                    MessageBox.Show(ex.Message, "Egitim Hatasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            UpdateStatus();
        }

        private void RefreshSampleList()
        {
            lstSamples.Items.Clear();
            foreach (var pair in recognizer.GetSampleCounts())
                lstSamples.Items.Add(pair.Key + "  -  " + pair.Value + " ornek");
        }

        private void btnOpenDataset_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(datasetPath);
            System.Diagnostics.Process.Start("explorer.exe", datasetPath);
        }

        #endregion

        private void UpdateStatus()
        {
            btnStartCamera.Enabled = !camera.IsRunning;
            btnStopCamera.Enabled = camera.IsRunning;
            numCamera.Enabled = !camera.IsRunning;

            string cam = camera.IsRunning ? "Kamera: Acik" : "Kamera: Kapali";
            string model = detector == null ? "Algilama modeli: YOK" : "Algilama modeli: Yuklendi";
            string train = recognizer != null && recognizer.IsTrained ? "Tanima: Egitildi" : "Tanima: Egitilmedi";
            lblStatus.Text = cam + "   |   " + model + "   |   " + train;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            frameTimer.Stop();
            camera.Dispose();
            detector?.Dispose();
            recognizer?.Dispose();
            currentFrame?.Dispose();
        }
    }
}
