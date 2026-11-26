using OpenCvSharp;

namespace FaceRecognition
{
    /// <summary>
    /// Haar Cascade modeli ile goruntudeki yuzleri bulan sinif.
    /// </summary>
    public class FaceDetector : IDisposable
    {
        private readonly CascadeClassifier cascade;

        public FaceDetector(string cascadePath)
        {
            if (!File.Exists(cascadePath))
                throw new FileNotFoundException("Yuz algilama model dosyasi bulunamadi: " + cascadePath);

            cascade = new CascadeClassifier(cascadePath);
            if (cascade.Empty())
                throw new InvalidOperationException("Model dosyasi okunamadi veya bozuk: " + cascadePath);
        }

        /// <summary>
        /// Renkli goruntudeki tum yuzlerin konumlarini dondurur.
        /// </summary>
        public Rect[] Detect(Mat image)
        {
            using (Mat gray = ToGray(image))
            {
                return cascade.DetectMultiScale(gray, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));
            }
        }

        public static Mat ToGray(Mat image)
        {
            Mat gray = new Mat();
            if (image.Channels() == 1)
                image.CopyTo(gray);
            else
                Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);

            // isik farklarini azaltmak icin histogram esitleme
            Cv2.EqualizeHist(gray, gray);
            return gray;
        }

        public void Dispose()
        {
            cascade.Dispose();
        }
    }
}
