using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using UnityEngine.UI;
using CodeStage.AntiCheat.ObscuredTypes;

public class QuestList : MonoBehaviour
{
    [SerializeField] private GameObject QuestPanel;

    private QuestType questType;

    void OnEnable()
    {
        Daily();
    }
    public void QuestPanelInit()
    {
            Transform parent = QuestPanel.transform.parent;
            Dictionary<ObscuredInt, ObscuredInt> playerQuestData = DatabaseCenter.Get<QuestDB>().PlayerQuestData;
            Dictionary<int, QuestData> questDataDic = DatabaseCenter.Get<QuestInfoDatabase>().QuestDataDic;

            for(int i = 0; i < parent.childCount; i++)
            {
                parent.GetChild(i).gameObject.SetActive(false);
            }
            for(int i = 1; i < playerQuestData.Count+1; i++)
            {
                if(questDataDic[i].questType != questType)
                {
                    continue;
                }
                GameObject G = null;
                if(i > parent.childCount)
                {
                    G = Instantiate(QuestPanel, parent);
                }
                if(G == null)
                {
                    G = parent.GetChild(i-1).gameObject;
                }
                G.SetActive(true);
                G.transform.Find("Name").GetComponent<TMPro.TextMeshProUGUI>().text = questDataDic[i].name;
                G.transform.Find("ProcessText").GetComponent<TMPro.TextMeshProUGUI>().text = playerQuestData[i].ToString() + "/" + questDataDic[i].goal;
                G.transform.Find("RewardText").GetComponent<TMPro.TextMeshProUGUI>().text = questDataDic[i].reward.ToString();
                
                G.transform.Find("ProcessBar").transform.localScale = Vector2.right *playerQuestData[i] / questDataDic[i].goal + Vector2.up;
            }
    }
    public void Daily()
    {
        questType = QuestType.Daily;
        QuestPanelInit();
    }
    public void Weekly()
    {
        questType = QuestType.Weekly;
        QuestPanelInit();
    }
    public void Endless()
    {
        questType = QuestType.Endless;
        QuestPanelInit();
    }
}
