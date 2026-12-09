using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class DealGraphOne : MonoBehaviour, Iinit
{
    [SerializeField] private DealGraphRow dealGraphRow;
    private NamoDeckCreate namoDeckCreate;

    private Namo createdNamo;
    [SerializeField] private int index;

    private bool isInit = false;

    public void AwakeInit()
    {
        namoDeckCreate = StageBinder.namoDeckCreate;
        namoDeckCreate.OnNamoDeckCreate.Subscribe(_ => 
        {
            createdNamo = namoDeckCreate.DeckNamoList[index];
            isInit = true;
        });
    }
    public float GetAllDamage()
    {
        float damage = 0;
        if(createdNamo != null)
        {
            damage += createdNamo.GetDamageScore();
        }
        return damage;
    }

    public void Update()
    {
        if(!isInit)
        {
            return;
        }

        float maxDeal = 0;

        if(createdNamo != null)
        {
            maxDeal = createdNamo.GetDamageScore();
        }

        if(createdNamo != null)
        {
            dealGraphRow.SetDeal(createdNamo.GetDamageScore(), maxDeal);
            dealGraphRow.SetRank(1);
        }
    }
}
