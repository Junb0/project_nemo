using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class DealGraph : MonoBehaviour, Iinit
{
    [SerializeField] private DealGraphRow[] dealGraphRows;

    [SerializeField] private NamoDeckCreate namoDeckCreate;

    private Namo[] createdNamos;

    private bool isInit = false;



    public void AwakeInit()
    {
        namoDeckCreate.OnNamoDeckCreate.Subscribe(_ => 
        {
            createdNamos = namoDeckCreate.DeckNamoList.ToArray();
            isInit = true;
        });
    }
    public float GetAllDamage()
    {
        float damage = 0;
        for(int i = 0; i < createdNamos.Length; ++i)
        {
            damage += createdNamos[i].GetDamageScore();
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

        List<float> damageList = new List<float>();

        for(int i = 0; i < createdNamos.Length; ++i)
        {
            damageList.Add(createdNamos[i].GetDamageScore());
            maxDeal = Mathf.Max(maxDeal,createdNamos[i].GetDamageScore());
        }

        for(int i = 0; i < dealGraphRows.Length; ++i)
        {
            if(i >= createdNamos.Length)
            {
                break;
            }
            dealGraphRows[i].SetDeal(createdNamos[i].GetDamageScore(), maxDeal);
            int rank = 1;
            for(int j = 0; j < damageList.Count; ++j)
            {
                if(damageList[j] > createdNamos[i].GetDamageScore())
                {
                    rank++;
                }
            }
            dealGraphRows[i].SetRank(rank);
        }
    }

    public void SetNemos(Namo[] namos, int[] ids)
    {
        createdNamos = namos;
        for(int i = 0; i < dealGraphRows.Length; ++i)
        {
            if(i < namos.Length)
            {
                dealGraphRows[i].gameObject.SetActive(true);
            }
            else
            {
                dealGraphRows[i].gameObject.SetActive(false);
                continue;
            }
            dealGraphRows[i].SetNemo(ids[i]);
        }
    }
}
