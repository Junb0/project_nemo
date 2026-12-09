using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StageResultStatistics : MonoBehaviour
{
    [SerializeField]
    private GameObject[] sectionUnits;

    [SerializeField]
    private Gradient gradientColor;

    private Coroutine coroutineSequence = null;

    private StageResultPanel.ResultFormat resultFormat;

    private RectTransform[] sectionTransformCache;
    private TextMeshProUGUI[] sectionTextCache;
    private Image[] sectionImageCache;

    private void OnEnable()
    {
        PlaySequence();
    }

    public void SetResultFormat(StageResultPanel.ResultFormat resultFormat)
    {
        this.resultFormat = resultFormat;

        sectionTransformCache = new RectTransform[sectionUnits.Length];
        sectionTextCache = new TextMeshProUGUI[sectionUnits.Length];
        sectionImageCache = new Image[sectionUnits.Length];

        for (int i = 0; i < sectionUnits.Length; i++)
        {
            if(i >= resultFormat.unitFormats.Length)
            {
                sectionUnits[i].SetActive(false);
                continue;
            }
            sectionUnits[i].GetComponentInChildren<DisplayUnitElement>().SetId(resultFormat.unitFormats[i].unitID);
            sectionTransformCache[i] = sectionUnits[i].GetComponentsInChildren<RectTransform>()[1];
            sectionTextCache[i] = sectionUnits[i].GetComponentInChildren<TextMeshProUGUI>();
            sectionImageCache[i] = sectionUnits[i].GetComponentInChildren<Image>();
        }
    }

    public void PlaySequence()
    {
        if (coroutineSequence != null)
        {
            StopCoroutine(coroutineSequence);
        }
        coroutineSequence = StartCoroutine(CoroutineSequence());
    }

    private IEnumerator CoroutineSequence()
    {
        int maxDealt = 0;
        for (int i = 0; i < sectionUnits.Length; i++)
        {
            maxDealt = Mathf.Max(maxDealt, resultFormat.unitFormats[i].totalDealt);
        }

        for (float t = 0; t < 1f; t += Time.deltaTime)
        {
            for (int i = 0; i < sectionUnits.Length; i++)
            {
                float tPrime = Mathf.Sin(t * Mathf.PI * 0.5f);
                float tDealt = Mathf.Lerp(0f, 1f, tPrime * resultFormat.unitFormats[i].totalDealt / maxDealt);
                sectionTransformCache[i].sizeDelta = new Vector2(Mathf.Lerp(0f, 640f, tDealt), sectionTransformCache[i].sizeDelta.y);
                sectionTextCache[i].text = string.Format("{0:0}", tPrime * resultFormat.unitFormats[i].totalDealt);
                sectionImageCache[i].color = gradientColor.Evaluate(tDealt);
            }
            yield return null;
        }   
    }
}
