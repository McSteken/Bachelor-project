using OpenCvSharp;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalibrationSquare : MonoBehaviour
{
    public Dictionary<int, Point2f> savedMarkerPositions = new Dictionary<int, Point2f>();

    
    void Awake()
    {
        DontDestroyOnLoad(this);
    }
}
