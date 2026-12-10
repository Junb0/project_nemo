using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using System;

public enum EventState
{
    Starting,
    ChoiceDisplaying,
    Processing,
    ResultDisplaying
}
public struct StageEventResult
{
    public int id;
    public bool isSuccess;
}

public interface ISelectUI
{
    public Button GetMainButton();
}
public abstract class StageEventObjUI : MonoBehaviour, IAutoObject, ISelectUI
{
    public StageEvent stageEvent;

    //공통부분
    protected GameObject eventSelectObj;
    protected StageEventResultUI eventResultObj;
    protected StageEventStartUI eventStartObj;
    protected StageEventPrograssUI eventProgressObj;

    protected StageEventResult result;

    protected EventState eventState = EventState.Starting;


    public Subject<Unit> onEndActSubject = new Subject<Unit>();

    public abstract void SelectUI();
    public abstract void ResultUI();

    public bool IsChoosing => eventState == EventState.ChoiceDisplaying;

    private bool isEnd = false;
    private bool isAutoTry = false;

    public virtual void TryAuto()
    {

        GetMainButton().onClick.Invoke();
        AutoTrigger();
    }

    public virtual void AutoTrigger()
    {
    }

    public abstract Button GetMainButton();

    /// <summary>
    /// 확률 선택지. 누르면 result.id를 정하고, (0~99 난수 &lt; 성공 확률 + 이벤트 성공률 보너스)로 성공 여부를 굴린 뒤 진행 화면으로 간다.
    /// 난수는 버튼을 누를 때 StageSeedSystem으로 한 번 굴린다.
    /// </summary>
    protected void BindChanceChoice(Button button, int resultId, int chance)
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            result.id = resultId;
            result.isSuccess = StageSeedSystem.RandomInt(0, 100) < GetEventChance(chance);
            ShowEventProgressUI();
        });
    }

    /// <summary>항상 성공하는 선택지. 난수를 굴리지 않는다.</summary>
    protected void BindSureChoice(Button button, int resultId)
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            result.id = resultId;
            result.isSuccess = true;
            ShowEventProgressUI();
        });
    }

    protected int GetEventChance(int value)
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float addValue = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.EventSuccessRate).value1;
        int currentValue = value + (int)addValue;
        if (value < 100) currentValue = Mathf.Max(0, currentValue - SteamMission.EventPenalty); // 스팀판 원정 등급 7
        if (currentValue > 100) currentValue = 100;
        return currentValue;
    }
    void Start()
    {
        isEnd = false;
        isAutoTry = false;
        AutoSystem.GetAutoIngameSystem().onAutoReturnSubject.Subscribe(_ =>
        {
            if(eventState == EventState.ChoiceDisplaying && _.type == AutoDataType.EVENT && !isAutoTry)
            {
                isAutoTry = true;
                TryAuto();
            }
        }).AddTo(this);
        eventStartObj = transform.Find("EventStart").gameObject.GetComponent<StageEventStartUI>();
        eventProgressObj = transform.Find("EventProgress").gameObject.GetComponent<StageEventPrograssUI>();
        eventSelectObj = transform.Find("EventSelect").gameObject;
        eventResultObj = transform.Find("EventResult").gameObject.GetComponent<StageEventResultUI>();
        HideUI();
        ShowEventStartUI();

    }
    public void HideUI()
    {
        eventSelectObj.SetActive(false);
        eventResultObj.gameObject.SetActive(false);
        eventStartObj.gameObject.SetActive(false);
        eventProgressObj.gameObject.SetActive(false);
    }
    public virtual void ShowEventStartUI()
    {
        HideUI();
        eventStartObj.Init(ShowEventSelectUI);
    }
    public virtual void ShowEventSelectUI()
    {
        eventState = EventState.ChoiceDisplaying;
        SteamMetrics.BeginEvent();
        HideUI();
        eventSelectObj.SetActive(true);
        SelectUI();
        EventBroadcaster.Broadcast<AutoDataEvent>(new AutoDataEvent()
        {
            autoDataType = AutoDataType.EVENT
        });
    }
    public virtual void ShowEventProgressUI()
    {
        eventState = EventState.Processing;
        HideUI();
        eventProgressObj.Init(ShowEventResultUI, result.isSuccess);
    }
    public virtual void ShowEventProgressUISkip()
    {
        eventState = EventState.Processing;
        HideUI();
        eventProgressObj.Init(ShowEventResultUI, result.isSuccess, true);
    }
    public void ShowEventResultUI()
    {
        eventState = EventState.ResultDisplaying;
        HideUI();
        eventResultObj.gameObject.SetActive(true);
        ResultUI();
    }
    public virtual void EndEvent()
    {
        HideUI();
        if (isEnd) return;
        SteamMetrics.EndEvent(stageEvent, result);
        if (result.isSuccess) SteamEnding.OnEventSuccess();
        onEndActSubject.OnNext(Unit.Default);
        isEnd = true;
    }
    public void EndForceEvent()
    {
        isEnd = true;
        HideUI();
        //if (isEnd) return;
    }
}
