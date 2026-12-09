using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IOSActiveObject : MonoBehaviour
{
    public void OnEnable()
    {
#if UNITY_IOS
        gameObject.SetActive(true);
#else
        gameObject.SetActive(false);
#endif
    }
}
