using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
public class StageRewardBlessing : MonoBehaviour, IStageReward,IStageRewardButton, IRewardTier
{
    [SerializeField] private BlessingObj[] blessingObjs;
    [SerializeField] private Button finishButton;
    [SerializeField] private GameObject DescObj;
    private Transform selectTransform;

    public Subject<int> onEndActSubject = new Subject<int>();
    [SerializeField] private StageReloadButton reloadButton;    
    public StageRewardUI stageRewardUI;
    [SerializeField] private GameObject background;

    public Subject<Unit> OnSummonLegend { get; } = new Subject<Unit>();
    public Subject<Unit> OnSummonSuperLegend { get; } = new Subject<Unit>();


    private Animator animator;
    private int selectPos;
    private int[] blessingId; 
    private int reloadCount = 5;

    private bool rewardFinish = false;

    public void Start()
    {
        AutoSystem.GetAutoIngameSystem()?.onAutoReturnSubject.Subscribe(data =>
        {
            if(data.type != AutoDataType.BLESSING)
            {
                return;
            }   
            OnClick(data.id);
            Close();
        }).AddTo(this);
    }
    public void ButtonInit()
    {
        finishButton.gameObject.SetActive(true);
        reloadButton.gameObject.SetActive(true);
        reloadButton.transform.localScale = Vector3.zero;
        finishButton.transform.localScale = Vector3.zero;
    }
    public void ButtonScaling()
    {
        reloadButton.transform.DOScale(Vector3.one, 0.33f).SetEase(Ease.OutBack);
        finishButton.transform.DOScale(Vector3.one, 0.33f).SetEase(Ease.OutBack);
    }
    public void ButtonClose()
    {
        finishButton.gameObject.SetActive(false);
        reloadButton.gameObject.SetActive(false);
    }
    public void InitBlessingObj(int i)
    {
        blessingObjs[i].transform.DOScale(Vector3.one*1f, 0.33f).SetEase(Ease.OutBack);
        // 애니메이션 이벤트는 0 ~ 2번 카드만 부른다. 4번째 카드(스팀 연구소)는 3번째와 같이 띄운다.
        if (i == 2) for (int k = 3; k < blessingObjs.Length; k++) if (blessingObjs[k].gameObject.activeSelf) blessingObjs[k].transform.DOScale(Vector3.one, 0.33f).SetEase(Ease.OutBack);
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
        animator.Play("BlessingReward", 0, 0);

        BlessingInfoDB blessingDB = DatabaseCenter.Get<BlessingInfoDB>();
        if (blessingDB.BlessingDic[id[0]].rarity == BlessingRarity.Legendary)
        {
            OnSummonLegend.OnNext(Unit.Default);
        }

        reloadButton.Init(stageRewardUI, "start_reload_blessing");
        SetBlessing(id);
        finishButton.interactable = false;

        SendAutoMessage();

        EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(105, Vector3.zero));
    }
    private void SendAutoMessage()
    {
        EventBroadcaster.Broadcast<AutoDataBlessing>(
            new AutoDataBlessing 
            {
                autoDataType = AutoDataType.BLESSING, 
                blessingIds = blessingId,
            });
    }
    public void SetBlessing(int[] id)
    {
        EnsureCards(id.Length);
        SteamMetrics.OfferReward("blessing", id);
        blessingId = id;
        DescObj.SetActive(true);
        for (int i = 0; i < blessingObjs.Length; i++)
        {
            if (i < id.Length)
            {
                blessingObjs[i].SetBlessing(id[i]);
                blessingObjs[i].gameObject.SetActive(true);
                blessingObjs[i].transform.localScale = Vector3.zero;
                int index = i;
                blessingObjs[i].GetComponent<Button>().onClick.AddListener(() => OnClick(index));
            }
            else
            {
                blessingObjs[i].gameObject.SetActive(false);
            }
        }
        finishButton.onClick.RemoveAllListeners();

    }

    // 스팀판 "여러 신 믿기": 카드가 모자라면 마지막 카드를 복제해 옆에 놓는다(docs/steam/PLAN.md 2-10).
    private void EnsureCards(int count)
    {
        if (count <= blessingObjs.Length) return;
        var list = new System.Collections.Generic.List<BlessingObj>(blessingObjs);
        var last = blessingObjs[blessingObjs.Length - 1];
        var prev = blessingObjs[blessingObjs.Length - 2];
        Vector3 step = last.transform.localPosition - prev.transform.localPosition;
        while (list.Count < count)
        {
            var copy = Instantiate(last, last.transform.parent);
            copy.transform.localPosition = list[list.Count - 1].transform.localPosition + step;
            list.Add(copy);
        }
        // 넓어진 줄을 가운데로
        Vector3 shift = -step * (list.Count - blessingObjs.Length) / 2f;
        foreach (var b in list) b.transform.localPosition += shift;
        blessingObjs = list.ToArray();
    }

    public void OnClick(int id)
    {
        selectPos = blessingId[id];
        finishButton.interactable = true;
        if(selectTransform != null)
        {
            selectTransform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
        }
        selectTransform = blessingObjs[id].transform;
        blessingObjs[id].transform.DOScale(Vector3.one*1.3f, 0.2f).SetEase(Ease.OutBack);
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
        DescObj.SetActive(false);
        SteamMetrics.PickReward(selectPos);
        StageBinder.stageBlessingController.UseBlessing(selectPos);
        for (int i = 0; i < blessingObjs.Length; i++)
        {
            blessingObjs[i].GetComponent<Button>().onClick.RemoveAllListeners();
            blessingObjs[i].gameObject.SetActive(false);
        }
        background.SetActive(false);
        onEndActSubject.OnNext(0);
    }
}