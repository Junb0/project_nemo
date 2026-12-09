using System.Collections;
using System.Collections.Generic;
using Coffee.UIExtensions;
using UnityEngine;

public class TouchFX : MonoBehaviour
{
    [SerializeField] private UIParticle uiParticle;

    public void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            uiParticle.transform.position = Input.mousePosition;
            uiParticle.Play();
        }
    }
}
