using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;

public class PunchEarnUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI punchLeftText;
    [SerializeField] private TextMeshProUGUI punchRefillTimeText;
    [SerializeField] private TextMeshProUGUI goldText;

    [SerializeField] private PunchEarnManager punchEarnManager;
    private Coroutine goldTweenCoroutine;
    private int beforeGold = 0;

    public void Start()
    {
        punchLeftText.text = "Punch: " + punchEarnManager.PunchCount.ToString();
        punchEarnManager.OnPunchCountChangedSubject.Subscribe((punchCount) =>
        {
            punchLeftText.text = "Punch: " + punchCount.ToString();
        }).AddTo(gameObject);

        goldText.text = punchEarnManager.Gold.Value.ToString() + "G";
        beforeGold = punchEarnManager.Gold.Value;
        punchEarnManager.Gold.Subscribe((gold) =>
        {
            if(goldTweenCoroutine != null)
            {
                StopCoroutine(goldTweenCoroutine);
            }
            goldTweenCoroutine = StartCoroutine(GoldTextSetter());

        }).AddTo(gameObject);
    }

    private IEnumerator GoldTextSetter()
    {
        int startGold = beforeGold;
        int targetGold = punchEarnManager.Gold.Value;
        float targetTime = 0.3f;
        float timer = 0;
        beforeGold = punchEarnManager.Gold.Value;

        while (timer < targetTime)
        {
            timer += Time.deltaTime;
            goldText.text = ((int)Mathf.Lerp(startGold, targetGold, timer / targetTime)).ToString() + "G";
            yield return null;
        }
    }
}
