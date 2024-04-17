namespace OpenCvSharp.Demo
{


    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;
    using OpenCvSharp;
    using Aruco;
    using TMPro;

    public class CameraFeed : WebCamera
    {
        public Mat image;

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

        public int[] idsBlue;
        public int[] idsRed;
        Point2f[][] rejectedImgPoints;

        public int[] getIdsBlue()
        {
            return idsBlue;
        }

        public int[] getIdsRed()
        {
            return idsRed;
        }

        public int[] getIds()
        {
            return ids;
        }

        public Point2f[][] getCorners()
        {
            return corners;
        }
       

        protected override bool ProcessTexture(WebCamTexture input, ref Texture2D output)
        {

            image = OpenCvSharp.Unity.TextureToMat(input);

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

                // Decide which parent to use
                Transform parent = position.X < image.Width / 2 ? positionTextParentBlue : positionTextParentRed;


                // Instantiate a TextMeshPro object for this ID if it doesn't exist
                if (i >= positionTexts.Count)
                {
                    TextMeshProUGUI positionText = Instantiate(positionTextPrefab, parent);
                    
                    // Set the text to the ID and position of the marker
                    positionText.text = $"ID: {ids[i]} Position: {position}";

                    positionTexts.Add(positionText);
                }
                else{
                    // If the TextMeshPro object already exists, change its parent if necessary
                    if (positionTexts[i].transform.parent != parent)
                    {
                        positionTexts[i].transform.SetParent(parent, false);
                    }
                }

                // Check if the position is on the left or right side of the image
                if (position.X < image.Width / 2)
                {
                    // If the position is on the left side, set the text color to blue
                    positionTexts[i].color = Color.blue;
                    CvAruco.DetectMarkers(image, dictionary, out corners, out idsBlue, detectorParameters, out rejectedImgPoints);
                    Debug.Log("IDBlue: " + idsBlue[i] + ", Position: " + position);

                }
                else
                {
                    // If the position is on the right side, set the text color to red
                    positionTexts[i].color = Color.red;
                    CvAruco.DetectMarkers(image, dictionary, out corners, out idsRed, detectorParameters, out rejectedImgPoints);
                    Debug.Log("IDRed: " + idsRed[i] + ", Position: " + position);
                }

                // Display the position
                positionTexts[i].text = "ID: " + ids[i];

                // Display the position
                

            }


            // Destroy excess TextMeshPro objects if there are more objects than markers
            if (positionTexts.Count > ids.Length)
            {
                for (int i = ids.Length; i < positionTexts.Count; i++)
                {
                    Destroy(positionTexts[i].gameObject);
                }
                positionTexts.RemoveRange(ids.Length, positionTexts.Count - ids.Length);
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
        
       

    }
}

