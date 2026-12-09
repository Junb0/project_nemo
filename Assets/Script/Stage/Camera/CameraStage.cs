using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraStage : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Camera camera = GetComponent<Camera>();
        float defaultAspect = 1080 / 1920f;
        float currentAspect = (float)Screen.width / (float)Screen.height;
        camera.orthographicSize = camera.orthographicSize * (defaultAspect / currentAspect);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
