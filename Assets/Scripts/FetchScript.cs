using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using OpenCvSharp;
using OpenCvSharp.Demo;
using System;



public class FetchScript : MonoBehaviour
{
    //Hämtar korten från reader.cs
    public reader cardFetcher;

    //HÄmtar kameran och dess funtioner blir tillgängliga från ArUcoreder.cs
    private CameraFeed cameraFeed;
    void Start()
    {
        //cardFetcher och cameraFeed blir tillgängliga
        cardFetcher = FindObjectOfType<reader>();
        Debug.Log(cardFetcher.newCardList.Card[0].name);  
        cameraFeed = FindObjectOfType<CameraFeed>();
    }

    // Update is called once per frame
    void Update(){
        
        //Updaterar IDN Hörn för koder och positioner för korten i realtid
        int[] idsBlue = cameraFeed.GetIdsBlue();
        int[] idsRed = cameraFeed.GetIdsRed();
        Point2f[][] corners = cameraFeed.GetCorners();
        var (positionBlue, positionRed) = calculatePosition(corners, idsBlue, idsRed);

        Debug.Log("Update called. idsBlue: " + string.Join(", ", idsBlue));
        Debug.Log("Update called. idsRed: " + string.Join(", ", idsRed));
    }

    //Kalkylerar positionen för korten
    (Point2f, Point2f) calculatePosition(Point2f[][] corners, int[] idsBlue, int[] idsRed){
        Point2f positionBlue = new Point2f();
        Point2f positionRed = new Point2f();

        // Calculate the position of the blue marker as the average of the corner coordinates
        for (int i = 0; i < idsBlue.Length; i++) {
            positionBlue = new Point2f(
                (corners[i][0].X + corners[i][1].X + corners[i][2].X + corners[i][3].X) / 4,
                (corners[i][0].Y + corners[i][1].Y + corners[i][2].Y + corners[i][3].Y) / 4
            );
        }

        // Calculate the position of the red marker as the average of the corner coordinates
        for (int i = 0; i < idsRed.Length; i++) {
            positionRed = new Point2f(
                (corners[i][0].X + corners[i][1].X + corners[i][2].X + corners[i][3].X) / 4,
                (corners[i][0].Y + corners[i][1].Y + corners[i][2].Y + corners[i][3].Y) / 4
            );
        }

        Debug.Log("PositionBlue: " + positionBlue.X + ", " + positionBlue.Y);
        Debug.Log("PositionRed: " + positionRed.X + ", " + positionRed.Y);

        return (positionBlue, positionRed);
    }
}






