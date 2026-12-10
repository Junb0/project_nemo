using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using Unity.Mathematics;
using System;

public class StageUnitInfoUI : MonoBehaviour
{
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private TMP_Text damageText;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text attSpeedText;
    [SerializeField] private TMP_Text criticalChanceText;
    [SerializeField] private TMP_Text criticalDamageText;
    [SerializeField] private TMP_Text moveSpeedText;
    [SerializeField] private TMP_Text defText;
    [SerializeField] private TMP_Text healText;
    [SerializeField] private TMP_Text hpDrainText;
    [SerializeField] private TMP_Text skillCoolTimeText;
    [SerializeField] private TMP_Text skillDamageText;
    [SerializeField] private TMP_Text finalDamageText;

    [SerializeField] private Image[] artifacts;

    public void Init(int pos)
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType());

        int[] keys = deckData.nemoPosition.Keys.ToArray();

        NemoInfoDatabase.NemoStatData nemoStatData = NemoStatGetter.GetNemoStatData(keys[pos]);
        NemoInfoDatabase.NemoStatData nemoPlusStatData = NemoStageStatGetter.nemoStatData;

        nemoIcon.SetId(keys[pos]);
/*
        damageText.text ="공격력 : "+ ((int)(nemoStatData.damage * (100+nemoPlusStatData.damage)/100 )).ToString() + " <color=red>(+" + nemoPlusStatData.damage.ToString() + "%)</color>";
        hpText.text = "체력 : "+((int)(nemoStatData.hp * (100+nemoPlusStatData.hp)/100 )).ToString() + " <color=red>(+" + nemoPlusStatData.hp.ToString() + "%)</color>";
        attSpeedText.text = "공격속도 : "+ ((nemoStatData.attackSpeed * (100+nemoPlusStatData.attackSpeed)/100 )).ToString() + " <color=red>(+" + nemoPlusStatData.attackSpeed.ToString() + "%)</color>";
        criticalChanceText.text = "치명타 확률 : "+((int)(nemoStatData.criticalChance + nemoPlusStatData.criticalChance)).ToString() + "% <color=red>(+" + nemoPlusStatData.criticalChance.ToString() + "%)</color>";
        criticalDamageText.text = "치명타 데미지 : "+((int)(nemoStatData.criticalDamage + nemoPlusStatData.criticalDamage)).ToString() + "% <color=red>(+" + nemoPlusStatData.criticalDamage.ToString() + "%)</color>";
        moveSpeedText.text = "이동속도 : "+(nemoStatData.speed +nemoPlusStatData.speed).ToString() + " <color=red>(+" + nemoPlusStatData.speed.ToString() + ")</color>";
        defText.text = "피해 경감 : "+((int)(nemoStatData.guard + nemoPlusStatData.guard)).ToString() + "% <color=red>(+" + nemoPlusStatData.guard.ToString() + "%)</color>";
        healText.text = "체력 재생 : "+((int)(nemoStatData.hpRegen + nemoPlusStatData.hpRegen)).ToString() + "% <color=red>(+" + nemoPlusStatData.hpRegen.ToString() + "%)</color>";
        hpDrainText.text = "생명력 흡수 : "+((int)(nemoStatData.hpDrain + nemoPlusStatData.hpDrain)).ToString() + "% <color=red>(+" + nemoPlusStatData.hpDrain.ToString() + "%)</color>";
        int cool = (int)Mathf.Min(nemoStatData.skillCoolTime[0] + nemoPlusStatData.skillCoolTime[0],nemoStatData.skillCoolTime[1] + nemoPlusStatData.skillCoolTime[1],nemoStatData.skillCoolTime[2] + nemoPlusStatData.skillCoolTime[2]);
        int coolPlus = (int)Mathf.Min(nemoPlusStatData.skillCoolTime[0],nemoPlusStatData.skillCoolTime[1],nemoPlusStatData.skillCoolTime[2]);
        skillCoolTimeText.text = "스킬 쿨타임 : "+cool.ToString() + "% <color=red>(+" + coolPlus.ToString() + "%)</color>";
        int damage = (int)Mathf.Min(nemoStatData.skillDamage[0] + nemoPlusStatData.skillDamage[0],nemoStatData.skillDamage[1] + nemoPlusStatData.skillDamage[1],nemoStatData.skillDamage[2] + nemoPlusStatData.skillDamage[2]);
        int damagePlus = (int)Mathf.Min(nemoPlusStatData.skillDamage[0],nemoPlusStatData.skillDamage[1],nemoPlusStatData.skillDamage[2]);
        skillDamageText.text = "스킬 데미지 : "+damage.ToString() + "% <color=red>(+" + damagePlus.ToString() + "%)</color>";
*/
        damageText.text = SteamText.T("stage.StageUnitInfoUI.1")+ ((int)(nemoStatData.damage * (100+nemoPlusStatData.damage)/100 )).ToString() + ((nemoPlusStatData.damage <= 0)?"":" <color=red>(+" + Math.Round(nemoPlusStatData.damage,1).ToString() + "%)</color>");
        hpText.text = SteamText.T("stage.StageUnitInfoUI.2")+((int)(nemoStatData.hp * (100+nemoPlusStatData.hp)/100 )).ToString() + ((nemoPlusStatData.hp <= 0)?"":" <color=red>(+" + Math.Round(nemoPlusStatData.hp,1).ToString() + "%)</color>");
        attSpeedText.text = SteamText.T("stage.StageUnitInfoUI.3")+ ((nemoStatData.attackSpeed * (100+nemoPlusStatData.attackSpeed)/100 )).ToString() + ((nemoPlusStatData.attackSpeed <= 0)?"":" <color=red>(+" + Math.Round(nemoPlusStatData.attackSpeed,1).ToString() + "%)</color>");
        criticalChanceText.text = SteamText.T("stage.StageUnitInfoUI.4")+((int)(nemoStatData.criticalChance + nemoPlusStatData.criticalChance)).ToString() + "%" + ((nemoPlusStatData.criticalChance <= 0)?"":" <color=red>(+" + Math.Round(nemoPlusStatData.criticalChance,1).ToString() + "%)</color>");
        criticalDamageText.text = SteamText.T("stage.StageUnitInfoUI.5")+((int)(nemoStatData.criticalDamage + nemoPlusStatData.criticalDamage)).ToString() + "%" + ((nemoPlusStatData.criticalDamage <= 0)?"":" <color=red>(+" + Math.Round(nemoPlusStatData.criticalDamage,1).ToString() + "%)</color>");
        moveSpeedText.text = SteamText.T("stage.StageUnitInfoUI.6")+(nemoStatData.speed +nemoPlusStatData.speed).ToString() + ((nemoPlusStatData.speed <= 0)?"":" <color=red>(+" + Math.Round(nemoPlusStatData.speed,1).ToString() + ")</color>");
        defText.text = SteamText.T("stage.StageUnitInfoUI.7")+((int)(nemoStatData.guard + nemoPlusStatData.guard)).ToString() + "%" + ((nemoPlusStatData.guard <= 0)?"":" <color=red>(+" + Math.Round(nemoPlusStatData.guard,1).ToString() + "%)</color>");
        healText.text = SteamText.T("stage.StageUnitInfoUI.8")+((int)(nemoStatData.hpRegen + nemoPlusStatData.hpRegen)).ToString() + "%" + ((nemoPlusStatData.hpRegen <= 0)?"":" <color=red>(+" + Math.Round(nemoPlusStatData.hpRegen,1).ToString() + "%)</color>");
        hpDrainText.text = SteamText.T("stage.StageUnitInfoUI.9")+((int)(nemoStatData.hpDrain + nemoPlusStatData.hpDrain)).ToString() + "%" + ((nemoPlusStatData.hpDrain <= 0)?"":" <color=red>(+" + Math.Round(nemoPlusStatData.hpDrain,1).ToString() + "%)</color>");
        int cool = (int)Mathf.Min(nemoStatData.skillCoolTime[0] + nemoPlusStatData.skillCoolTime[0],nemoStatData.skillCoolTime[1] + nemoPlusStatData.skillCoolTime[1],nemoStatData.skillCoolTime[2] + nemoPlusStatData.skillCoolTime[2]);
        int coolPlus = (int)Mathf.Min(nemoPlusStatData.skillCoolTime[0],nemoPlusStatData.skillCoolTime[1],nemoPlusStatData.skillCoolTime[2]);
        skillCoolTimeText.text = SteamText.T("stage.StageUnitInfoUI.10")+cool.ToString() + "%" + ((coolPlus <= 0)?"":" <color=red>(+" + coolPlus.ToString() + "%)</color>");
        int damage = (int)Mathf.Min(nemoStatData.skillDamage[0] + nemoPlusStatData.skillDamage[0],nemoStatData.skillDamage[1] + nemoPlusStatData.skillDamage[1],nemoStatData.skillDamage[2] + nemoPlusStatData.skillDamage[2]);
        int damagePlus = (int)Mathf.Min(nemoPlusStatData.skillDamage[0],nemoPlusStatData.skillDamage[1],nemoPlusStatData.skillDamage[2]);
        skillDamageText.text = SteamText.T("stage.StageUnitInfoUI.11")+damage.ToString() + "%" + ((damagePlus <= 0)?"":" <color=red>(+" + damagePlus.ToString() + "%)</color>");
        finalDamageText.text = SteamText.T("stage.StageUnitInfoUI.12")+((int)((nemoStatData.finalDamage + nemoPlusStatData.finalDamage)*100)).ToString() + "%" + ((nemoPlusStatData.finalDamage <= 0)?"":" <color=red>(+" + Math.Round(nemoPlusStatData.finalDamage*100,1).ToString() + "%)</color>");
        
        OnChangeArtifact(NemoStageStatGetter.GetArtifactList(pos));
    }
    
    private void OnChangeArtifact(List<ArtifactIngameData> artifactList)
    {
        for(int i=0;i<3;i++)
        {
            if(i>=artifactList.Count)
            {
                artifacts[i].gameObject.SetActive(false);
                continue;
            }
            artifacts[i].gameObject.SetActive(true);
            artifacts[i].sprite = AddressableLoader.GetSprite("Artifact/Sprite" + ((artifactList[i].id%3)+501));
            artifacts[i].GetComponent<ArtifactIconButton>().SetId(artifactList[i].id, artifactList[i].enchantType);
        }
    }
}
