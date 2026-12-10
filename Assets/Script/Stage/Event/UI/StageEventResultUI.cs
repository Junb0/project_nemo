using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;
public class StageEventResultUI : MonoBehaviour
{
    private StageEventObjUI stageEventObjUI;
    [SerializeField] private TMP_Text resultTitleText;
    [SerializeField] private TMP_Text descText;
    [SerializeField] private Image resultImage;
    [SerializeField] private Button closeButton;

    [SerializeField] private GameObject succIcon;
    [SerializeField] private GameObject failIcon;

    [SerializeField] private StageEventResultDetailUI resultDetailUI;
    

    [SerializeField] private GameObject resultSelectArtifactObj;
    [SerializeField] private Button rejectArtifactButton;
    [SerializeField] private ArtifactIconButton artifactIconButton;
    [SerializeField] private ArtifactImageIcon artifactImageIcon;
    private List<ArtifactIngameData> artifactId;
    public void Init(string result, string desc, bool isSuccess, Sprite spr = null, List<IResultObj> resultList = null, bool isAutoNext = true)
    {
        SteamMetrics.EventResult(resultList);
        artifactId = new List<ArtifactIngameData>();
        resultDetailUI.gameObject.SetActive(true);
        closeButton.gameObject.SetActive(true);
        resultSelectArtifactObj.SetActive(false);
        if (resultList != null)
        {
            resultDetailUI.Init(resultList);
        }
        else
        {
            resultDetailUI.Init();
        }

        resultTitleText.text = result;
        descText.text = desc;
        if (spr != null)
            resultImage.sprite = spr;

        succIcon.SetActive(isSuccess);
        failIcon.SetActive(!isSuccess);
        bool isArtifact = false;

        if (resultList != null)
        {
            foreach (var obj in resultList)
            {
                if (obj is StageResultArtifact.ArtifactData)
                {
                    isArtifact = true;
                    int id = ((StageResultArtifact.ArtifactData)obj).id;
                    if(id == -1)
                    {
                        id = -((StageResultArtifact.ArtifactData)obj).grade;
                    }
                    artifactId.Add(new ArtifactIngameData { id = id, enchantType = ((StageResultArtifact.ArtifactData)obj).enchantType });
                }
            }
        }
        if (isArtifact)
        {
            closeButton.transform.GetChild(0).GetComponent<TMP_Text>().text = SteamText.T("stage.StageEventResultUI.1");
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() =>
            {
                SelectArtifact(0);
                closeButton.onClick.RemoveAllListeners();
            });
        }
        else
        {
            closeButton.transform.GetChild(0).GetComponent<TMP_Text>().text = SteamText.T("stage.StageEventResultUI.2");
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() =>
            {
                stageEventObjUI.EndEvent();
                closeButton.onClick.RemoveAllListeners();
            });
        }
        if(isAutoNext)
        {
            EventBroadcaster.Broadcast<AutoDataEventEnd>(
            new AutoDataEventEnd
            {
                autoDataType = AutoDataType.EVENT_END
            });
        }
    }
    public void SelectArtifact(int index)
    {
        if(artifactId[index].id >= 0)
        {
            resultSelectArtifactObj.SetActive(true);
            closeButton.gameObject.SetActive(false);
            resultDetailUI.gameObject.SetActive(false);
            artifactIconButton.SetId(artifactId[index].id, artifactId[index].enchantType);
            artifactImageIcon.SetId(artifactId[index].id, artifactId[index].enchantType);



            StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;
            stageSelectUnitUI.SelectUnitArtifact(artifactId[index].id);
            stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
            {
                NemoStageStatGetter.AddArtifactTry(_, artifactId[index].id, artifactId[index].enchantType);
                if(index < artifactId.Count - 1)
                {
                    SelectArtifact(index + 1);
                }
                else
                {
                    stageEventObjUI.EndEvent();
                }
            });
            rejectArtifactButton.onClick.RemoveAllListeners();
            rejectArtifactButton.onClick.AddListener(() =>
            {
                NemoStageStatGetter.OnRejectArtifact.OnNext(UniRx.Unit.Default);
                if (index < artifactId.Count - 1)
                {
                    SelectArtifact(index + 1);
                }
                else
                {
                    stageEventObjUI.EndEvent();
                    stageSelectUnitUI.ClosePanel();
                }
            });

            EventBroadcaster.Broadcast<AutoDataEventArtifact>(
            new AutoDataEventArtifact
            {
                autoDataType = AutoDataType.EVENT_ARTIFACT,
                artifactIds = new int[] { artifactId[index].id}
            });
            }
        else
        {
            int grade = 0;
            if(-artifactId[index].id == 3)
            {
                grade = 4;
            }
            else if(-artifactId[index].id == 4)
            {
                grade = 101;
            }
             else
            {
                grade = 3;
            }
            StageBinder.stageRewardUI.Init(StageRewardList.CreateEvent(new StageEventData()
            {
                id = grade,
            }));
            
            StageBinder.stageRewardArtifact.OnEndActSubject.Take(1).Subscribe(_ =>
            {
                if (index < artifactId.Count - 1)
                {
                    SelectArtifact(index + 1);
                }
                else
                {
                    stageEventObjUI.EndEvent();
                }
            }).AddTo(this);
        }
            
    }
    public void Awake()
    {
        stageEventObjUI = transform.GetComponentInParent<StageEventObjUI>();
        AutoSystem.GetAutoIngameSystem().onAutoReturnSubject.Subscribe(data =>
        {
            if(data.type == AutoDataType.EVENT_END)
            {
                closeButton.onClick.Invoke();
            }
        }).AddTo(this);
    }


}
