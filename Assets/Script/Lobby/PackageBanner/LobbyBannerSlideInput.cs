using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UniRx;

public class LobbyBannerSlideInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Subject<Vector2> OnDragEnd = new Subject<Vector2>();
    private Vector2 startPosition;

    public void OnPointerDown(PointerEventData eventData)
    {
        startPosition = eventData.position;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Vector2 endPosition = eventData.position;
        Vector2 dragDelta = endPosition - startPosition;

        // Check if the drag is significant enough to be considered a slide
        if (dragDelta.magnitude > 50f) // Adjust the threshold as needed
        {
            OnDragEnd.OnNext(dragDelta);
        }
        else
        {
            Debug.Log("Drag was too short to be considered a slide.");
        }
    }
}
