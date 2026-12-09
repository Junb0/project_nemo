using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using Unity.Mathematics;
public class StageUnitStatUI : MonoBehaviour
{
    [SerializeField] private StatType type;
    [SerializeField] private TMP_Text damageBaseText;

    private int index = 0;

    public void Start()
    {
        NemoStageStatGetter.OnChangeStat[type].Subscribe(stat =>
        {
            if(type == StatType.Damage)
            {
                SetBaseAttackText(stat.damage);
            }
            else if (type == StatType.Hp)
            {
                SetBaseAttackText(stat.hp);
            }
        }).AddTo(this);
        SetBaseAttackText(NemoStageStatGetter.GetStat(type));
    }
    public void SetBaseAttackText(float damage)
    {
        damageBaseText.text = (100 + damage).ToString() + "%";
        damageBaseText.transform.localScale = Vector3.one * (1 + ((100 + damage) / 100) * 0.01f);
        damageBaseText.color = Color.white - new Color(0, 0.5f, 0.5f, 0) * (damage) / 500;
    }
}
