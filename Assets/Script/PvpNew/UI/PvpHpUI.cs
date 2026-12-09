using UnityEngine;
using UnityEngine.UI;
using Zenject;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class PvpHpUI : MonoBehaviour
{
    [SerializeField] private Image hpBar;
    [SerializeField] private TMP_Text hpPercentText;
    [SerializeField] private TMP_Text nickname;
    [SerializeField] private TMP_Text battlePower;

    private List<Namo> namos;
    private float maxHp;

    public void InitializeHpBars(List<Namo> namos, string playerNickname, int playerBattlePower)
    {
        this.namos = namos;
        nickname.text = playerNickname;
        battlePower.text = playerBattlePower.ToString();

        maxHp = 0f;
        foreach (var namo in namos)
        {
            maxHp += namo.GetHpm();
        }
        StartCoroutine(UpdateCoroutine());
        UpdateHpBars();
    }
    IEnumerator UpdateCoroutine()
    {
        while (true)
        {
            UpdateHpBars();
            yield return new WaitForSeconds(0.5f);
        }
    }
    public void UpdateHpBars()
    {
        if (namos == null || namos.Count == 0) return;

        float currentHp = 0f;
        foreach (var namo in namos)
        {
            float namoHp = namo.GetHp();
            if (namoHp < 0) namoHp = 0; // Ensure no negative HP
            currentHp += namoHp;
        }

        float hpPercent = currentHp / maxHp;
        hpBar.fillAmount = hpPercent;
        hpPercentText.text = $"{(hpPercent * 100).ToString("F1")}%";
    }
}