using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Coffee.UIExtensions;
using DG.Tweening;
using UniRx;

public class TutorialUnmask : MonoBehaviour
{
    [SerializeField] private Unmask unmask;
    public Unmask Unmask { get => unmask; }
    [SerializeField] private Canvas canvas;
    [SerializeField] private Sprite squareSprite;
    [SerializeField] private Sprite circleSprite;

    public Subject<Unit> onChangeUnmaskTransformSubject = new Subject<Unit>();

    public void FitToTargetUI_Rect(GameObject targetObject, float spaceRatio = 1f, float pivotX = 0.5f, float pivotY = 0.5f)
    {
        SetUnmaskFitTargetUI(targetObject.GetComponent<RectTransform>(), spaceRatio, pivotX, pivotY);
        UnmaskSetActive(true);
    }

    public void FitToTargetWorldUI_transform(GameObject targetObject, float spaceRatio = 1f)
    {
        SetUnmaskTargetWorldUI(targetObject.transform, spaceRatio);
    }

    public void FitToTargetWorldObject_transform(GameObject targetObject, float spaceRatio = 1f, bool isCircle = false)
    {
        SetUnmaskTargetWorldObject(targetObject.transform, spaceRatio, isCircle);
    }

    public void FitToTargetWorldObject_transform(GameObject targetObject, float spaceRatioX = 1f, float spaceRatioY = 1f, float offsetY = 0f)
    {
        SetUnmaskTargetWorldObject(targetObject.transform, spaceRatioX, spaceRatioY, offsetY);
    }

    public void UnmaskSetActive(bool isActive)
    {
        this.gameObject.SetActive(isActive);
    }

    private void SetUnmaskFitTargetUI(RectTransform rect, float spaceRatio, float pivotX, float pivotY)
    {
        //canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        unmask.FitTo(rect);
        unmask.GetComponent<Image>().sprite = rect.GetComponentInChildren<Image>().sprite;
        unmask.GetComponent<Image>().type = rect.GetComponentInChildren<Image>().type;

        var targetScale = unmask.transform.lossyScale * spaceRatio;
        unmask.transform.localScale *= 5f;
        unmask.GetComponent<RectTransform>().pivot = new Vector2(pivotX, pivotY);
        unmask.transform.DOScale(targetScale, 0.75f);
    }

    public void SetUnmaskTargetWorldUI(Transform tr, float spaceRatio)
    {
        // SetCanvasRenderMode();

        Vector3 tp = new Vector3(0, tr.position.y, 0);

        // Camera.main.GetComponent<CameraController>().dragRangeObject.TargetTransform.DOMove(tp, 0.25f).OnComplete(() => {
        //     var viewportPoint = Camera.main.WorldToViewportPoint(tr.position);

        //     var canvasRect = canvas.GetComponent<RectTransform>();
        //     FitToWorldUI(tr.GetComponent<RectTransform>());
        //     unmask.GetComponent<Image>().sprite = tr.GetComponentInChildren<Image>().sprite;

        //     var result = new Vector2(((viewportPoint.x * canvasRect.sizeDelta.x) - (canvasRect.sizeDelta.x * 0.5f)), ((viewportPoint.y * canvasRect.sizeDelta.y) - (canvasRect.sizeDelta.y * 0.5f)));
        //     unmask.GetComponent<RectTransform>().anchoredPosition = result;
        //     unmask.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);

        //     var targetScale = unmask.transform.lossyScale * spaceRatio;
        //     unmask.transform.localScale *= 5f;
        //     unmask.transform.DOScale(targetScale, 0.75f);

        //     UnmaskSetActive(true);
        // });
        
        // Camera.main.GetComponent<CameraController>().dragRangeObject.SetTargetTransform(Vector3.zero);

        // yield return new WaitForEndOfFrame();

        // var viewportPoint = Camera.main.WorldToViewportPoint(tr.position);

        // var canvasRect = canvas.GetComponent<RectTransform>();
        // FitToWorldUI(tr.GetComponent<RectTransform>());
        // unmask.GetComponent<Image>().sprite = tr.GetComponentInChildren<Image>().sprite;

        // var result = new Vector2(((viewportPoint.x * canvasRect.sizeDelta.x) - (canvasRect.sizeDelta.x * 0.5f)), ((viewportPoint.y * canvasRect.sizeDelta.y) - (canvasRect.sizeDelta.y * 0.5f)));
        // unmask.GetComponent<RectTransform>().anchoredPosition = result;
        // unmask.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);

        // var targetScale = unmask.transform.lossyScale * spaceRatio;
        // unmask.transform.localScale *= 5f;
        // unmask.transform.DOScale(targetScale, 0.75f);
    }

    public void SetUnmaskTargetWorldObject(Transform tr, float spaceRatio, bool isCircle = false)
    {
        //SetCanvasRenderMode();

        // Camera.main.GetComponent<CameraController>().dragRangeObject.TargetTransform.DOMove(new Vector3(0, 0, tr.position.z), 0.25f).OnComplete(() => {
        //     var viewportPoint = Camera.main.WorldToViewportPoint(tr.position);
        //     var canvasRect = canvas.GetComponent<RectTransform>();

        //     if (isCircle)
        //     {
        //         unmask.GetComponent<Image>().sprite = circleSprite;
        //     }
        //     else
        //     {
        //         unmask.GetComponent<Image>().sprite = squareSprite;
        //     }
        //     unmask.GetComponent<Image>().SetNativeSize();

        //     var result = new Vector2(((viewportPoint.x * canvasRect.sizeDelta.x) - (canvasRect.sizeDelta.x * 0.5f)), ((viewportPoint.y * canvasRect.sizeDelta.y) - (canvasRect.sizeDelta.y * 0.5f)));
        //     unmask.GetComponent<RectTransform>().anchoredPosition = result;
        //     unmask.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);
        //     unmask.transform.localScale = Vector3.one;

        //     var targetScale = unmask.transform.lossyScale * spaceRatio;
        //     unmask.transform.localScale *= 5f;
        //     unmask.transform.DOScale(targetScale, 0.75f);

        //     UnmaskSetActive(true);

        //     onChangeUnmaskTransformSubject.OnNext(Unit.Default);
        // });

        // Camera.main.GetComponent<CameraController>().dragRangeObject.SetTargetTransform(new Vector3(0, 0, tr.position.z));

        // yield return new WaitForEndOfFrame();

        // var viewportPoint = Camera.main.WorldToViewportPoint(tr.position);
        // var canvasRect = canvas.GetComponent<RectTransform>();

        // if (isCircle)
        // {
        //     unmask.GetComponent<Image>().sprite = circleSprite;
        // }
        // else
        // {
        //     unmask.GetComponent<Image>().sprite = squareSprite;
        // }
        // unmask.GetComponent<Image>().SetNativeSize();

        // var result = new Vector2(((viewportPoint.x * canvasRect.sizeDelta.x) - (canvasRect.sizeDelta.x * 0.5f)), ((viewportPoint.y * canvasRect.sizeDelta.y) - (canvasRect.sizeDelta.y * 0.5f)));
        // unmask.GetComponent<RectTransform>().anchoredPosition = result;
        // unmask.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);
        // unmask.transform.localScale = Vector3.one;

        // var targetScale = unmask.transform.lossyScale * spaceRatio;
        // unmask.transform.localScale *= 5f;
        // unmask.transform.DOScale(targetScale, 0.75f);
    }

    public void SetUnmaskTargetWorldObject(Transform tr, float spaceRatioX, float spaceRatioY, float offsetY)
    {
        //SetCanvasRenderMode();

        // Camera.main.GetComponent<CameraController>().dragRangeObject.TargetTransform.DOMove(new Vector3(0, 0, tr.position.z), 0.25f).OnComplete(() => {
        //     var viewportPoint = Camera.main.WorldToViewportPoint(tr.position);
        //     var canvasRect = canvas.GetComponent<RectTransform>();

        //     unmask.GetComponent<Image>().sprite = squareSprite;
        //     unmask.GetComponent<Image>().SetNativeSize();

        //     var result = new Vector2(((viewportPoint.x * canvasRect.sizeDelta.x) - (canvasRect.sizeDelta.x * 0.5f)), ((viewportPoint.y * canvasRect.sizeDelta.y) - (canvasRect.sizeDelta.y * 0.5f)) + offsetY);
        //     unmask.GetComponent<RectTransform>().anchoredPosition = result;
        //     unmask.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);
        //     unmask.transform.localScale = Vector3.one;

        //     var targetScale = new Vector3(unmask.transform.lossyScale.x * spaceRatioX, unmask.transform.lossyScale.y * spaceRatioY, unmask.transform.lossyScale.z);
        //     unmask.transform.localScale *= 5f;
        //     unmask.transform.DOScale(targetScale, 0.75f);

        //     UnmaskSetActive(true);
        // });

        // Camera.main.GetComponent<CameraController>().dragRangeObject.SetTargetTransform(new Vector3(0, 0, tr.position.z));

        // yield return new WaitForEndOfFrame();

        // var viewportPoint = Camera.main.WorldToViewportPoint(tr.position);
        // var canvasRect = canvas.GetComponent<RectTransform>();

        // unmask.GetComponent<Image>().sprite = squareSprite;
        // unmask.GetComponent<Image>().SetNativeSize();

        // var result = new Vector2(((viewportPoint.x * canvasRect.sizeDelta.x) - (canvasRect.sizeDelta.x * 0.5f)), ((viewportPoint.y * canvasRect.sizeDelta.y) - (canvasRect.sizeDelta.y * 0.5f)) + offsetY);
        // unmask.GetComponent<RectTransform>().anchoredPosition = result;
        // unmask.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);
        // unmask.transform.localScale = Vector3.one;

        // var targetScale = new Vector3(unmask.transform.lossyScale.x * spaceRatioX, unmask.transform.lossyScale.y * spaceRatioY, unmask.transform.lossyScale.z);
        // unmask.transform.localScale *= 5f;
        // unmask.transform.DOScale(targetScale, 0.75f);
    }

    private void SetCanvasRenderMode()
    {
        if (canvas.renderMode != RenderMode.ScreenSpaceCamera)
        {
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = GameObject.Find("TutorialCamera").GetComponent<Camera>();
        }
    }

    private void FitToWorldUI(RectTransform targetRect)
    {
        var rt = unmask.transform as RectTransform;

        rt.pivot = targetRect.pivot;
        rt.position = targetRect.position;

        var s1 = targetRect.lossyScale;
        var s2 = rt.parent.lossyScale;

        rt.localScale = new Vector3(s1.x * s2.x * 100, s1.y * s2.y * 100, s1.z / s2.z);
        rt.sizeDelta = targetRect.rect.size;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchorMax = rt.anchorMin = new Vector2(0.5f, 0.5f);
    }

    IEnumerator CameraMoveCoroutine()
    {
        yield return new WaitForSeconds(0.1f);
    }
}
