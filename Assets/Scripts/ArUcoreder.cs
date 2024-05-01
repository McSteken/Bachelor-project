namespace OpenCvSharp.Demo
{


    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;
    using OpenCvSharp;
    using Aruco;
    using TMPro;
    using System;


    public class CameraFeed : WebCamera
    {
        public Mat image;
        public CalibrationSquare CalibrationStorer;

        public TextMeshProUGUI positionTextPrefab;
        public Transform positionTextParentBlue; // Parent object for the TextMeshPro objects
        public Transform positionTextParentRed; // Parent object for the TextMeshPro objects
        private List<TextMeshProUGUI> positionTexts = new List<TextMeshProUGUI>();
        private List<TextMeshProUGUI> positionTextsBlue = new List<TextMeshProUGUI>();
        private List<TextMeshProUGUI> positionTextsRed = new List<TextMeshProUGUI>();

        // Create default parameres for detection
        DetectorParameters detectorParameters = DetectorParameters.Create();

        // Dictionary holds set of all available markers
        Dictionary dictionary = CvAruco.GetPredefinedDictionary(PredefinedDictionaryName.Dict4X4_250);


        // Variables to hold results
        Point2f[][] corners;
        public int[] ids;
        Point2f[][] rejectedImgPoints;
        Point2f[] relativePosition;

        private List<(Point2f, int)> arucoMarkers = new List<(Point2f, int)>();

        int[] rectangleMarkerIds = { 200, 201, 202 };

        // Define a dictionary to store the positions of the rectangle markers
        Dictionary<int, Point2f> rectangleMarkerPositions = new Dictionary<int, Point2f>();

        // Define a variable to store the position of the rectangle
        Point2f rectanglePosition = new Point2f();
        // Add this field to your class

        public bool shouldUseSavedPositions = false;

        public void SaveMarkerPositions()
        {
            CalibrationStorer.savedMarkerPositions = new Dictionary<int, Point2f>(rectangleMarkerPositions);
            shouldUseSavedPositions = true; // Set the flag when the button is clicked
            Debug.Log("Saved marker positions");

        }

        public void resetSavedMarkerPositions()
        {
            CalibrationStorer.savedMarkerPositions = new Dictionary<int, Point2f>();
            shouldUseSavedPositions = false; // Set the flag when the button is clicked
            Debug.Log("Reset marker positions");

        }

        public List<(Point2f, int)> getArucoMarkers()
        {
            return arucoMarkers;
        }

        protected override bool ProcessTexture(WebCamTexture input, ref Texture2D output)
        {
            
        if (Input.GetKeyDown("p"))
        {
                Debug.Log("pressed");
            SaveMarkerPositions();
        }
        if (Input.GetKeyDown("o"))
        {
            resetSavedMarkerPositions();
        }

            image = OpenCvSharp.Unity.TextureToMat(input);

            OpenCvSharp.Rect rectangle = new OpenCvSharp.Rect();

             // Detect and draw markers
            CvAruco.DetectMarkers(image, dictionary, out corners, out ids, detectorParameters, out rejectedImgPoints);
            CvAruco.DrawDetectedMarkers(image, corners, ids);

            // Calculate and display the position of each marker
            for (int i = 0; i < ids.Length; i++)
            {
                // Calculate the position of the marker as the average of the corner coordinates
                Point2f position = new Point2f(
                    (corners[i][0].X + corners[i][1].X + corners[i][2].X + corners[i][3].X) / 4,
                    (corners[i][0].Y + corners[i][1].Y + corners[i][2].Y + corners[i][3].Y) / 4
                );

                if (rectangleMarkerIds.Contains(ids[i]) && !shouldUseSavedPositions)
                {
                        rectangleMarkerPositions[ids[i]] = position;
                        Debug.Log("Found rectangle marker " + ids[i] + " at position " + position);
                }

            }

            // Draw the rectangle marker positions
            // If all three rectangle markers have been found
            if (rectangleMarkerPositions.ContainsKey(200) && rectangleMarkerPositions.ContainsKey(201) && rectangleMarkerPositions.ContainsKey(202))
            {
                
                    // Define the rectangle using the positions of the rectangle markers
                    rectangle = new OpenCvSharp.Rect(
                        Convert.ToInt32(Math.Round(rectangleMarkerPositions[202].X)), // left
                        Convert.ToInt32(Math.Round(rectangleMarkerPositions[200].Y)), // top
                        Convert.ToInt32(Math.Round(rectangleMarkerPositions[201].X - rectangleMarkerPositions[200].X)), // width
                        Convert.ToInt32(Math.Round(rectangleMarkerPositions[202].Y - rectangleMarkerPositions[200].Y))  // height
                    );

                // Draw the rectangle
                Cv2.Rectangle(image, rectangle, Scalar.Red, 2);
            }
            else if (shouldUseSavedPositions && CalibrationStorer.savedMarkerPositions.Count == 3) // Added the second condition to make sure that rectangle is not drawn when not 3 points are saved
            {
                // Use the saved marker positions to define the rectangle
                rectangle = new OpenCvSharp.Rect(
                    Convert.ToInt32(Math.Round(CalibrationStorer.savedMarkerPositions[202].X)), // left
                    Convert.ToInt32(Math.Round(CalibrationStorer.savedMarkerPositions[200].Y)), // top
                    Convert.ToInt32(Math.Round(CalibrationStorer.savedMarkerPositions[201].X - CalibrationStorer.savedMarkerPositions[200].X)), // width
                    Convert.ToInt32(Math.Round(CalibrationStorer.savedMarkerPositions[202].Y - CalibrationStorer.savedMarkerPositions[200].Y))  // height
                );

                // Draw the rectangle
                Cv2.Rectangle(image, rectangle, Scalar.Red, 2);

                arucoMarkers.Clear();
                // Define the coordinate system within the rectangle
                for (int i = 0; i < ids.Length; i++)
                {
                    // Calculate the position of the marker as the average of the corner coordinates
                    Point2f position = new Point2f(
                        (corners[i][0].X + corners[i][1].X + corners[i][2].X + corners[i][3].X) / 4,
                        (corners[i][0].Y + corners[i][1].Y + corners[i][2].Y + corners[i][3].Y) / 4
                    );

                    // Calculate the relative position of the marker to the rectangle
                    /*relativePosition[i] = new Point2f(
                        (position.X - rectangle.X) / rectangle.Width,
                        (position.Y - rectangle.Y) / rectangle.Height
                    );*/
                    arucoMarkers.Add((new Point2f(
                        (position.X - rectangle.X) / rectangle.Width,
                        (position.Y - rectangle.Y) / rectangle.Height
                    ), ids[i]));

                    // Display the position of the marker
                    Cv2.PutText(
                        image,
                        $"Marker {ids[i]}: ({arucoMarkers[i].Item1.X}, {arucoMarkers[i].Item1.Y})",
                        position,
                        HersheyFonts.HersheySimplex,
                        1,
                        Scalar.White,
                        2
                    );
                }
            }

            if (output == null)
            {
                output = OpenCvSharp.Unity.MatToTexture(image);
            }
            else
            {
                OpenCvSharp.Unity.MatToTexture(image, output);
            } 

            //Debug.Log("ids: " + ids.Length);
            //Debug.Log("index: " + cameraIndex);

            return true;
        }

        private void Start()
        {
            CalibrationStorer = FindObjectOfType<CalibrationSquare>();
        }

    }
}

