using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class DungeonMenu : MonoBehaviour
{


    private PopupAgent popupAgent;
    [SerializeField]
    private GameObject dungeonSelectPopup;
    [SerializeField]
    private Transform contant;


    [SerializeField]
    private DisplayStageInformation stageSelectPopup;


    public void SelectStage(int world, int stage)
    {
        Debug.Log("SET DAILY : " + world + " " + stage);

        DisplayStageInformation.StagePopupInfo stagePopupInfo = new DisplayStageInformation.StagePopupInfo()
        {
            world = -1,
            stage = -1,
            infoString = string.Format("daily-{0}-{1}", world, stage),
            stageDB = DatabaseCenter.Get<StageDB>(),
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
            costId = 16
        };

        stageSelectPopup.GetComponent<DisplayStageInformation>().Initialize(stagePopupInfo);
        popupAgent.PushPopup(stageSelectPopup.gameObject);
    }

    private void Awake()
    {
        popupAgent = GetComponent<PopupAgent>();
        stageSelectPopup = GameObject.FindFirstObjectByType<DisplayStageInformation>(FindObjectsInactive.Include);
    }

    private void Start()
    {
        for(int i=0;i<5;i++)
        {
            if (contant.childCount > i)
            {
                Transform t = contant.GetChild(i);
                t.gameObject.SetActive(true);
                Dungeoninit(t.gameObject, i);
            }
            else
            {
                GameObject g = GameObject.Instantiate(dungeonSelectPopup, contant);
                g.SetActive(true);
                Dungeoninit(g, i);
            }
        }
    }
    private void Dungeoninit(GameObject G,int idx)
    {
        for (int i = 1; i <= 4; i++)
        {
            int b = i;
            Transform t = G.transform.Find(string.Format("Button{0}", i));
            t.GetComponent<UnityEngine.UI.Button>().onClick.RemoveAllListeners();
            t.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() => { SelectStage(1001, idx*5+b); });
            t.Find("Text").GetComponent<TMPro.TextMeshProUGUI>().text = string.Format("{0}",idx*5+b);
        }
    }

}
