using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ArtifactPopupKeywordElement : MonoBehaviour
{
    [SerializeField]
    private Image keywordImage;
    [SerializeField]
    private TMP_Text keywordLevelText;

    public void SetArtifactKeyword(int keywordId, int level)
    {
        KeywordInfoDB keywordInfoDB = DatabaseCenter.Get<KeywordInfoDB>();

        string name = keywordInfoDB.GetKeyword(keywordId).name;
        string hex = keywordInfoDB.GetKeyword(keywordId).HEX;


        keywordImage.sprite = AddressableLoader.Load<Sprite>("Keyword/" + keywordId);
        keywordLevelText.text = level > 0 ? 
        "<link=" + keywordId + "><color=" + hex + ">" + name + "</color> +" + level.ToString() + "</link>" :
        "<link=" + keywordId + "><color=" + hex + ">" + name + "</color></link>";
    }
}