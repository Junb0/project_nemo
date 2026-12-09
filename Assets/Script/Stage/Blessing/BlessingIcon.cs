using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class BlessingIcon : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Image background;

    public void SetIcon(int id)
    {
        if (id == -1)
        {
            icon.sprite = null;
            background.sprite = null;
            return;
        }
        BlessingInfoDB blessingInfoDB = DatabaseCenter.Get<BlessingInfoDB>();
        BlessingInfoDB.Blessing blessing = blessingInfoDB.BlessingDic[id];
        icon.sprite = AddressableLoader.GetSprite("Blessing/Sprite" + id);
        int rarity = (int)blessing.rarity;
        if (rarity < 2) rarity--;
        if(background != null)
        background.sprite = AddressableLoader.GetSprite("Equipment/Grade_" + rarity);
    }
}   