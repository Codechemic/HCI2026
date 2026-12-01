using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class DrawLines : MonoBehaviour
{
    public LineSettings lineSetting;
    public Camera arCam;

    Dictionary<int, ARLine> lines = new Dictionary<int, ARLine>();

    ARPlaneManager arPlaneManager;
    bool initialized = false;
    bool canDraw = false;
    bool isStarting = false;
    int lineCount = -1;

    void Awake()
    {
        arPlaneManager = GetComponent<ARPlaneManager>();
        arPlaneManager.trackablesChanged.AddListener(PlaneChanged);
    }

    void PlaneChanged(ARTrackablesChangedEventArgs<ARPlane> args)
    {
        if (!initialized)
        {
            initialized = true;
        }
    }

    void OnDestroy()
    {
        if (arPlaneManager != null)
        {
            arPlaneManager.trackablesChanged.RemoveListener(PlaneChanged);
        }
    }

    public void AllowDraw(bool isAllow)
    {
        if (!initialized) return;

        canDraw = isAllow;
        if (canDraw) isStarting = true;
    }

    void Update()
    {
        DrawLine();
    }

    void DrawLine()
    {
        if (!canDraw) return;

        Vector3 drawPosition = arCam.ScreenToWorldPoint(
            new Vector3(Screen.width / 2, Screen.height / 2, 0.2f));

        if (isStarting)
        {
            isStarting = false;
            ARLine line = new ARLine(lineSetting);
            lineCount++;
            lines.Add(lineCount, line);
            line.AddNewLineRenderer(transform, drawPosition);
        }
        else
        {
            lines[lineCount].AddPoint(drawPosition);
        }
    }
}