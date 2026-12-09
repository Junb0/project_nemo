using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
// using BackEndChat.Message;
using System.Numerics;

public class StageResultUnit : MonoBehaviour
{
    private Animation levelupAnimation;

    [SerializeField]
    private Image imageUnit;

    [SerializeField]
    private Image imageExpBar;

    [SerializeField]
    private TextMeshProUGUI textName;

    [SerializeField]
    private TextMeshProUGUI textLevel;

    [SerializeField]
    private TextMeshProUGUI textExp;

    private Coroutine coroutineExpBar = null;

    private NemoInfoDatabase databaseCache;

    private int unitId = -1;

    public void Awake()
    {
        levelupAnimation = GetComponent<Animation>();
    }

    public void SetUnit(int unitID)
    {
        unitId = unitID;
        if (databaseCache == null)
            databaseCache = DatabaseCenter.Get<NemoInfoDatabase>();

        NemoInfoDatabase.NemoInfoData nemoInfoData = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(unitID);
        imageUnit.sprite = AddressableLoader.GetSprite(nemoInfoData.image);
        textName.text = nemoInfoData.name;
    }

    public void SetExpFraction(float fraction)
    {
        Debug.Log($"SetExpFraction called with fraction: {fraction}, unitId: {unitId}");
        if (float.IsNaN(fraction) || float.IsInfinity(fraction) || fraction < 0f)
            fraction = 0f;

        int level = Mathf.FloorToInt(fraction);
        float expFraction = Mathf.Repeat(fraction, 1f);

        int totalExp = 0;
        if (unitId == 0)
        {
            PlayerLevelInfoDatabase playerLevelInfoDB = DatabaseCenter.Get<PlayerLevelInfoDatabase>();
            PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
            totalExp = playerLevelInfoDB.GetRequireExp(playerLevelDB.GetPlayerLevel());
        }
        else
        {
            totalExp = databaseCache.GetRequireExp(level);
        }

        imageExpBar.fillAmount = expFraction;
        textLevel.text = string.Format("Lv. {0:00}", level);
        textExp.text = string.Format("{0:0000} / {1:0000}", Mathf.RoundToInt(totalExp * expFraction), totalExp);
        
        Debug.Log($"SetExpFraction: unitId={unitId}, level={level}, expFraction={expFraction}, totalExp={totalExp}");
    }

    public float StartCoroutineExpBar(float preFraction, float postFraction)
    {
        Debug.Log($"StartCoroutineExpBar: preFraction={preFraction}, postFraction={postFraction}");
        float duration = Mathf.Sqrt(Mathf.Abs(preFraction - postFraction));

        if (duration <= 0f)
        {
            SetExpFraction(postFraction);
            return 0f;
        }

        if (coroutineExpBar != null)
        {
            StopCoroutine(coroutineExpBar);
        }
        coroutineExpBar = StartCoroutine(CoroutineExpBar(preFraction, postFraction, duration));

        return duration;
    }

    private IEnumerator CoroutineExpBar(float preFraction, float postFraction, float duration)
    {
        float lastFraction = preFraction;
        for (float t = 0; t < 1; t += Time.deltaTime / duration)
        {
            float tPrime = Mathf.Sin(t * Mathf.PI * 0.5f);
            float currentFraction = Mathf.Lerp(preFraction, postFraction, tPrime);
            SetExpFraction(currentFraction);
            if (Mathf.Floor(currentFraction) > Mathf.Floor(lastFraction))
            {
                levelupAnimation.Stop();
                levelupAnimation.Play();
            }
            lastFraction = currentFraction;
            yield return null;
        }
        if (Mathf.Floor(postFraction) > Mathf.Floor(lastFraction))
        {
            levelupAnimation.Stop();
            levelupAnimation.Play();
        }
        SetExpFraction(postFraction);
    }
}
