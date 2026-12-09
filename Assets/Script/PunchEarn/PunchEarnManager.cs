using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class PunchEarnManager : MonoBehaviour
{
    [SerializeField] private PunchEarnObject punchEarnObjectPrefab;
    [SerializeField] private PunchEarnMouse punchEarnMouse;
    private List<PunchEarnObject> punchEarnObjects = new List<PunchEarnObject>();
    
    private List<PunchEarnObject> activeEarnObjects = new List<PunchEarnObject>();

    private int punchCount = 20;
    public int PunchCount
    {
        get{ return punchCount; }
    }

    public ReactiveProperty<int> Gold = new ReactiveProperty<int>(0);

    public Subject<int> OnPunchCountChangedSubject = new Subject<int>();

    public void Start()
    {
        punchEarnMouse.OnHitEvent.Subscribe((_) =>
        {
            OnDiscountPunchCount();
        }).AddTo(punchEarnMouse.gameObject);

        Spawn(5);
        punchEarnMouse.SetPunchActive(punchCount > 0);
    }

    public void OnDiscountPunchCount()
    {
        punchCount--;
        OnPunchCountChangedSubject.OnNext(punchCount);
    }

    public void Spawn(int count)
    {
        int spawnedCount = 0;

        for(int i = 0; i < punchEarnObjects.Count; ++i)
        {
            if(punchEarnObjects[i].gameObject.activeSelf == false)
            {
                punchEarnObjects[i].transform.position = GetSpawnPoisition();
                punchEarnObjects[i].gameObject.SetActive(true);
                spawnedCount++;
                activeEarnObjects.Add(punchEarnObjects[i]);
                punchEarnObjects[i].SetMaxHp(Random.Range(1, 4));
            }
        }

        for(int i = spawnedCount; i < count; ++i)
        {
            PunchEarnObject punchEarnObject = Instantiate(punchEarnObjectPrefab);
            punchEarnObject.transform.position = GetSpawnPoisition();
            punchEarnObjects.Add(punchEarnObject);
            activeEarnObjects.Add(punchEarnObject);

            punchEarnObject.OnDieEvent.Subscribe((_) =>
            {
                Gold.Value = Gold.Value + Random.Range(100,200);
                activeEarnObjects.Remove(punchEarnObject);
                RespawnCheck();

            }).AddTo(punchEarnObject.gameObject);
            punchEarnObject.SetMaxHp(Random.Range(1, 4));
        }

    }

    private void RespawnCheck()
    {
        if(activeEarnObjects.Count == 0)
        {
            Spawn(5);
        }
    }

    public Vector3 GetSpawnPoisition()
    {
        Vector3 position = Vector3.zero;
        position.x = Random.Range(-4f, 4f);
        position.y = Random.Range(2, 4.5f);
        return position;
    }
}
