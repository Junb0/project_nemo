using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class NemoGachaRateButton : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private int id = 1;
    public void OnClick()
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        GachaRatioInfoDatabase gachaRatioInfoDatabase = DatabaseCenter.Get<GachaRatioInfoDatabase>();
        GachaRatioInfoDatabase.GachaRatioInfo info = gachaRatioInfoDatabase.GetGachaRatioInfo(id);

        float normal = info.normal / (info.normal + info.rare + info.epic + info.unique);
        float rare = info.rare / (info.normal + info.rare + info.epic + info.unique);
        float epic = (info.pickupStar == 3 ? (info.epic - info.pickupRatio) : info.epic) / (info.normal + info.rare + info.epic + info.unique);
        float unique = (info.pickupStar == 4 ? (info.unique - info.pickupRatio) : info.unique) / (info.normal + info.rare + info.epic + info.unique);
        float pickup = info.pickupRatio / (info.normal + info.rare + info.epic + info.unique);

        var normalNemos = nemoInfoDatabase.GetNemoByRarity(GachaRatioInfoDatabase.Rarity.Normal);
        var rareNemos = nemoInfoDatabase.GetNemoByRarity(GachaRatioInfoDatabase.Rarity.Rare);
        var epicNemos = nemoInfoDatabase.GetNemoByRarity(GachaRatioInfoDatabase.Rarity.Epic);
        var uniqueNemos = nemoInfoDatabase.GetNemoByRarity(GachaRatioInfoDatabase.Rarity.Unique);

        List<int> removeList = info.removeList;

        normalNemos = System.Array.FindAll(normalNemos, nemo => !removeList.Contains(nemo.id));
        rareNemos = System.Array.FindAll(rareNemos, nemo => !removeList.Contains(nemo.id));
        epicNemos = System.Array.FindAll(epicNemos, nemo => !removeList.Contains(nemo.id));
        uniqueNemos = System.Array.FindAll(uniqueNemos, nemo => !removeList.Contains(nemo.id));

        List<GachaRateElement.ItemRate> itemRates = new List<GachaRateElement.ItemRate>();

        foreach (var nemo in normalNemos)
        {
            itemRates.Add(new GachaRateElement.ItemRate
            {
                id = nemo.id,
                name = nemo.name,
                rate = normal / normalNemos.Length
            });
        }

        foreach (var nemo in rareNemos)
        {
            itemRates.Add(new GachaRateElement.ItemRate
            {
                id = nemo.id,
                name = nemo.name,
                rate = rare / rareNemos.Length
            });
        }


        foreach (var nemo in epicNemos)
        {
            if(info.pickupList.Contains(nemo.id))
            {
                itemRates.Add(new GachaRateElement.ItemRate
                {
                    id = nemo.id,
                    name = nemo.name,
                    rate = pickup / info.pickupList.Count
                });
            }
            else
            {
                itemRates.Add(new GachaRateElement.ItemRate
                {
                    id = nemo.id,
                    name = nemo.name,
                    rate = epic / epicNemos.Length
                });
            }
        }

        foreach (var nemo in uniqueNemos)
        {
            if(info.pickupList.Contains(nemo.id))
            {
                itemRates.Add(new GachaRateElement.ItemRate
                {
                    id = nemo.id,
                    name = nemo.name,
                    rate = pickup / info.pickupList.Count
                });
            }
            else
            {
                itemRates.Add(new GachaRateElement.ItemRate
                {
                    id = nemo.id,
                    name = nemo.name,
                    rate = unique / uniqueNemos.Length
                });
            }
        }

        GachaRatePopup popup = popupAgent.PushPopup("Popup/GachaRate").GetComponent<GachaRatePopup>();
        popup.SetData(itemRates);
    }
}
