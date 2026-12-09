using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;
public class BossHP : MonoBehaviour
{
    [SerializeField] private Image hpBar;
    [SerializeField] private TMP_Text bossNameText;
    public StageTimerBossUI stageTimerBossUI;

    private Namo namo;

    private void Awake()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
    }
    public void Off()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
        stageTimerBossUI.OnOffBoss(false);
    }
    public void On(Namo namo_)
    {
        stageTimerBossUI.OnOffBoss(true);
        bossNameText.gameObject.SetActive(true);
        hpBar.gameObject.SetActive(true);
        namo = namo_;
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(true);
        }
        NemoNameDatabase nemoNameDatabase = DatabaseCenter.Get<NemoNameDatabase>();
        bossNameText.text = nemoNameDatabase.GetName(namo.GetId());
    }

    public void UpdateHP()
    {
        hpBar.fillAmount = namo.GetHp() / namo.GetHpm();
    }

    public void Update()
    {
        if((namo == null || namo.GetHp() <= 0 || namo.gameObject.activeSelf == false) && stageTimerBossUI.isBoss)
        {
            Off();
            return;
        }
        if (namo != null)
        {
            UpdateHP();
        }
    }
}
