using UnityEngine;
using TMPro;

public class SpringPicnicGuaidItem : MonoBehaviour
{
    [SerializeField] private ItemIconUI item;
    [SerializeField] private TextMeshProUGUI ratioText;

    public void SetData(ItemArgs itemArgs, float ratio)
    {
        item.SetItem(itemArgs);
        ratioText.text = $"{ratio}%";
    }    
}
