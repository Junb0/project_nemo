using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldMove : MonoBehaviour
{

    int pos_x = 0;
    [SerializeField]
    private Transform content;
    public void ChangeWorld(int i)
    {
        i-=1;
        pos_x = i*1280;
    }

    public void Update()
    {
        content.localPosition = Vector2.Lerp(content.localPosition, new Vector2(-pos_x-640, 0), Time.deltaTime * 5);
    }
}
