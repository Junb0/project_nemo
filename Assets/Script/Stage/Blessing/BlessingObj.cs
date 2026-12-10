using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using System.Text.RegularExpressions;
public class BlessingObj : MonoBehaviour
{
    [SerializeField] private TMP_Text blessingName;
    [SerializeField] private TMP_Text blessingDescription;
    [SerializeField] private Image blessingImage;

    [Header("nullable")]
    [SerializeField] private BlessingIcon blessingIcon;
    [SerializeField] private TMP_Text blessingRarityText;

    private int id;
    public Subject<int> OnClickBlessingSubject = new Subject<int>();

    public void SetBlessing(BlessingInfoDB.Blessing blessing)
    {
        if(blessing == null)
        {
            blessingName.text = "";
            blessingDescription.text = "";
            if (blessingImage != null)
            {
                blessingImage.gameObject.SetActive(false);
            }
            SetNullable(null);
            return;
        }

        this.id = blessing.id;
        blessingName.text = blessing.name;
        SetDescription(blessing.desc);
        if (blessingImage != null)
        {
            blessingImage.sprite = AddressableLoader.GetSprite("Blessing/Sprite" + blessing.id);
            blessingImage.gameObject.SetActive(true);
        }
        SetNullable(blessing);
    }
    public void SetBlessing(int id)
    {
        this.id = id;
        BlessingInfoDB.Blessing blessing = DatabaseCenter.Get<BlessingInfoDB>().BlessingDic[id];
        blessingName.text = blessing.name;
        SetDescription(blessing.desc);
        if (blessingImage != null)
        {
            if (blessing.rarity == BlessingRarity.Common)
                blessingImage.transform.parent.GetComponent<Image>().sprite = AddressableLoader.GetSprite("Blessing/Common");
            else if (blessing.rarity == BlessingRarity.Epic)
                blessingImage.transform.parent.GetComponent<Image>().sprite = AddressableLoader.GetSprite("Blessing/Epic");
            else if (blessing.rarity == BlessingRarity.Legendary)
                blessingImage.transform.parent.GetComponent<Image>().sprite = AddressableLoader.GetSprite("Blessing/Legendary");
            else
                blessingImage.transform.parent.GetComponent<Image>().sprite = AddressableLoader.GetSprite("Blessing/Common");
            blessingImage.sprite = AddressableLoader.GetSprite("Blessing/Sprite" + id);
            blessingImage.gameObject.SetActive(true);
        }
        SetNullable(blessing);
    }
    public void SetNullable(BlessingInfoDB.Blessing blessing)
    {
        if( blessing == null)
        {
            if (blessingIcon != null)
                blessingIcon.gameObject.SetActive(false);
            if (blessingRarityText != null)
                blessingRarityText.text = SteamText.T("stage.BlessingObj.1");
            return;
        }

        if (blessingIcon != null)
        {
            blessingIcon.gameObject.SetActive(true);
            blessingIcon.SetIcon(blessing.id);
        }
        if (blessingRarityText != null)
        {
            string rarityText = "";
            if (blessing.rarity == BlessingRarity.Common) rarityText = SteamText.T("stage.BlessingObj.2");
            else if (blessing.rarity == BlessingRarity.Epic) rarityText = SteamText.T("stage.BlessingObj.3");
            else if (blessing.rarity == BlessingRarity.Legendary) rarityText = SteamText.T("stage.BlessingObj.4");
            blessingRarityText.text = rarityText;
        }
    }
    public void OnClick()
    {
        OnClickBlessingSubject.OnNext(id);
    }
    public void SetDescription(string description)
    {
        KeywordInfoDB keywordInfoDB = DatabaseCenter.Get<KeywordInfoDB>();
        description = Regex.Replace(description, @"\[(\d+),([^\]]+)\]", match =>
        {
            Debug.Log($"Matched blessing description: {match.Value}" + $" with ID: {match.Groups[1].Value} and Text: {match.Groups[2].Value}");
            KeywordInfoDB.Keyword key = keywordInfoDB.GetKeyword(int.Parse(match.Groups[1].Value));
            if(string.IsNullOrEmpty(key.HEX))
            {
                return match.Value; // HEX 값이 없는 경우 원래 텍스트 반환
            }
            return "<color="+key.HEX+">" + match.Groups[2].Value + "</color>"; // 쉼표 뒤 텍스트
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
                return "<color=" + key.HEX + ">" + key.name + "</color>"; // 아이디에 해당하는 키워드 이름
            }
        });

        blessingDescription.text = description;
    }
}
