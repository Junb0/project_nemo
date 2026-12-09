using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using Unity.Mathematics;

public class StageSelectUnitUI : MonoBehaviour, Iinit
{
    
    public static StageSelectUnitUI Instance;
    
    GameObject[] unitPanel;

    [SerializeField] private GameObject selectPanel;
    [SerializeField] private GameObject unitPanelButton;
    //[SerializeField] private GameObject artifactRejectButton;
    [SerializeField] private TMP_Text title;

    public Subject<int> OnClickSubject = new Subject<int>();
    private List<GameObject> SelectButtons = new List<GameObject>();

    private bool selectFinish = false;
    public void AwakeInit()
    {
        Instance = this;
        Transform T = GameObject.Find("SkillCanvas").transform.Find("Group");
        unitPanel = new GameObject[T.childCount];
        for(int i = 0; i < T.childCount; i++)
        {
            unitPanel[i] = T.GetChild(i).gameObject;
        }
        
    }
    public void Start()
    {
        AutoSystem.GetAutoIngameSystem()?.onAutoReturnSubject.Subscribe(data =>
        {
            if(data.type != AutoDataType.UNIT)
            {
                return;
            }   
            
            OnClick(data.id);
            
        }).AddTo(this);
    }
    public void SelectUnit(bool[] onOff = null)
    {
        selectFinish = false;
        transform.SetAsLastSibling();
        OnClickSubject = new Subject<int>();
        selectPanel.SetActive(true);
        title.text = "";
        for(int i = SelectButtons.Count-1; i >= 0; i--)
        {
            Destroy(SelectButtons[i].gameObject);
        }
        SelectButtons.Clear();
        int count = StageBinder.namoDeckCreate.GetNemoCount();
        for (int i = 0; i < math.min(unitPanel.Length, count); i++)
        {

            int idx = i;
            GameObject button = BattlePullingManager.InstantiatePulling(unitPanelButton, selectPanel.transform);
            button.gameObject.SetActive(true);
            button.GetComponent<RectTransform>().anchoredPosition = unitPanel[i].GetComponent<RectTransform>().anchoredPosition;
            button.transform.position = unitPanel[i].transform.position;
            button.GetComponent<RectTransform>().sizeDelta = unitPanel[i].GetComponent<RectTransform>().sizeDelta;
            button.GetComponent<RectTransform>().localScale = unitPanel[i].GetComponent<RectTransform>().localScale;

            button.GetComponent<Button>().onClick.AddListener(() => OnClick(idx));
            SelectButtons.Add(button);
            if (onOff != null)
            {
                if (!onOff[i])
                {
                    button.GetComponent<Button>().interactable = false;
                    button.transform.GetChild(1).gameObject.SetActive(false);
                }
                else
                {
                    button.GetComponent<Button>().interactable = true;
                    button.transform.GetChild(1).gameObject.SetActive(true);
                }
            }
            else
            {
                button.GetComponent<Button>().interactable = true;
                button.transform.GetChild(1).gameObject.SetActive(true);
            }
        }
        
    }
    public void SelectUnitArtifact(int id, string title = "")
    {
        bool[] onOff = new bool[NemoStageStatGetter.GetNemoCount()];
        for (int i = 0; i < onOff.Length; i++)
        {
            bool max = NemoStageStatGetter.GetArtifactCount(i) < NemoStageStatGetter.GetArtifactMax(i);
            //GetArtifactList의 .id가 id와 같은게 있는지
            bool have = false;
            foreach(var artifact in NemoStageStatGetter.GetArtifactList(i))
            {
                if(artifact.id == id)
                {
                    have = true;
                    break;
                }
            }
            onOff[i] = max && !have;

        }
        //artifactRejectButton.gameObject.SetActive(true);
        SelectUnit(onOff);
        this.title.text = title;
    }
    public void SelectUnit(string title)
    {
        SelectUnit();
        this.title.text = title;
    }

    public void ClosePanel()
    {
        selectPanel.SetActive(false);
        //artifactRejectButton.gameObject.SetActive(false);
        for(int i = 1; i < selectPanel.transform.childCount; i++)
        {
            Destroy(selectPanel.transform.GetChild(i).gameObject);
        }
    }
    public void OnClick(int i)
    {
        if (selectFinish)
            return;

        ClosePanel();
        selectFinish = true;
        OnClickSubject.OnNext(i);
    }
}
