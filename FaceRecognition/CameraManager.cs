using OpenCvSharp;

namespace FaceRecognition
{
    /// <summary>
    /// VideoCapture ile kameradan kare okuyan basit sinif.
    /// </summary>
    public class CameraManager : IDisposable
    {
        private VideoCapture capture;

        public bool IsRunning
        {
            get { return capture != null && capture.IsOpened(); }
        }

        public void Start(int cameraIndex)
        {
            Stop();
            capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);
            if (!capture.IsOpened())
            {
                capture.Dispose();
                capture = null;
                throw new InvalidOperationException("Kamera acilamadi. Kameranin bagli oldugundan ve baska bir uygulama tarafindan kullanilmadigindan emin olun.");
            }
        }

        /// <summary>
        /// Yeni bir kare okur, okunamazsa null doner.
        /// </summary>
        public Mat ReadFrame()
        {
            if (!IsRunning)
                return null;

            Mat frame = new Mat();
            if (!capture.Read(frame) || frame.Empty())
            {
                frame.Dispose();
                return null;
            }
            return frame;
        }

        public void Stop()
        {
            if (capture != null)
            {
                capture.Release();
                capture.Dispose();
                capture = null;
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
