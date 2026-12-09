using System.Collections;
using System.Collections.Generic;
using FlowDot.Events;
using UnityEngine;

public class NemoGachaPopup : MonoBehaviour
{
    private GachaRatioInfoDatabase.GachaRatioInfo gachaRatioInfo;

    [SerializeField] private NemoIcon[] gachaResultIcon;

    public void StartGacha(GachaRatioInfoDatabase.GachaRatioInfo ratioInfo)
    {
        this.gachaRatioInfo = ratioInfo;
        StartCoroutine(StartGachaCoroutine());
    }

    public void StartGacha(int[] result)
    {
        StartCoroutine(StartGachaCoroutine(result));
    }

    private int[] GetGachaResult(int count)
    {
        int[] result = new int[count];

        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        
        for(int i = 0; i < count; ++i)
        {
            GachaRatioInfoDatabase.Rarity rarity = gachaRatioInfo.GetRandomRarity();

            NemoInfoDatabase.NemoInfoData[] nemoInfoDatas = nemoInfoDatabase.GetNemoByRarity(rarity);

            result[i] = nemoInfoDatas[Random.Range(0, nemoInfoDatas.Length)].id;
        }

        return result;
    }

    private IEnumerator StartGachaCoroutine(int[] gachaResult = null)
    {
        for(int i = 0; i < gachaResultIcon.Length; ++i)
        {
            gachaResultIcon[i].gameObject.SetActive(false);
        }
        yield return new WaitForSeconds(1f);

        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();

        if(gachaResult == null)
        {
            gachaResult = GetGachaResult(gachaResultIcon.Length);
        }

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        for(int i = 0; i < gachaResult.Length; ++i)
        {
            userNemoDB.GetNemo(gachaResult[i]);
        }

        
        for(int i = 0; i < gachaResultIcon.Length; ++i)
        {
            if(gachaResult.Length <= i)
            {
                gachaResultIcon[i].gameObject.SetActive(false);
                continue;
            }

            if(gachaResult[i] == 0)
            {
                gachaResultIcon[i].gameObject.SetActive(false);
                continue;
            }
            gachaResultIcon[i].gameObject.SetActive(true);
            gachaResultIcon[i].SetId(gachaResult[i]);
            yield return new WaitForSeconds(0.05f);
        }
    }    
}
