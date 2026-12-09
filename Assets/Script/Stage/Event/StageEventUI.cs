using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using UnityEngine.Events;
public class StageEventUI : MonoBehaviour
{
    public StageEventSystem stageEventSystem;
    public StageEventObjUI stageEventObjUI;
    

    private StageEvent stageEvent;
    public void Awake()
    {
        stageEventSystem.OnStartWaveSubject.Subscribe(_ =>
        {
            Init(_ as StageNormalEvent);
        });
    }
    public void Init(StageNormalEvent stageEvent)
    {
        if(stageEventObjUI != null)
        {
            stageEventObjUI.EndForceEvent();
            Destroy(stageEventObjUI.gameObject);
            stageEventObjUI = null;
        }
        GameObject t = AddressableLoader.Load<GameObject>("Event/UI/"+stageEvent.id.ToString());
        GameObject G = GameObject.Instantiate(t, transform);
        G.transform.SetSiblingIndex(0);
        stageEventObjUI = G.GetComponent<StageEventObjUI>();
        stageEventObjUI.stageEvent = stageEvent;
        stageEventObjUI.onEndActSubject.Take(1).Subscribe(_ =>
        {
            stageEventSystem.onEndActSubject.OnNext(0);
            stageEventObjUI = null;
            Destroy(G);
        });
    }
}
