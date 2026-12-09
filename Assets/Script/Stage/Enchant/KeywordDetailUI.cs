using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using UniRx;

public class KeywordDetailUI : MonoBehaviour
{
    [SerializeField] private TMP_Text keywordName;
    [SerializeField] private TMP_Text keywordDesc;
    [SerializeField] private TMP_Text keywordType;

    public void SetKeyword(int id)
    {
        KeywordInfoDB keywordInfoDB = DatabaseCenter.Get<KeywordInfoDB>();

        KeywordInfoDB.Keyword keyword = keywordInfoDB.GetKeyword(id);
        
        if (keyword == null)
        {
            keywordName.text = "Unknown Keyword";
            keywordDesc.text = "No description available.";
            return;
        }
        keywordName.text = $"<color={keyword.HEX}>{keyword.name}</color>";
        keywordDesc.text = $"{keyword.desc}";
        keywordType.text = $"[{keyword.categoryText}]";
    }
}