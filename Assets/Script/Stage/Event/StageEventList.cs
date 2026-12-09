using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;


enum StageEventID
{
    SacrificeObj = 1,
    EventDevilTradeObj = 2,
    ChallengeFighter = 3,
}
public class StageEventList
{
    //use factory pattern
    public static StageEvent CreateEvent(StageEventData data)
    {
        StageEventID stageEventID = (StageEventID)data.id;
        return new EventTemp(data);

    }
}
public class EventTemp : StageNormalEvent
{
    public EventTemp(StageEventData data) : base(data) { }
    public override void Init()
    {
    }



}
public class EventDevilTradeObj : StageNormalEvent
{
    public EventDevilTradeObj(StageEventData data) : base(data) { }
    private int artifactId;
    public override void Init()
    {
    }

}
public class EventChallengeFighterObj : StageNormalEvent
{
    public EventChallengeFighterObj(StageEventData data) : base(data) { }

    private System.IDisposable disposable;

    /*
            selectIndex = 0;
        BossWave bossWave = new BossWave();
        bossWave.bossID = 1001;
        StageBinder.stageActSystem.StartEventWave(bossWave, StageBinder.stageEventSystem.waveIndex);
        StageEventSelectUI.Instance.gameObject.SetActive(false);
        disposable = StageBinder.stageActSystem.onEndEventSubject.Subscribe(_ =>
        {
            EventResultSetUI();  
        });
        */
    public override void Init()
    {
    }
}