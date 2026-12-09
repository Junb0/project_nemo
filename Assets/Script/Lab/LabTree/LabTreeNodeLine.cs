using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using UnityEngine.UI.Extensions;

public class LabTreeNodeLine : MonoBehaviour
{
    [SerializeField] private LabTreeNode startNode;
    [SerializeField] private LabTreeNode endNode;
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private UILineRenderer lineRenderer;
    [SerializeField] private int lineSamples;

    private Vector3 Bezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        Vector3 p4 = Vector3.Lerp(p0, p1, t);
        Vector3 p5 = Vector3.Lerp(p1, p2, t);
        Vector3 p6 = Vector3.Lerp(p2, p3, t);
        Vector3 p7 = Vector3.Lerp(p4, p5, t);
        Vector3 p8 = Vector3.Lerp(p5, p6, t);
        Vector3 p9 = Vector3.Lerp(p7, p8, t);
        return p9;
    }

    public void SetLine(LabTreeNode startNode, LabTreeNode endNode)
    {
        startNode.isCanReach.Subscribe((value) =>
        {
            SetActiveLine(value);
        }).AddTo(this.gameObject);

        SetActiveLine(startNode.isCanReach.Value);

        Vector3 startPos = startNode.GetComponent<RectTransform>().anchoredPosition;
        Vector3 endPos = endNode.GetComponent<RectTransform>().anchoredPosition;

        Vector3 dir = (endPos - startPos).normalized;
        float distance = Vector3.Distance(startPos, endPos);

        lineRenderer.Points = new Vector2[lineSamples];
        for (int index = 0; index < lineSamples; ++index)
            lineRenderer.Points[index] = Bezier(startPos, startPos + Vector3.down * 480f, endPos + Vector3.up * 480f, endPos, (float)index / (lineSamples - 1));
    }

    public void SetActiveLine(bool isActiveLine)
    {
        lineRenderer.color = isActiveLine ? Color.white : new Color32(0x8A, 0x76, 0x6C, 0xFF);
    }
}
