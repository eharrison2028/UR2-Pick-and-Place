using Emgu.CV;
using System;
using System.Diagnostics;
using System.Windows.Forms;
using Emgu.CV.Structure;
using System.Drawing;
using System.Threading;
using System.Collections.Specialized;
using Emgu.CV.CvEnum;
using Emgu.CV.Util;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Dynamic;
using System.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Net.Security;
using System.Collections.Immutable;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using System.ComponentModel.Design;
using System.Security.Cryptography;
using System.IO;
using System.Globalization;

namespace pc_app
{
    public partial class Form1 : Form
    {
        // Adapted from UR2 CS Lecture 1B and Lab 02
        VideoCapture _capture; 
        Thread _captureThread;

        volatile bool _running;
        int _displayPending;
        volatile bool useLoadDialog;
        volatile bool useLiveCapture;
        volatile bool homed;
        volatile string filePath = string.Empty;
        private SerialPort _serialPort;// = new SerialPort("COM4", 9600);
        private readonly StringBuilder _rx = new StringBuilder();
        private bool waitingForMessage = false;
        private List<Detection> _latestDetections = new List<Detection>();
        private double[] _paperToRobot;

        //adapted from UR2 CS Lab 06 and Lecture 3
        private static readonly string CalibrationPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"paper-to-robot.txt"); 
        private readonly List<PointF> _calibrationPixels = new List<PointF>();
        private enum SortState { Idle, Scan, Select, Send, Wait, Verify, Finished, Error}
        private SortState _state = SortState.Idle;
        private readonly Stopwatch _replyTimer = new Stopwatch();
        private readonly List<Detection> _skipped = new List<Detection>();
        private Detection _target;
        //adapted from UR2 CS Lab 04 and Lecture 6
        private string _sortReply;
        private bool _commandPending;
        private bool _stopReported;
        private int _attemptRetries, _sortedCount, _retryCount;
        private long _frameId, _lastFrameId, _frameStartedAt, _freshAfter;
        private int _stableCount;
        private List<Detection> _previousFrame;
        private const float MatchPixels = 12;
        private DateTime _lastUpdateAt;
        char bin = ' ';
        //TrackBar thresh;
        volatile int sthresh = 0;
        public Form1()
        {
            InitializeComponent();
            //adapted from UR2 CS Lab 03 and Lecture 3
            saturationControl.Minimum = 0;
            saturationControl.Maximum = 255;
            saturationControl.Value = 6;

            sthresh = saturationControl.Value;
            saturationControl.ValueChanged += saturationControl_Scroll;
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            // Adapted from UR2 CS Lecture 1B and Lab 02
            //create the capture object and processing thread
            _capture = new VideoCapture(1); //0 -> device webcam 1 -> external webcam 
            comPortSelect.Items.Clear();

            if (!_capture.IsOpened)
            {
                _capture.Dispose();
                _capture = null;
                //return;
            }
            _running = true;
            _captureThread = new Thread(ProcessLoop);
            _captureThread.IsBackground = true;
            useLiveCapture = _capture != null;
            _captureThread.Start();

            //adapted from UR2 CS Lab 04
            comPortSelect.Items.AddRange(SerialPort.GetPortNames());
            if (comPortSelect.Items.Count > 0)
            {
                comPortSelect.SelectedIndex = 0;
            }
            else
            {
                connectionLabel.Text = "No COM ports detected";
            }

            LoadCalibration();
        }

        //adapted from UR2 CS Lab 04 and Lecture 6
        private void Port_DataRecieved(object sender, SerialDataReceivedEventArgs e)
        {
            string chunk = _serialPort.ReadExisting();
            lock (_rx)
            {
                _rx.Append(chunk);
                string all = _rx.ToString();
                int nl;
                while ((nl = all.IndexOf('\n')) >= 0)
                {
                    string line = all.Substring(0, nl).TrimEnd('\r');
                    all = all.Substring(nl + 1);
                    BeginInvoke(new Action(() => HandleLine(line)));
                }
                //adapted from UR2 CS Lab 04 and Lecture 6
                _rx.Clear().Append(all);

            }
        }

        //adapted from UR2 CS Lab 4
        private void HandleLine(string line)
        {
            DateTime receivedAt = DateTime.Now;
            serialCommandsList.Items.Add(DateTime.Now.ToString("HH:mm:ss.fff") + "<- " + line + Environment.NewLine);
            serialCommandsList.TopIndex = serialCommandsList.Items.Count - 1;
            if (line == "ERR,STOP")
            {
                _stopReported = true;
            }

            if (_commandPending && (line == "DONE" || line == "DONE,h" || line == "ERR" || line.StartsWith("ERR,", StringComparison.Ordinal)))
            {
                _sortReply = line;
                _commandPending = false;
            }
            if (waitingForMessage && line == "DONE")
            {
                double seconds = (receivedAt - _lastUpdateAt).TotalSeconds;
                FinishMotion("DONE in " + seconds.ToString("F2") + " s");
            }
            else if (waitingForMessage && (line == "ERR" || line.StartsWith("ERR,")))
            {
                FinishMotion(line);
            }
        }
        private void SendLine(string line)
        {
            if (_serialPort != null)
            {
                bool isMotion = line.StartsWith("S,") || line.StartsWith("P,");
                _serialPort.WriteLine(line);
                DateTime sentAt = DateTime.Now;
                serialCommandsList.Items.Add(sentAt.ToString("HH:mm:ss.fff") + " -> " + line);
                serialCommandsList.TopIndex = serialCommandsList.Items.Count - 1;
                if (isMotion)
                {
                    _lastUpdateAt = sentAt;
                    waitingForMessage = true;
                    connectionLabel.Text = "Waiting for motion...";
                    messageTimer.Start();
                }
            }
            else
            {
                connectionLabel.Text = "COM Port Disconnected";
            }
        }
        private void FinishMotion(string message)
        {
            messageTimer.Stop();
            waitingForMessage = false;
            connectionLabel.Text = message;
        }

        private void SaveCalibration(double[] coefficients)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(CalibrationPath));

            string[] lines = coefficients
                .Select(value => value.ToString("R", CultureInfo.InvariantCulture))
                .ToArray();

            File.WriteAllLines(CalibrationPath, lines);
        }

        //adapted from UR2 CS Lab 06 
        private void LoadCalibration()
        {
            try
            {
                string[] lines = File.ReadAllLines(CalibrationPath);
                double[] coefficients = new double[6];

                if (lines.Length != coefficients.Length)
                {
                    connectionLabel.Text = "Calibration file must contain six values.";
                    return;
                }

                for (int i = 0; i < coefficients.Length; i++)
                {
                    if (!double.TryParse(lines[i], NumberStyles.Float,
                        CultureInfo.InvariantCulture, out coefficients[i]) ||
                        double.IsNaN(coefficients[i]) ||
                        double.IsInfinity(coefficients[i]))
                    {
                        connectionLabel.Text = "Calibration file contains an invalid value.";
                        return;
                    }
                }

                _paperToRobot = coefficients;
                connectionLabel.Text = "Saved calibration loaded.";
            }
            catch (FileNotFoundException)
            {
                //calibrate to create the file.
            }
            catch (DirectoryNotFoundException)
            {
                //calibration folder does not exist yet.
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                connectionLabel.Text = "Could not load calibration: " + ex.Message;
            }
        }
        private void ProcessLoop()
        {

            Stopwatch stopwatch = Stopwatch.StartNew();
            int frameCount = 0;
            double fps = 0;
            Mat H = null;
            bool prevFrameGood = false;
            //List<Detection> dets = new List<Detection>();
            //TrackBar thresh;// = threshold;
            //this.threshold.Scroll += new System.EventHandler(this.threshold_Scroll);
            //thresh = new TrackBar();
            //thresh.BeginInit();
            //thresh.ValueChanged += new EventHandler(Threshold_Scroll);
            //Controls.Add(thresh);

            // Adapted from UR2 CS Lecture 1B and Lab 02
            while (_running)
            {
                Mat frame = new Mat(); //initialize H mat so it remains persistant between different frames
                if (useLoadDialog)
                {
                    useLoadDialog = false;
                    string path = filePath;
                    //var openFile = new OpenFileDialog();
                    frame = CvInvoke.Imread(path, ImreadModes.ColorBgr);

                }
                else if (useLiveCapture && _capture != null && _capture.IsOpened)
                {
                    frame = _capture.QueryFrame();
                }
                else
                {
                    Thread.Sleep(20);
                    continue; //wait for user choice on input
                }

                if (frame == null || frame.IsEmpty)
                {
                    continue;
                }
                frameCount++;
                double elapsed = stopwatch.Elapsed.TotalSeconds;
                if (elapsed >= 1.0)
                {
                    fps = frameCount / elapsed;
                    frameCount = 0;
                    stopwatch.Restart();
                }
                string imageInfo = $"Size: {frame.Width}, {frame.Height}  FPS: {fps:F1}";
                Bitmap bitmap = frame.ToBitmap(); //get input image
                Invoke(new Action(() =>
                {
                    Image prevImage = webcamInput.Image;
                    webcamInput.Image = bitmap;
                    prevImage?.Dispose();
                }));
                // Paper detection adapted from UR2 CS Lab 03, Part 1, and Lecture 3, slide 30. Canny example from Lecture 2, slides 15–17.
                Mat gray = new Mat();
                Mat gaussian = new Mat();
                Mat binary = new Mat();
                //TrackBar T = new TrackBar();

                CvInvoke.CvtColor(frame, gray, ColorConversion.Bgr2Gray); //convert input image to grayscale
                CvInvoke.GaussianBlur(gray, gaussian, new Size(5, 5), 0, 0); //apply gaussian blur with 5x5 kernel size

                //Image<Gray, byte> gaussImg = gaussian.ToImage<Gray, byte>();
                CvInvoke.Threshold(gaussian, binary, 0, 255, ThresholdType.Binary | ThresholdType.Otsu); //apply otsu binary thresholding
                Mat edges = new Mat();
                CvInvoke.Canny(binary, edges, 100, 200);
                using (VectorOfVectorOfPoint contours = new VectorOfVectorOfPoint())
                using (Mat hierarchy = new Mat())
                {
                    CvInvoke.FindContours(binary, contours, hierarchy, RetrType.External, ChainApproxMethod.ChainApproxSimple); //find the contours in the binary thresholded image
                    int largestIndex = -1;
                    double largestArea = 0;
                    //VectorOfPoint paperC = Largest(contours);
                    for (int i = 0; i < contours.Size; i++) //iterate through all contours in the image
                    {
                        // Paper detection adapted from UR2 CS Lab 03, Part 1, and Lecture 3, slide 30. Canny example from Lecture 2, slides 15–17.
                        CvInvoke.DrawContours(frame, contours, i, new MCvScalar(0, 255, 0), 2);//draw the contours on the frame
                        VectorOfPoint c = contours[i];
                        double area = CvInvoke.ContourArea(c);
                        //adapted from UR2 CS Lecture 2
                        if (area > largestArea) //if the current contour has the largest area of all contours, save it
                        {
                            largestArea = area;
                            largestIndex = i;
                        }
                    }
                    if (largestIndex >= 0)
                    {
                        VectorOfPoint paper = contours[largestIndex];
                        if (CvInvoke.ContourArea(paper) < 300) continue;
                        using (VectorOfPoint approx = new VectorOfPoint())
                        {
                            // Paper detection adapted from UR2 CS Lab 03, Part 1, and Lecture 3, slide 30. Canny example from Lecture 2, slides 15–17.
                            double eps = 0.02 * CvInvoke.ArcLength(paper, true); //using an epsilon of 2%
                            CvInvoke.ApproxPolyDP(paper, approx, eps, true); //find the number of corners in the largest-area contour
                            Rectangle r = CvInvoke.BoundingRectangle(approx);
                            double ratio = (double)r.Width / r.Height; //adapted from UR2 CS Lecture 2
                            string name;
                            if (approx.Size == 3) name = "Triangle";
                            else if (approx.Size == 4) //if the largest contour has 4 corners, its the paper
                            {
                                //adapted from UR2 CS Lecture 2
                                name = (ratio > 0.9 && ratio < 1.1) ? "Square" : "Rectangle";
                                Point[] p = approx.ToArray();
                                // Perspective warp and last-good transform adapted from UR2 CS Lab 03, Part 2, and Lecture 3, slide 30.
                                Point tl = p.OrderBy(q => q.X + q.Y).First(); //get the location of the four corners of the paper
                                Point br = p.OrderBy(q => q.X + q.Y).Last();
                                Point tr = p.OrderBy(q => q.Y - q.X).First();
                                Point bl = p.OrderBy(q => q.Y - q.X).Last();
                                CvInvoke.PutText(frame, "TL", new Point(tl.X + 5, tl.Y - 15), FontFace.HersheySimplex, 0.6, new MCvScalar(0, 255, 0), 2); //label the four corners on the frame
                                CvInvoke.PutText(frame, "TR", new Point(tr.X - 5, tr.Y - 15), FontFace.HersheySimplex, 0.6, new MCvScalar(0, 255, 0), 2);
                                CvInvoke.PutText(frame, "BR", new Point(br.X - 5, br.Y + 20), FontFace.HersheySimplex, 0.6, new MCvScalar(0, 255, 0), 2);
                                CvInvoke.PutText(frame, "BL", new Point(bl.X - 15, bl.Y + 20), FontFace.HersheySimplex, 0.6, new MCvScalar(0, 255, 0), 2);
                                PointF[] corners = { tl, tr, br, bl }; //create vector of 2D corner points
                                PointF[] dst = { new PointF(0, 0), new PointF(559, 0), new PointF(559, 432), new PointF(0, 432) }; //create vector of 2D desired corner points
                                Mat myH = CvInvoke.GetPerspectiveTransform(corners, dst); //get the perspective transform that will bring the actual points to the desired points
                                H?.Dispose(); //dispose the old H transform
                                H = myH; //set H transform to new perspective transform

                            }
                            else if (approx.Size == 5) name = "Pentagon";
                            else name = "Circle";
                            CvInvoke.PutText(frame, name, new Point(r.X, r.Bottom + 15), FontFace.HersheySimplex, 0.5, new MCvScalar(255, 0, 255));
                        }
                    }

                }


                if (H != null) //if you have a recent transformation calculated
                {
                    Mat straightened = new Mat(); //create a new mat object
                    CvInvoke.WarpPerspective(frame, straightened, H, new Size(559, 432)); //perform the perspective warp
                    using (Mat mask = new Mat())
                    using (Mat hsv = new Mat())
                    {
                        Mat sat = new Mat();
                        Mat blurredsat = new Mat();
                        CvInvoke.CvtColor(straightened, hsv, ColorConversion.Bgr2Hsv); //convert the straightened frame to hsv
                        
                        //adapted from UR2 CS Lab 03 and Lecture 3
                        CvInvoke.ExtractChannel(hsv, sat, 1); //extract the saturation value from the hsv frame
                        CvInvoke.GaussianBlur(sat, blurredsat, new Size(5, 5), 0, 0); //perform gaussian blur with 5x5 kernel
                        CvInvoke.Threshold(blurredsat, mask, sthresh, 255, ThresholdType.Binary); //perform binary threshold based on saturation to isolate any colors other than white
                        var a = new Point(-1, -1);
                        Mat k = CvInvoke.GetStructuringElement(MorphShapes.Rectangle, new Size(5, 5), a);
                        var bv = new MCvScalar();
                        CvInvoke.MorphologyEx(mask, mask, MorphOp.Open, k, a, 1, BorderType.Default, bv); //clean the mask with morphology open with a 5x5 kernel
                        CvInvoke.Rectangle(mask, new Rectangle(0, 0, mask.Width, mask.Height), new MCvScalar(0), 16); //force the paper edge to appear black
                        int objectCount = 0;

                        //adaoted fron UR2 Lecture 3
                        List<Detection> dets = new List<Detection>();
                        Mat hierarchy = new Mat();
                        using (VectorOfVectorOfPoint contours = new VectorOfVectorOfPoint())
                        {
                            //adapted from UR2 CS Lab 03 and Lecture 3
                            CvInvoke.FindContours(mask, contours, hierarchy, RetrType.External, ChainApproxMethod.ChainApproxSimple);//use FindContours to find all of the contours within the saturation threshold
                            for (int i = 0; i < contours.Size; i++) //iterate through all of the contours
                            {
                                using (VectorOfPoint c = contours[i])
                                {
                                    if (CvInvoke.ContourArea(c) >= 800) //only use contours whose area is >= 800px
                                    {
                                        //adapted from UR2 CS Lab 03 and Lecture 3
                                        Moments m = CvInvoke.Moments(c); //use moments to calculate the centroid of each contour 
                                        if (m.M00 == 0) continue;
                                        double cx = m.M10 / m.M00, cy = m.M01 / m.M00;
                                        CvInvoke.Circle(straightened, new Point((int)cx, (int)cy), 5, new MCvScalar(0, 0, 0), -1); //draw a circle at the centroid location
                                        Rectangle box = CvInvoke.BoundingRectangle(c); //draw a bounding rectangle around the contour/shape
                                        CvInvoke.Rectangle(straightened, box, new MCvScalar(0, 255, 0), 2);
                                        double boxCx = box.X + box.Width / 2.0;
                                        double boxCy = box.Y + box.Height / 2.0;
                                        CvInvoke.Circle(straightened, new Point((int)boxCx, (int)boxCy), 4, new MCvScalar(255, 0, 0), 2);
                                        Debug.WriteLine($"{boxCx},{boxCy}");
                                        Mat indMask = new Mat(hsv.Rows, hsv.Cols, DepthType.Cv8U, 1);
                                        indMask.SetTo(new MCvScalar(0));
                                        CvInvoke.DrawContours(indMask, contours, i, new MCvScalar(255), -1);
                                        int objectPixelCount = CvInvoke.CountNonZero(indMask);
                                        string objectClass = Classify(c); //classify this contour
                                        CvInvoke.PutText(straightened, $"{objectClass}", new Point((int)cx - 10, (int)cy + 75), FontFace.HersheySimplex, 0.5, new MCvScalar(255, 0, 255)); //write the classification text on the ouput image
                                        const double S = 2.0;
                                        double xMm = cx / S, yMm = cy / S; //calculate centroid position
                                        double deg = 0;
                                        string bin = ""; //A = Square/rectangle, B=Triangle, C=Circle
                                        if (objectClass == "Rectangle") //if its a rectangle, calculate the long-axis angle and set the bin to be sorted in
                                        {
                                            double theta = 0.5 * Math.Atan2(2 * m.Mu11, m.Mu20 - m.Mu02);
                                            deg = theta * 180.0 / Math.PI;
                                            bin = "A";
                                        }
                                        else if (objectClass == "Triangle") bin = "B"; //sort other objects into their bin
                                        else if (objectClass == "Circle") bin = "C";
                                        else bin = "A";
                                        string command = $"<P,{xMm},{yMm},{deg},{bin}>"; //generate the command per object
                                        
                                        //adapted from UR2 Lecture 3
                                        Detection d = new Detection(); //create a new detection object
                                        d.Shape = objectClass; d.Color = "black"; d.X = xMm; d.Y = yMm; d.bin = bin; //set the new detection object info
                                        d.Center = new PointF((float)cx, (float)cy);
                                        d.Area = CvInvoke.ContourArea(c);
                                        d.Angle = deg;
                                        if (d.Shape != "Unknown")
                                        {
                                            dets.Add(d); //add detection to list of detections
                                        }
                                        //dets.Sort((p,q) => (p.X *p.X + p.Y *p.Y).CompareTo(q.X *q.X + q.Y*q.Y));
                                        objectCount++; //increase the count of acceptable objects detected
                                    }
                                }
                            }

                            dets.Sort((p, q) => (p.X * p.X + p.Y * p.Y).CompareTo(q.X * q.X + q.Y * q.Y)); //sort detections left-to-right
                        }
                        Bitmap maskBitmap = mask.ToBitmap();
                        Bitmap paperBitmap = straightened.ToBitmap(); //convert the warped image into a bitmap
                        String updatelabel = $"count: {objectCount}";
                        Invoke(new Action(() => //display the bitmap in the form
                        {
                            //adapted from UR2 CS Lab 0 3 and Lecture 3    
                            Image prevPaper = hTransOutput.Image; //update the paper image
                            hTransOutput.Image = paperBitmap;
                            prevPaper?.Dispose();
                            detectionCountLabel.Text = updatelabel; //update label showing count of objects
                            saturationControlLabel.Text = $"S: {sthresh}"; //update label showing s threshold value
                            _latestDetections = dets;
                            long frameStartedAt = Stopwatch.GetTimestamp();
                            _frameStartedAt = frameStartedAt;
                            _frameId++;
                            

                        }));
                    }
                }
            }
            H?.Dispose();
        }
        
        
        //adapted from UR2 CS Lab 03 and Lecture 3
        static string Classify(VectorOfPoint c) //helper classification function
        {
            double A = CvInvoke.ContourArea(c);
            double P = CvInvoke.ArcLength(c, true);
            double circ = 4 * Math.PI * A / (P * P);
            using (VectorOfPoint ap = new VectorOfPoint())
            {
                CvInvoke.ApproxPolyDP(c, ap, 0.04 * P, true);
                if (circ > 0.85 && ap.Size > 4) return "Circle"; //if more than 4 vertices, return circle
                if (ap.Size == 3) return "Triangle"; //if exactly 3 vertices, return triangle
                if (ap.Size == 4) //if exactly 4 vertices, test square/rectangle
                {
                    RotatedRect r = CvInvoke.MinAreaRect(c);
                    double k = r.Size.Width / r.Size.Height;
                    return (k > 0.9 && k < 1.15) ? "Square" : "Rectangle"; //use the ratio of the sides of a the rectangluar bounding box to determine if the object is a perfect square or a rectangle
                }
            }
            return "Unknown";
        }
        private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            //e.Cancel = true;
            //terminate the image processing thread to avoid orphaned processes
            // Adapted from UR2 CS Lecture 1B and Lab 02
            _running = false;

            // await Task.Run(() => 
            _captureThread?.Join(500);

            _capture?.Dispose();

            System.Environment.Exit(0);
            //Close();
        }
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e) //handle exceptions from serial communication debugging
        {
            try
            {
                string data = _serialPort.ReadExisting();
                Console.WriteLine("MCU: " + data);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Serial read error: " + ex.Message);
            }
        }
        private void webcamInput_Click(object sender, EventArgs e)
        {

        }

        private void hTransOutput_Click(object sender, EventArgs e)
        {

        }



        private void saturationControl_Scroll(object sender, EventArgs e)
        {
            sthresh = saturationControl.Value;
        }

        private void saturationControlLabel_Click(object sender, EventArgs e)
        {

        }

        private void serialCommandsList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comPortSelect_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //adapted from UR2 CS Lab 4
        private void connectDisconnectButton_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button connectButton = (System.Windows.Forms.Button)sender;
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
                _rx.Clear();
                _serialPort = null;
                connectButton.Text = "Connect";
                connectionLabel.Text = "Disconnected";
                return;
            }
            if (comPortSelect.SelectedItem == null)
            {
                connectionLabel.Text = "Select a COM port";
                return;
            }
            string portName = comPortSelect.SelectedItem.ToString();
            try
            {
                _serialPort = new SerialPort(portName, 9600);
                _serialPort.NewLine = "\n";
                _serialPort.DtrEnable = true;
                _serialPort.DataReceived += Port_DataRecieved;
                _serialPort.Open();

                connectButton.Text = "Disconnect";
                connectionLabel.Text = "Connected to " + portName;
            }
            catch (Exception ex)
            {
                _serialPort.Close();
                _rx.Clear();
                _serialPort = null;
                connectionLabel.Text = ex.Message;
            }
        }

        private void connectionLabel_Click(object sender, EventArgs e)
        {

        }

        private void detectionCountLabel_Click(object sender, EventArgs e)
        {

        }

        private void triangleCountLabel_Click(object sender, EventArgs e)
        {

        }

        private void squareCountLabel_Click(object sender, EventArgs e)
        {

        }

        private void startButton_Click(object sender, EventArgs e)
        {
            //adapted from UR2 CS Lab 04
            if (_state != SortState.Idle || _commandPending || _stopReported)
            { return; }
            if (_serialPort == null || !_serialPort.IsOpen || _capture == null || !_capture.IsOpened || _paperToRobot == null || _paperToRobot.Length != 6)
            {
                sortStateLabel.Text = "Connect to MEGA, open the camera, and load calibration";
                return;
            }
            useLiveCapture = true;
            BeginFreshScan(SortState.Scan);
            sortTimer.Start();
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            if (sortTimer.Enabled)
            {
                GoTo(SortState.Error, "STOPPED");
            }    
        }

        private void messageTimer_Tick(object sender, EventArgs e)
        {
            if (!waitingForMessage)
            {
                return;
            }
            serialCommandsList.Items.Add(DateTime.Now.ToString("HH:mm:ss.fff") + " TIMEOUT");
            serialCommandsList.TopIndex = serialCommandsList.Items.Count - 1;
            FinishMotion("TTIMEOUT");
        }

        //adapted from UR2 CS Lab 06 and Lecture 11
        private void sortTimer_Tick(object sender, EventArgs e)
        {
            if (_stopReported)
            {
                GoTo(SortState.Error, "ERR,STOP");
                return;
            }

            switch(_state)
            {
                case SortState.Idle:
                    break;
                case SortState.Scan:
                    if (StableFrameReady() >= 5) _state = SortState.Select;
                    break;
                case SortState.Select:
                    _target = _previousFrame.FirstOrDefault(d => !_skipped.Any(s => SameLocation(d, s)));
                    _attemptRetries = 0;
                    _state = _target == null ? SortState.Finished : SortState.Send;
                    break;
                case SortState.Send:
                    if (_serialPort == null || !_serialPort.IsOpen)
                    {
                        GoTo(SortState.Error, "Serial Disconnected");
                        break;
                    }
                    _sortReply = null;
                    _commandPending = true;
                    try
                    {
                       
                        if (homed == false)
                        {
                            SendLine("h");
                            //GoTo(SortState.Wait);
                            //GoTo(SortState.Error, "Home Arm First");
                        }
                        if (homed == true)
                        {
                            SendLine(BuildMoveCommand(_target));
                            //_replyTimer.Restart();
                            //GoTo(SortState.Wait);
                            homed = false;
                        }
                        _replyTimer.Restart();
                        GoTo(SortState.Wait);
                    }
                    catch (Exception ex)
                    {
                        GoTo(SortState.Error, "Send Failed: " + ex.Message);
                    }
                    break;
                case SortState.Wait:
                    if (_sortReply == "DONE,h")
                    {
                        homed = true;
                        GoTo(SortState.Send);
                    }
                    else if (_sortReply == "DONE")
                        BeginFreshScan(SortState.Verify);
                    else if (_sortReply != null)
                        GoTo(SortState.Error, _sortReply);
                    else if (_replyTimer.ElapsedMilliseconds >= 150000)
                        GoTo(SortState.Error, "Arduino reply timeout");
                    break;
                case SortState.Verify:
                    if (StableFrameReady() == -1)
                        break;
                    Detection remaining = _previousFrame.FirstOrDefault(d => SameLocation(d, _target));
                    if (remaining == null)
                    {
                        _sortedCount++;
                        BeginFreshScan(SortState.Scan);
                    }
                    else if (_attemptRetries < 3)
                    {
                        _attemptRetries++;
                        _retryCount++;
                        _target = remaining;
                        GoTo(SortState.Send, "Retry " + _attemptRetries);
                    }
                    else
                    {
                        _skipped.Add(_target);
                        BeginFreshScan(SortState.Scan);
                    }
                    break;
                case SortState.Finished:
                    break;
            }
        }

        private void BeginFreshScan(SortState next)
        {
            _freshAfter = Stopwatch.GetTimestamp();
            _lastFrameId = _frameId;
            _stableCount = 0;
            _previousFrame = null;
            GoTo(next);
        }

        //adapted from UR2 CS Lab 06
        private int StableFrameReady()
        {
            if (_frameId == _lastFrameId || _frameStartedAt <= _freshAfter)
            {
                return -1;
            }
            _lastFrameId = _frameId;
            List<Detection> current = _latestDetections.Where(d => d.Shape == "Square" || d.Shape == "Triangle").ToList();
            _stableCount = SameFrame(_previousFrame, current) ? _stableCount + 1 : 1;
            _previousFrame = current;
            return _stableCount;
        }

        //adapted from UR2 CS Lab 06
        private static bool SameFrame(List<Detection> previous, List<Detection> current)
        {
            if (previous == null || previous.Count != current.Count)
                return false;
            var unmatched = new List<Detection>(current);
            foreach(Detection old in previous)
            {
                int index = unmatched.FindIndex(d => SameLocation(d, old));
                if (index < 0)
                    return false;
                unmatched.RemoveAt(index);
            }
            return true;
        }

        //adapted from UR2 CS Lab 0
        private static bool SameLocation(Detection a, Detection b)
        {
           float dx = a.Center.X - b.Center.X;
            float dy = a.Center.Y - b.Center.Y;
            return a.Shape == b.Shape &&
                   dx * dx + dy * dy <= MatchPixels * MatchPixels;
        }

        private void hTransOutput_MouseClick(object sender, EventArgs e)
        {

        }

        private void hTransOutput_MouseClick(object sender, MouseEventArgs e)
        {
            //adapted from UR2 CS Lab 06
            Image image = hTransOutput.Image;
            if (e.Button != MouseButtons.Left || image == null)
                return;

            Size box = hTransOutput.ClientSize;

            float scale = Math.Min(
                (float)box.Width / image.Width,
                (float)box.Height / image.Height);

            if (scale <= 0)
                return;

            // Position of the displayed image inside the Zoom PictureBox.
            float left = (box.Width - image.Width * scale) / 2f;
            float top = (box.Height - image.Height * scale) / 2f;

            float u = (e.X - left) / scale;
            float v = (e.Y - top) / scale;

            // Ignore clicks in the blank margins.
            if (u < 0 || u >= image.Width || v < 0 || v >= image.Height)
                return;
            if (_paperToRobot != null)
            {
                var robot = PaperToRobot(new PointF(u, v));
                serialCommandsList.Items.Add(
                    $"Check: u={u:F1}, v={v:F1} px → X={robot.X:F1}, Y={robot.Y:F1} mm");
            }
            else if (_calibrationPixels.Count < 3)
            {
                _calibrationPixels.Add(new PointF(u, v));
                serialCommandsList.Items.Add(
                    $"Point {_calibrationPixels.Count}: u={u:F1}, v={v:F1} px");
            }

            if (serialCommandsList.Items.Count > 0)
            { 
            serialCommandsList.TopIndex = serialCommandsList.Items.Count - 1;
            }
        
    }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        //adapted from UR2 CS Lab 06
        private void calibrate_Click(object sender, EventArgs e)
        {
            //adapted from UR2 CS Lab 06 and Lecture 3
            if (_calibrationPixels.Count != 3)
            {
                connectionLabel.Text = "Click the three calibration crosses first.";
                return;
            }

            PointF[] robotPoints =
            {
                new PointF((float)x1.Value, (float)y1.Value),
                new PointF((float)x2.Value, (float)y2.Value),
                new PointF((float)x3.Value, (float)y3.Value)
            };

            PointF[] pixelPts = _calibrationPixels.ToArray();
            double[] a = new double[6];

            using (Mat A = CvInvoke.GetAffineTransform(pixelPts, robotPoints))
            {
                A.CopyTo(a);
            }

            _paperToRobot = a;

            double mmPerPixel = Math.Sqrt(a[0] * a[0] + a[3] * a[3]);
            connectionLabel.Text = $"Calibrated: {mmPerPixel:F3} mm/px";

            try
            {
                SaveCalibration(a);
                connectionLabel.Text = $"Calibration saved: {mmPerPixel:F3} mm/px";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                connectionLabel.Text =
                    "Calibration works for this session. Save failed: " + ex.Message;
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown5_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown6_ValueChanged(object sender, EventArgs e)
        {

        }

        //adapted from UR2 CS Lab 06 and Lecture 3
        private (double X, double Y) PaperToRobot(PointF pixel)
        {
            double[] a = _paperToRobot;
            double u = pixel.X;
            double v = pixel.Y;

            return (a[0] * u + a[1] * v + a[2],
                    a[3] * u + a[4] * v + a[5]);
        }

        private string BuildMoveCommand(Detection target)
        {
            double u = target.Center.X;
            double v = target.Center.Y;
            double[] a = _paperToRobot;

            var robot = PaperToRobot(target.Center); 
            int x = (int)Math.Round(robot.X);
            int y = (int)Math.Round(robot.Y);
            char itemType = target.Shape == "Square" ? 's' : 't';

            return FormattableString.Invariant($"M,{x},{y},{itemType}");
        }

        private void GoTo(SortState next, string reason = null)
        {
            string detail = reason == null ? "" : " (" + reason + ")";
            string transition = $"{DateTime.Now:HH:mm:ss} {_state} → {next}{detail}";
            _state = next;

            sortStateLabel.Text = next + detail;
            sortCountsLabel.Text =
                $"Sorted: {_sortedCount}  Skipped: {_skipped.Count}  Retries: {_retryCount}";

            serialCommandsList.Items.Add(transition);
            serialCommandsList.TopIndex = serialCommandsList.Items.Count - 1;

            if (next == SortState.Idle || next == SortState.Finished || next == SortState.Error)
                sortTimer.Stop();
        }
        private void sortCountsLabel_Click(object sender, EventArgs e)
        {

        }

        private void sortStateLabel_Click(object sender, EventArgs e)
        {

        }

        //adapted from UR2 CS Lab 06 
        private void resetButton_Click(object sender, EventArgs e)
        {
            if (_commandPending || _stopReported)
            {
                sortStateLabel.Text = "Confirm Arduino has stopped and recover it first";
                return;
            }
            _target = null;
            _sortReply = null;
            _skipped.Clear();
            _sortedCount = _retryCount = _attemptRetries = 0;
            GoTo(SortState.Idle);
        }
    }

    //adapted from UR2 Lab 03
    class Detection //detection class to save objects detected with relevant info
    {
        public string Shape, Color;
        public PointF Center;
        public double Angle, Area;
        public double X, Y;
        public string bin;
    }
}
