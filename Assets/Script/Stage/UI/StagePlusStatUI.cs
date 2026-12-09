using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using Unity.Mathematics;
public class StagePlusStatUI : MonoBehaviour, Iinit
{
    [SerializeField] private TMP_Text damageText;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private GameObject damageMax;
    [SerializeField] private TMP_Text damageBaseText;
    [SerializeField] private GameObject hpMax;
    [SerializeField] private TMP_Text hpBaseText;
    [SerializeField] private TMP_Text realDamageText;
    [SerializeField] private TMP_Text realHpText;

    [SerializeField] private TMP_Text testText;
    UserDeckDB.DeckData deckData;

    public int index = 0;
    public void AwakeInit()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            if (StageBinder.namoDeckCreate.DeckNamoList.Count <= index)
            {
                return;
            }
            realDamageText.text = BigNumber.FloatUnit.FormatNumber(math.floor(StageBinder.namoDeckCreate.DeckNamoList[index].GetAttDamage()));
            realHpText.text = BigNumber.FloatUnit.FormatNumber(math.floor(StageBinder.namoDeckCreate.DeckNamoList[index].GetHpm()));
            StageBinder.namoDeckCreate.DeckNamoList[index].OnChangeAttDamage.Subscribe(_ =>
            {
                realDamageText.text = BigNumber.FloatUnit.FormatNumber(math.floor(_));
            }).AddTo(this);
            StageBinder.namoDeckCreate.DeckNamoList[index].OnChangeHpm.Subscribe(_ =>
            {
                realHpText.text = BigNumber.FloatUnit.FormatNumber(math.floor(_));
            }).AddTo(this);
            /*StageBinder.namoDeckCreate.DeckNamoList[index].OnDebugAttackStat.Subscribe(list =>
            {
                testText.text = $"{list[0]} = {list[1]} * {list[2]} * {list[3]} * {list[4]} + {list[5]}";
            }).AddTo(this);*/
        }).AddTo(this);
    }
    public void Start()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        if (NormalStageSystem.STAGE_TYPE != StageType.RANKPVP)
        {
            deckData = userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType());
        }
        else
        {
            deckData = userDeckDB.GetDeckData(UserDeckDB.DeckType.Pvp_Offense);
        }

        int[] keys = deckData.nemoPosition.Keys.ToArray();
        if (keys.Length <= index)
        {
            gameObject.SetActive(false);
            return;
        }

        NemoStageStatGetter.OnChangeStat[StatType.Damage].Subscribe(stat =>
        {
            SetBaseAttackText(stat.damage);
        }).AddTo(this);
        SetBaseAttackText(NemoStageStatGetter.GetStat(StatType.Damage));
        NemoStageStatGetter.OnChangeStat[StatType.Hp].Subscribe(stat =>
        {
            SetBaseHpText(stat.hp);
        }).AddTo(this);
        SetBaseHpText(NemoStageStatGetter.GetStat(StatType.Hp));
        NemoStageStatGetter.OnChangeStat[StatType.FinalDamage].Subscribe(stat =>
        {
            SetAttackText(stat.finalDamage);
            //realDamageText.text = BigNumber.FloatUnit.FormatNumber(math.floor(GetDamageStat(index)));
        }).AddTo(this);
        SetAttackText(NemoStageStatGetter.GetStat(StatType.FinalDamage));
        NemoStageStatGetter.OnChangeStat[StatType.FinalHp].Subscribe(stat =>
        {
            SetHpText(stat.finalHp);
            if (StageBinder.namoDeckCreate.DeckNamoList.Count <= index)
            {
                return;
            }
            //realHpText.text = BigNumber.FloatUnit.FormatNumber(math.floor(StageBinder.namoDeckCreate.DeckNamoList[index].GetHpm()));
        }).AddTo(this);
        SetHpText(NemoStageStatGetter.GetStat(StatType.FinalHp));

        //SetBaseAttackText(NemoStageStatGetter.nemoStatData[index].damage);
        damageMax.SetActive(false);
        hpMax.SetActive(false);
        //SetBaseHpText(NemoStageStatGetter.nemoStatData[index].hp);
        //SetAttackText(NemoStageStatGetter.nemoStatData[index].finalDamage);
        //SetHpText(NemoStageStatGetter.nemoStatData[index].finalHp);
        if (StageBinder.namoDeckCreate.DeckNamoList.Count <= index)
        {
            return;
        }
    }
    public void SetBaseAttackText(float damage)
    {
        damageBaseText.text = (100 + damage).ToString() + "%";
        /*if (damage >= NemoStageStatGetter.GetStatMax())
        {
            damageMax.SetActive(true);
        }
        else
        {
            damageMax.SetActive(false);
        }*/
        damageBaseText.transform.localScale = Vector3.one * (1 + ((100 + damage) / 100) * 0.05f);
        damageBaseText.color = Color.white - new Color(0, 0.5f, 0.5f, 0) * (damage) / 100;
        //realDamageText.text = BigNumber.FloatUnit.FormatNumber(math.floor(GetDamageStat(index)));
    }
    public void SetBaseHpText(float hp)
    {
        hpBaseText.text = (100 + hp).ToString() + "%";
        /*if (hp >= NemoStageStatGetter.GetStatMax())
        {
            hpMax.SetActive(true);
        }
        else
        {
            hpMax.SetActive(false);
        }*/
        hpBaseText.transform.localScale = Vector3.one * (1 + ((100 + hp) / 100) * 0.05f);
        hpBaseText.color = Color.white - new Color(0, 0.5f, 0.5f, 0) * (hp) / 100;
        if (StageBinder.namoDeckCreate.DeckNamoList.Count <= index)
        {
            return;
        }
        //realHpText.text = BigNumber.FloatUnit.FormatNumber(math.floor(StageBinder.namoDeckCreate.DeckNamoList[index].GetHpm()));
    }
    public void SetAttackText(float damage)
    {
        damageText.text = ((int)((damage + 1) * 100)).ToString() + "%";
        damageText.transform.localScale = Vector3.one * (1 + (1 + damage) * 0.05f);
        damageText.color = Color.white - new Color(0, 0.5f, 0.5f, 0) * (damage);
    }
    public void SetHpText(float hp)
    {
        hpText.text = ((int)((hp + 1) * 100)).ToString() + "%";
        hpText.transform.localScale = Vector3.one * (1 + (1 + hp) * 0.05f);
        hpText.color = Color.white - new Color(0, 0.5f, 0.5f, 0) * (hp);
    }


    public float GetDamageStat(int index)
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        int[] keys = deckData.nemoPosition.Keys.ToArray();
        NemoInfoDatabase.NemoStatData stat = NemoStatGetter.GetNemoStatData(keys[index]);
        NemoInfoDatabase.NemoStatData statP = NemoStageStatGetter.nemoStatData;
        return stat.damage * (100 + statP.damage) / 100 * (stat.finalDamage + statP.finalDamage);
    }
}
