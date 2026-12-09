using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoOutLine : MonoBehaviour
{
    public enum dir
    {
        LEFT,
        RIGHT,
        TOP,
        BOTTOM
    }
    static public float outLeft = 0.1f;
    static public float outRight = 0.9f;
    static public float outTop = 0.89f;
    static public float outBottom = 0.24f;

    public dir dirType;
    void Awake()
    {
        Vector3 pos = transform.position;
        if (dirType == dir.LEFT)
        {
            outLeft = pos.x;
        }
        else if (dirType == dir.RIGHT)
        {
            outRight = pos.x;
        }
        else if (dirType == dir.TOP)
        {
            outTop = pos.y;
        }
        else if (dirType == dir.BOTTOM)
        {
            outBottom = pos.y;
        }
    }
}
