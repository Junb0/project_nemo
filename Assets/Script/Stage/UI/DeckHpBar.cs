using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;

public class DeckHpBar : MonoBehaviour, Iinit
{
    [SerializeField] private NamoDeckCreate namoDeckCreate;

    [SerializeField] private Image hpImage;
    [SerializeField] private Image shieldImage;

    [SerializeField] private int index;

    private Namo targetNamo;

    public void AwakeInit()
    {
        namoDeckCreate.OnNamoDeckCreate.Subscribe(deck =>
        {
            Init();
        }).AddTo(this);

    }

    public void Init()
    {
        if(namoDeckCreate.CreatedNamoList.Count > index)
        {
            targetNamo = namoDeckCreate.CreatedNamoList[index];
        }
    }

    public void Update()
    {
        if(targetNamo != null)
        {
            float realMax = Mathf.Max(targetNamo.GetHp() + targetNamo.GetShield(), targetNamo.GetHpm());
            hpImage.fillAmount = targetNamo.GetHp() / realMax;
            shieldImage.fillAmount = targetNamo.GetHp() / realMax + targetNamo.GetShield() / realMax;
            if(targetNamo.GetHp() <= 0 && !targetNamo.gameObject.activeSelf)
            {
                targetNamo = null;
            }
        }
    }
}
