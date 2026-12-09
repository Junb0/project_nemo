using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IOSDisableObject : MonoBehaviour
{
    public void OnEnable()
    {
#if UNITY_IOS
        gameObject.SetActive(false);
#else
        gameObject.SetActive(true);
#endif
    }
}
