using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using UnityEngine.EventSystems;

public class DeckFieldPointer : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Transform targetTransform;
    [SerializeField] private RectTransform frameRectTransform;

    private Vector3 beforePosition;
    private bool isPointerDown = false;
    private Vector3 distanceFromTarget;

    public static Vector3 DOWN_DISTANCE = new Vector3(0, 0, 0);
    public static Vector3 UP_DISTANCE = new Vector3(0, 0, 0);

    private int targetNemoId;
    public int TargetNemoId
    {
        get{ return targetNemoId; }
    }
    
    private float yMin = -100;
    private float yMax = 100;
    private float xMin = -100;
    private float xMax = 100;

    public void Awake()
    {
        distanceFromTarget = DOWN_DISTANCE;
        yMin = -frameRectTransform.rect.height / 2 + frameRectTransform.transform.position.y;
        yMax = frameRectTransform.rect.height / 2 + frameRectTransform.transform.position.y;
        xMin = -frameRectTransform.rect.width / 2 + frameRectTransform.transform.position.x;
        xMax = frameRectTransform.rect.width / 2 + frameRectTransform.transform.position.x;
    }

    public void OnEnable()
    {
        beforePosition = Input.mousePosition;
    }

    public void SetTargetTransform(Transform targetTransform)
    {
        this.targetTransform = targetTransform;
    }

    public void SetTargetNemo(int nemoId)
    {
        targetNemoId = nemoId;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        beforePosition = Input.mousePosition;
        isPointerDown = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPointerDown = false;
    }

    public bool IsInFrame(Vector3 position)
    {
        if(position.y < yMin || position.y > yMax)
        {
            return false;
        }
        else if(position.x < xMin || position.x > xMax)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    private void RestorePointerPadding()
    {
        if((targetTransform.transform.position + distanceFromTarget).y < yMin)
        {
            distanceFromTarget = UP_DISTANCE;
        }
        else if((targetTransform.transform.position + distanceFromTarget).y > yMax)
        {
            distanceFromTarget = DOWN_DISTANCE;
        }
    }

    public void Update()
    {
        if(targetTransform != null)
        {
            Vector3 afterPosition = Input.mousePosition;
            Vector3 delta = afterPosition - beforePosition;

            if(IsInFrame(targetTransform.position + delta) == false)
            {
                delta = Vector3.zero;
            }
            
            targetTransform.position += delta;
            beforePosition = afterPosition;

            RestorePointerPadding();
        }
        if(targetTransform != null)
        {
            transform.position = targetTransform.position + distanceFromTarget;
        }
    }
}
