using TMPro;
using UnityEngine;

public class GardenGachaInfoPopupElement : MonoBehaviour
{
    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private TextMeshProUGUI ratioText;

    public void SetGachaInfo(GardenGachaInfoDatabase.GardenGachaInfo info)
    {
        itemIconUI.SetItem(new ItemArgs(info.item_id, info.item_amount));
        ratioText.text = $"{info.ratio}%";
    }
}
