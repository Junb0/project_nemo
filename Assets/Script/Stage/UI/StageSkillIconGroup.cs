using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class StageSkillIconGroup : MonoBehaviour, Iinit
{
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private StageSkillIcon[] skillIcons;
    [SerializeField] private NamoDeckCreate namoDeckCreate;
    private Namo targetNamo;
    [SerializeField] private int index = 0;

    public void AwakeInit()
    {
        namoDeckCreate.OnNamoDeckCreate.Subscribe((_) =>
        {
            if(namoDeckCreate.DeckNamoList.Count > index)
            {
                gameObject.SetActive(true);
                SetNamo(namoDeckCreate.DeckNamoList[index]);
            }
            else
            {
                gameObject.SetActive(false);
            }
        });
    }

    public void SetNamo(Namo namo)
    {
        targetNamo = namo;

        if(targetNamo == null)
        {
            gameObject.SetActive(false);
        }

        int key = namoDeckCreate.NamoKeyDic[namo];
        nemoIcon.SetId(key);

        for(int i = 0; i < skillIcons.Length; i++)
        {
            skillIcons[i].SetNamo(namo, key, i);
        }
    }
}
