using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using System.Text.RegularExpressions;

public class ArtifactPopupText : MonoBehaviour
{
    [SerializeField] private TMP_Text artifactName;
    [SerializeField] private TMP_Text artifactDescription; 
    [SerializeField] private Image artifactImage;

    [SerializeField] private TMP_Text artifactBaseAttack;
    [SerializeField] private TMP_Text artifactBaseHp;
    [SerializeField] private TMP_Text artifactPlustAttack;
    [SerializeField] private TMP_Text artifactPlustHp;
    [SerializeField] private Image cardImage;
    [SerializeField] private EnchantUI enchantUI;
    [SerializeField] private Material shineMaterial;

    [SerializeField] private ArtifactPopupKeyword artifactPopupKeyword;

    public TMP_Text ArtifactDescription => artifactDescription;
    public void SetArtifact(ArtifactInfoDB.Artifact arti, EnchantType enchantType)
    {
        ArtifactInfoDB artifact = DatabaseCenter.Get<ArtifactInfoDB>();
        TraitInfoDB trait = DatabaseCenter.Get<TraitInfoDB>();

        artifactName.text = arti.name;
        artifactDescription.text = "";
        if (arti.stat.statDic[StatType.Damage] != 0)
        {
            artifactBaseAttack.alignment = TextAlignmentOptions.Left;
            artifactBaseAttack.text = " + " + ((int)(float)arti.stat.statDic[StatType.Damage]) + "%";
        }
        else
        {
            artifactBaseAttack.alignment = TextAlignmentOptions.Center;
            artifactBaseAttack.text = "-";
        }
        if (arti.stat.statDic[StatType.Hp] != 0)
        {
            artifactBaseHp.alignment = TextAlignmentOptions.Left;
            artifactBaseHp.text = " + " + ((int)(float)arti.stat.statDic[StatType.Hp]) + "%";
        }
        else
        {
            artifactBaseHp.alignment = TextAlignmentOptions.Center;
            artifactBaseHp.text = "-";
        }
        if (arti.stat.statDic[StatType.FinalDamage] != 0)
        {
            artifactPlustAttack.alignment = TextAlignmentOptions.Left;
            artifactPlustAttack.text = " + " + (int)(float)(arti.stat.statDic[StatType.FinalDamage] * 100) + "%";
        }
        else
        {
            artifactPlustAttack.text = "-";
            artifactPlustAttack.alignment = TextAlignmentOptions.Center;
        }
        if (arti.stat.statDic[StatType.FinalHp] != 0)
        {
            artifactPlustHp.alignment = TextAlignmentOptions.Left;
            artifactPlustHp.text = " + " + (int)(float)(arti.stat.statDic[StatType.FinalHp] * 100) + "%";
        }
        else
        {
            artifactPlustHp.text = "-";
            artifactPlustHp.alignment = TextAlignmentOptions.Center;
        }
        if (arti.effectName != "")
        {
            artifactDescription.text += "<b>•" + arti.effectName + "•</b>\n";
        }
        if (arti.effectDesc != "")
        {
            artifactDescription.text += SetDescription(arti.effectDesc) + "\n";
            //artifactDescription.color = new Color(0, 0, 0, 1);
        }
        else
        {
            artifactDescription.text +="<i>"+arti.desc + "</i>\n";
            //artifactDescription.color = new Color(0, 0, 0, 0.6f);
        }
        artifactImage.sprite = AddressableLoader.GetSprite("Artifact/Sprite" + (arti.id));


        SetSprite(arti.grade, enchantType);
        SetKeyword(arti);
        enchantUI.SetEnchant(enchantType);

    }
    public void SetKeyword(ArtifactInfoDB.Artifact arti)
    {
        artifactPopupKeyword.SetArtifactKeyword(arti.keywords);
    }
    public string SetDescription(string description)
    {
        KeywordInfoDB keywordInfoDB = DatabaseCenter.Get<KeywordInfoDB>();
        if (!SteamMode.Enabled) description = description.Replace("n", "\n");
        description = Regex.Replace(description, @"\[(\d+),([^\]]+)\]", match =>
        {
            KeywordInfoDB.Keyword key = keywordInfoDB.GetKeyword(int.Parse(match.Groups[1].Value));
            if(string.IsNullOrEmpty(key.HEX))
            {
                return match.Value; // HEX 값이 없는 경우 원래 텍스트 반환
            }
            return "<link=" + key.id + "><color="+key.HEX+">" + match.Groups[2].Value + "</color></link>"; // 쉼표 뒤 텍스트
        });
        description = Regex.Replace(description, @"\[(\d+)\]", match =>
        {
            int id = int.Parse(match.Groups[1].Value);

            if (id < 1000)
            {
                return "<sprite=" + (id-1) + ">";
            }
            else
            {
                KeywordInfoDB.Keyword key = keywordInfoDB.GetKeyword(int.Parse(match.Groups[1].Value));
                if(string.IsNullOrEmpty(key.HEX))
                {
                    return match.Value; // HEX 값이 없는 경우 원래 텍스트 반환
                }
                return "<link=" + key.id + "><color=" + key.HEX + ">" + key.name + "</color></link>"; // 아이디에 해당하는 키워드 이름
            }
        });

        return description;
    }

    public void SoldOut()
    {
        artifactDescription.text = SteamText.T("stage.ArtifactPopupText.1");
        artifactName.text = SteamText.T("stage.ArtifactPopupText.1");
    }

    private void SetSprite(int artifactGrade, EnchantType enchantType)
    {
        if(cardImage == null)
        {
            cardImage = GetComponent<Image>();
        }

        if(enchantType == EnchantType.None)
        {
            cardImage.material = null;
        }
        else
        {
            cardImage.material = shineMaterial;
        }
        if (artifactGrade == 0)
        {
            cardImage.sprite = AddressableLoader.GetSprite("Image/Artifact/1");
        }
        else if (artifactGrade == 1)
        {
            cardImage.sprite = AddressableLoader.GetSprite("Image/Artifact/2");
        }
        else if (artifactGrade == 2)
        {
            cardImage.sprite = AddressableLoader.GetSprite("Image/Artifact/3");
        }
        else if (artifactGrade == 3)
        {
            cardImage.sprite = AddressableLoader.GetSprite("Image/Artifact/4");
        }
        else if (artifactGrade == 4)
        {
            cardImage.sprite = AddressableLoader.GetSprite("Image/Artifact/5");
        }
        
    }
}

