using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;

public class BlessingImageIcon : MonoBehaviour
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image artifactImage;

    public void SetId(int id)
    {
        BlessingInfoDB blessingInfoDB = DatabaseCenter.Get<BlessingInfoDB>();
        BlessingInfoDB.Blessing blessing = blessingInfoDB.BlessingDic[id];
        int grade = 1;
        if (blessing.rarity == BlessingRarity.Legendary)
            grade = 3;
        else if (blessing.rarity == BlessingRarity.Epic)
            grade = 2;
        else if (blessing.rarity == BlessingRarity.Common)
            grade = 0;
        backgroundImage.sprite  = AddressableLoader.GetSprite("Equipment/Grade_" + grade);
        artifactImage.sprite = AddressableLoader.GetSprite("Blessing/Sprite" + id);
    }
}
//Equipment/Grade_4