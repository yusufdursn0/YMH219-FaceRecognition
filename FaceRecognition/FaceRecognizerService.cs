using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition
{
    /// <summary>
    /// LBPH algoritmasi ile yuz tanima yapar.
    /// Ornekler Dataset/[etiket]/*.png seklinde klasorlerde tutulur.
    /// </summary>
    public class FaceRecognizerService : IDisposable
    {
        public const int FaceSize = 100;

        // LBPH mesafe degeri bu degerden buyukse "Bilinmiyor" diyoruz
        public double Threshold { get; set; } = 80;

        private readonly string datasetPath;
        private LBPHFaceRecognizer recognizer;
        private readonly Dictionary<int, string> labelNames = new Dictionary<int, string>();

        public bool IsTrained { get; private set; }

        public FaceRecognizerService(string datasetPath)
        {
            this.datasetPath = datasetPath;
            Directory.CreateDirectory(datasetPath);
        }

        /// <summary>
        /// Yuz bolgesini gri ve sabit boyuta getirip etiketin klasorune kaydeder.
        /// </summary>
        public void AddSample(Mat image, Rect faceRect, string label)
        {
            label = label.Trim();
            if (label == "")
                throw new ArgumentException("Etiket (isim) bos olamaz.");

            foreach (char c in Path.GetInvalidFileNameChars())
            {
                if (label.Contains(c))
                    throw new ArgumentException("Etikette gecersiz karakter var: " + c);
            }

            string folder = Path.Combine(datasetPath, label);
            Directory.CreateDirectory(folder);

            using (Mat face = PrepareFace(image, faceRect))
            {
                string file = Path.Combine(folder, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png");
                Cv2.ImWrite(file, face);
            }
        }

        /// <summary>
        /// Her etiket icin kac ornek oldugunu dondurur.
        /// </summary>
        public Dictionary<string, int> GetSampleCounts()
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            foreach (string dir in Directory.GetDirectories(datasetPath))
            {
                counts[Path.GetFileName(dir)] = Directory.GetFiles(dir, "*.png").Length;
            }
            return counts;
        }

        public void Train()
        {
            List<Mat> images = new List<Mat>();
            List<int> labels = new List<int>();
            labelNames.Clear();

            int id = 0;
            foreach (string dir in Directory.GetDirectories(datasetPath))
            {
                string[] files = Directory.GetFiles(dir, "*.png");
                if (files.Length == 0)
                    continue;

                labelNames[id] = Path.GetFileName(dir);
                foreach (string file in files)
                {
                    Mat img = Cv2.ImRead(file, ImreadModes.Grayscale);
                    if (img.Empty())
                        continue;
                    Cv2.Resize(img, img, new OpenCvSharp.Size(FaceSize, FaceSize));
                    images.Add(img);
                    labels.Add(id);
                }
                id++;
            }

            if (labelNames.Count < 2)
            {
                foreach (Mat m in images) m.Dispose();
                throw new InvalidOperationException("Egitim icin en az 2 farkli etikete ait ornek gerekli. Su an etiket sayisi: " + labelNames.Count);
            }

            recognizer?.Dispose();
            recognizer = LBPHFaceRecognizer.Create();
            recognizer.Train(images, labels);
            IsTrained = true;

            foreach (Mat m in images)
                m.Dispose();
        }

        /// <summary>
        /// Yuzun kime ait oldugunu tahmin eder. Guven skoru 0-100 arasi yaklasik bir degerdir.
        /// </summary>
        public PredictionResult Predict(Mat image, Rect faceRect)
        {
            if (!IsTrained)
                return new PredictionResult("Egitilmedi", 0, 0);

            using (Mat face = PrepareFace(image, faceRect))
            {
                recognizer.Predict(face, out int label, out double distance);

                // mesafe kucukse benzerlik yuksek, bunu kabaca yuzdeye ceviriyoruz
                double confidence = Math.Max(0, 100 - distance);

                if (label < 0 || distance > Threshold || !labelNames.ContainsKey(label))
                    return new PredictionResult("Bilinmiyor", confidence, distance);

                return new PredictionResult(labelNames[label], confidence, distance);
            }
        }

        private static Mat PrepareFace(Mat image, Rect faceRect)
        {
            // dikdortgen goruntunun disina tasmasin
            Rect safe = faceRect.Intersect(new Rect(0, 0, image.Width, image.Height));
            using (Mat roi = new Mat(image, safe))
            {
                Mat gray = FaceDetector.ToGray(roi);
                Cv2.Resize(gray, gray, new OpenCvSharp.Size(FaceSize, FaceSize));
                return gray;
            }
        }

        public void Dispose()
        {
            recognizer?.Dispose();
        }
    }

    public class PredictionResult
    {
        public string Label { get; private set; }
        public double Confidence { get; private set; }
        public double Distance { get; private set; }

        public PredictionResult(string label, double confidence, double distance)
        {
            Label = label;
            Confidence = confidence;
            Distance = distance;
        }
    }
}
