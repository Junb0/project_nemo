using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class ArtifactPopupKeyword : MonoBehaviour
{
    [SerializeField]
    private ArtifactPopupKeywordElement[] keywordElementPrefab;
    public void SetArtifactKeyword(List<KeywordData> keywords)
    {
        for(int i = 0; i < keywordElementPrefab.Length; ++i)
        {
            if(i < keywords.Count)
            {
                keywordElementPrefab[i].gameObject.SetActive(true);
                keywordElementPrefab[i].SetArtifactKeyword(keywords[i].keyword, keywords[i].level);
            }
            else
            {
                keywordElementPrefab[i].gameObject.SetActive(false);
            }
        }
    }
}