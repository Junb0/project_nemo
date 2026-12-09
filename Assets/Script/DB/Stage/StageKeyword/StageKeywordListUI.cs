using UnityEngine;
using System.Collections.Generic;
using UniRx;
public class StageKeywordListUI : MonoBehaviour
{
    [SerializeField]
    private StageKeywordElement[] keywordElements;
    [SerializeField] private int index;
    public void Start()
    {
        NemoOtherStat.OnChangeOtherStat[index].Subscribe(SetKeyword);
        SetKeyword(NemoOtherStat.GetKeywordList(index));
    }
    public void SetKeyword(List<KeywordData> keywordDataList)
    {
        for(int i = 0; i < keywordElements.Length; ++i)
        {
            if(i < keywordDataList.Count)
            {
                keywordElements[i].gameObject.SetActive(true);
                keywordElements[i].SetKeywordText(keywordDataList[i].keyword, keywordDataList[i].level);
            }
            else
            {
                keywordElements[i].gameObject.SetActive(false);
            }
        }
    }
}