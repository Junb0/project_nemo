using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Numerics;
using BigNumber;

public class ItemIconUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private Image icon;
    public Image Icon
    {
        get{ return icon; }
    }
    [SerializeField] private Image nemoIconImage;

    private int _id;
    public int Id
    {
        get{ return _id; }
    }

    private BigInteger _amount;
    public BigInteger Amount
    {
        get{ return _amount; }
    }

    [Header("NULLABLE")]
    [SerializeField] private Image background;
    [SerializeField] private TextMeshProUGUI countText;
    public TextMeshProUGUI CountText
    {
        get { return countText; }
    }

    [SerializeField] private Sprite[] itemBackgroundSprites;

    public void SetActiveCountText(bool isActive)
    {
        if(countText != null)
        {
            countText.enabled = (isActive);
        }
    }

    public void SetText(string text)
    {
        if(countText != null)
        {
            countText.text = text;
        }
    }

    public void SetItem(ItemArgs itemArgs)
    {
        if(itemArgs == null)
        {
            SetItem(0, 0);
            return;
        }
        SetItem(itemArgs.id, itemArgs.value);
    }

    public void SetItem(int id, BigInteger amount)
    {
        _id = id;
        _amount = amount;

        if (id <= 0) return;

        if (icon != null)
            icon.gameObject.SetActive(true);
        if(nemoIconImage != null)
            nemoIconImage.gameObject.SetActive(false);
        if(countText != null)
        {
            countText.gameObject.SetActive(true);
        }

        if(id >= 1000 && id < 2000)
        {
            if(icon!=null)
                icon.gameObject.SetActive(false);
            if(nemoIconImage != null)
                nemoIconImage.gameObject.SetActive(true);
            nemoIcon.SetId(id);
            if(countText != null)
            {
                countText.gameObject.SetActive(false);
            }
            return;
        }
        
        string iconKey = GetKey(id);

        if (icon != null)
        {
            icon.sprite = iconKey != null ? ItemResourceLoader.GetSprite(iconKey) : null;
            icon.color = icon.sprite == null ? Color.clear : Color.white;
        }

        if (countText != null)
            {
                if (Id > 5000 || Id == 64 || Id == 65) 
                {
                    countText.text = "Lv." + amount.ToString();
                }
                else
                {
                    // countText.text = amount.ToString();
                    countText.text = BigIntegerManager.GetUnit(amount);
                }
            }
        SetBackground();
    }

    public void SetBackground()
    {
        if(background == null)
        {
            return;
        }

        if(Id > 5000)
        {
            SetGradeBackground();
            return;
        }

        ItemInfoDatabase itemInfoDatabase = DatabaseCenter.Get<ItemInfoDatabase>();
        ItemInfoDatabase.ItemData itemData = itemInfoDatabase.GetItemData(_id);

        int targetIndex = itemData.rarity - 1;
        if(targetIndex < 0 || targetIndex >= itemBackgroundSprites.Length)
        {
            targetIndex = 0;
        }
        background.sprite = itemBackgroundSprites[targetIndex];
    }
    public void SetGradeBackground()
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData infoData = equipmentInfoDatabase.GetEquipmentInfo(_id);


        background.sprite = AddressableLoader.GetSprite($"Equipment/Grade_{infoData.grade}");
    }

    private string GetBackgroundKey(int id)
    {
        return "";
    }

    public void SetIconSprte(Sprite sprite)
    {

        if (icon == null) return;
        icon.sprite = sprite;
        icon.color = icon.sprite == null ? Color.clear : Color.white;
    }

    public static Sprite GetSprite(int id)
    {
        return ItemResourceLoader.GetSprite(GetKey(id));
    }

    private static string GetKey(int id)
    {
        if(id >= 5000)
        {
            EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
            EquipmentInfoDatabase.EquipmentInfoData infoData = equipmentInfoDatabase.GetEquipmentInfo(id);

            return infoData.image;
        }

        if(id < 100)
        {
            return "Item/" + id;
        }
        
        if(id > 1000 && id < 2000)
        {
            return DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(id).image;
        }
        else
        {
            return "Item/" + id;
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        // ItemInfoText.Instance.Show(this);
    }
}
