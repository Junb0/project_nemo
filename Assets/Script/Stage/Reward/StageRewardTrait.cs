using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
public class StageRewardTrait : MonoBehaviour, IStageReward
{
    [SerializeField] private TraitObj[] traitObjs;
    [SerializeField] private Button finishButton;
    [SerializeField] private GameObject DescObj;
    public StageRewardUI stageRewardUI;
    [SerializeField] private StageReloadButton reloadButton;
    public Subject<int> onEndActSubject = new Subject<int>();
    [SerializeField] private GameObject background;

    private bool rewardFinish = false;

    private Transform selectTransform;
    private Animator animator;

    private int selectPos;
    private int[] traitId;
    private int reloadCount = 5; 

    public void Start()
    {
        animator = GetComponent<Animator>();
        AutoSystem.GetAutoIngameSystem()?.onAutoReturnSubject.Subscribe(data =>
        {
            if(data.type != AutoDataType.TRAIT)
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
    public void Init(int[] id)
    {
        id = SteamMission.Choices(id); // 스팀판 원정 등급 2: 선택지 하나 적게
        rewardFinish = false;
        if(animator == null)
        {
            animator = GetComponent<Animator>();
        }

        animator.Play("TraitReward", 0, 0);
        reloadButton.Init(stageRewardUI, "start_reload_trait");
        SetTrait(id);

        foreach (var traitObj in traitObjs)
        {
            traitObj.transform.localScale = Vector3.zero;
        }
        finishButton.interactable = false;

        if(id.Length == 0)
        {
            finishButton.interactable = true;
        }
        
        ButtonInit();
        SendAutoMessage();
        EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(105, Vector3.zero));
    }
    private void SendAutoMessage()
    {
        EventBroadcaster.Broadcast<AutoDataTrait>(new AutoDataTrait { autoDataType = AutoDataType.TRAIT });
    }
    public void InitTraitObj(int i)
    {
        traitObjs[i].transform.DOScale(Vector3.one*1f, 0.33f).SetEase(Ease.OutBack);
    }
    public void SetTrait(int[] id)
    {
        SteamMetrics.OfferReward("trait", id);
        traitId = id;



        DescObj.SetActive(true);

        for (int i = 0; i < traitObjs.Length; i++)
        {
            if (i < id.Length)
            {
                traitObjs[i].SetTrait(StageBinder.stageTraitController.StageTraits[id[i]]);
                traitObjs[i].gameObject.SetActive(true);
                int index = i;
                traitObjs[i].GetComponent<Button>().onClick.AddListener(() => OnClick(index));
            }
            else
            {
                traitObjs[i].gameObject.SetActive(false);
            }
        }
        background.SetActive(true);
    }

    public void OnClick(int id)
    {
        selectPos = traitId[id];
        finishButton.interactable = true;
        if(selectTransform != null)//이전 클릭 버튼 정상화
        {
            selectTransform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
        }
        traitObjs[id].transform.DOScale(Vector3.one*1.3f, 0.2f).SetEase(Ease.OutBack);
        selectTransform = traitObjs[id].transform;
        EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(15, Vector3.zero));
    }
    public Subject<int> OnEndActSubject => onEndActSubject;
    public void Close()
    {
        if(rewardFinish)
        {
            return;
        }
        SteamMetrics.PickReward(selectPos);
        StageBinder.stageTraitController.LevelUp(selectPos);
        DescObj.SetActive(false);
        for (int i = 0; i < traitObjs.Length; i++)
        {
            traitObjs[i].GetComponent<Button>().onClick.RemoveAllListeners();
            traitObjs[i].gameObject.SetActive(false);
        }
        ButtonClose();
        background.SetActive(false);
        onEndActSubject.OnNext(0);
        rewardFinish = true;
    }
}