using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonBase : MonoBehaviour, IPointerDownHandler, IPointerClickHandler
{
    [SerializeField]
    private AudioClip audioButtonDown;
    [SerializeField]
    private AudioClip audioButtonUp;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponentInParent<AudioSource>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // if(audioSource != null)
        //     audioSource.PlayOneShot(audioButtonDown);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // if(audioSource != null)
        //    audioSource.PlayOneShot(audioButtonUp);
    }
}
