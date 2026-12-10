
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public interface IStageReward
{
    public void Init(int[] id);
    public Subject<int> OnEndActSubject { get; }
}
public interface IStageRewardButton
{
    public void ButtonInit();
    public void ButtonScaling();
    public void ButtonClose();
}
public interface IRewardTier
{
    public Subject<Unit> OnSummonLegend { get; }
    public Subject<Unit> OnSummonSuperLegend { get; }
}
public class StageRewardArtifact : MonoBehaviour, IStageReward, IStageRewardButton,IRewardTier
{
    [SerializeField] private ArtifactPopupText[] artifactPopupText;
    [SerializeField] private GameObject descObj;
    private int selectIndex = -1;
    public Subject<int> onEndActSubject = new Subject<int>();
    [SerializeField] private StageReloadButton reloadButton;
    [SerializeField] private Button rejectButton;
    [SerializeField] private TMP_Text explainText;
    [SerializeField] private GameObject background;


    public Subject<Unit> OnSummonLegend { get; } = new Subject<Unit>();
    public Subject<Unit> OnSummonSuperLegend { get; } = new Subject<Unit>();

    private Animator animator;

    
    private int selectPos;
    private List<ArtifactIngameData> artifactId; 
    public StageRewardUI stageRewardUI;

    private Vector3[] basePositions;

    private bool rewardFinish = false;


    public void Start()
    {
        animator = GetComponent<Animator>();
        basePositions = new Vector3[artifactPopupText.Length];
        for (int i = 0; i < artifactPopupText.Length; i++)
        {
            basePositions[i] = artifactPopupText[i].transform.position;
        }

        rejectButton.onClick.AddListener(() =>
        {

            SteamMetrics.PickReward(0);
            NemoStageStatGetter.OnRejectArtifact.OnNext(UniRx.Unit.Default);
            StageSelectUnitUI.Instance.ClosePanel();
            Close();
        });

        AutoSystem.GetAutoIngameSystem()?.onAutoReturnSubject.Subscribe(data =>
        {
            if(data.type != AutoDataType.ARTIFACT)
            {
                return;
            }   
            OnClick(data.id);
        }).AddTo(this);
    }
    public void ButtonInit()
    {
        rejectButton.gameObject.SetActive(true);
        reloadButton.gameObject.SetActive(true);
        reloadButton.transform.localScale = Vector3.zero;
        rejectButton.transform.localScale = Vector3.zero;
    }
    public void ButtonScaling()
    {
        reloadButton.transform.DOScale(Vector3.one, 0.33f).SetEase(Ease.OutBack);
        rejectButton.transform.DOScale(Vector3.one, 0.33f).SetEase(Ease.OutBack);
    }
    public void ButtonClose()
    {
        rejectButton.gameObject.SetActive(false);
        reloadButton.gameObject.SetActive(false);
    }
    public void Init(int[] id)
    {
        id = SteamMission.Choices(id); // 스팀판 원정 등급 2: 선택지 하나 적게
        rewardFinish = false;
        if(animator == null)
        {
            animator = GetComponent<Animator>();
        }

        ButtonInit();
        animator.Play("ArtifactReward", 0, 0);

        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        if (artifactInfoDB.ArtifactDic[id[0]].grade == 3)
        {
            OnSummonLegend.OnNext(Unit.Default);
        }
        else if (artifactInfoDB.ArtifactDic[id[0]].grade == 4)
        {
            OnSummonSuperLegend.OnNext(Unit.Default);
        }

        

        explainText.text = SteamText.T("stage.StageRewardArtifact.1");

        reloadButton.Init(stageRewardUI, "start_reload_artifact");
        SetArtifact(id);

        SendAutoMessage();
        EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(105, Vector3.zero));

    }
    public void SetArtifact(int[] id)
    {
        SteamMetrics.OfferReward("artifact", id);
        if (selectIndex != -1)
        {
            artifactPopupText[selectIndex].transform.DOMove(basePositions[selectIndex], 0.5f).SetEase(Ease.OutBack);
            selectIndex = -1;
            StageSelectUnitUI.Instance.ClosePanel();
        }
        artifactId = new List<ArtifactIngameData>();
        descObj.SetActive(true);

        background.SetActive(true);


        //StageSelectUnitUI.Instance.SelectUnit(new bool[5] {false,false,false,false,false});

        for (int i = 0; i < artifactPopupText.Length; i++)
        {
            if (i < id.Length)
            {
                EnchantType enchantType = EnchantManager.GetEnchantData();
                 ArtifactInfoDB artifact = DatabaseCenter.Get<ArtifactInfoDB>();
                artifactPopupText[i].SetArtifact(artifact.ArtifactDic[id[i]], enchantType);
                artifactPopupText[i].gameObject.SetActive(true);
                artifactPopupText[i].ArtifactDescription.raycastTarget = false;
                //artifactPopupText[i].transform.position = new Vector3(artifactPopupText[i].transform.position.x, StartY, artifactPopupText[i].transform.position.z);
                int index = i;
                artifactPopupText[i].GetComponent<Button>().onClick.AddListener(() => OnClick(index));
                artifactId.Add(new ArtifactIngameData { id = id[i], enchantType = enchantType });
            }
            else
            {
                artifactPopupText[i].gameObject.SetActive(false);
            }
        }

    }
    private void SendAutoMessage()
    {
        int[] artifactId = new int[this.artifactId.Count];
        for(int i=0;i<this.artifactId.Count;i++)        {
            artifactId[i] = this.artifactId[i].id;
        }
        EventBroadcaster.Broadcast<AutoDataArtifact>(
            new AutoDataArtifact 
            {
                autoDataType = AutoDataType.ARTIFACT, 
                artifactIds = artifactId,
            });
    }
    public void OnClick(int id)
    {    
        if(rewardFinish)
        {
            return;
        }
        selectPos = id;

        explainText.text = SteamText.T("stage.StageRewardArtifact.2");

        StageSelectUnitUI.Instance.SelectUnitArtifact(artifactId[selectPos].id);
        StageSelectUnitUI.Instance.OnClickSubject.Subscribe(_ =>
        {
            SteamMetrics.PickReward(artifactId[selectPos].id, _);
            NemoStageStatGetter.AddArtifactTry(_, artifactId[selectPos].id, artifactId[selectPos].enchantType);
            Close();
        }).AddTo(this);

        if (selectIndex == id)
        {
            return;
        }
        if (selectIndex != -1)
        {
            artifactPopupText[selectIndex].ArtifactDescription.raycastTarget = false;
            artifactPopupText[selectIndex].transform.DOMove(basePositions[selectIndex], 0.5f).SetEase(Ease.OutBack);
        }
        selectIndex = id;
        artifactPopupText[selectIndex].ArtifactDescription.raycastTarget = true;
        artifactPopupText[id].transform.DOMove(basePositions[selectIndex] + Vector3.up * 100f, 0.5f).SetEase(Ease.OutBack);
    
        
        EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(15, Vector3.zero));
    }
    public Subject<int> OnEndActSubject => onEndActSubject;
    public void Close()
    {
        if(rewardFinish)
        {
            return;
        }
        rewardFinish = true;
        ButtonClose();
        descObj.SetActive(false);
        background.SetActive(false);
        for (int i = 0; i < artifactPopupText.Length; i++)
        {
            artifactPopupText[i].gameObject.SetActive(false);
        }
        if (selectIndex != -1)
        {
            
            artifactPopupText[selectIndex].transform.DOMove(basePositions[selectIndex], 0.5f).SetEase(Ease.OutBack);
            selectIndex = -1;
        }
        onEndActSubject.OnNext(0);
    }
}