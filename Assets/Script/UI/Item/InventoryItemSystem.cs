using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;

public class InventoryItemSystem : MonoBehaviour
{
    public enum ItemType
    {
        Useable = 1,
        Equipment = 2,
        Etc = 3
    }
    [SerializeField] private PopupAgent popupAgent;

    public void OnClickItem(InventoryItemIcon inventoryItemIcon)
    {
        OnClickItem(inventoryItemIcon.Id, inventoryItemIcon.ItemsData, inventoryItemIcon.ItemType);
    }

    public void OnClickItem(int id, ItemsData itemsData, ItemType itemType)
    {
        if(itemType == ItemType.Useable)
        {
            OpenUsePopup(id, itemsData, itemType);
        }
        else if(itemType == ItemType.Equipment)
        {
            OpenEquipmentPopup(id, itemsData, itemType);
        }
        else if(itemType == ItemType.Etc)
        {
            OpenEtcPopup(id, itemsData, itemType);
        }
    }

    public void OnClickEquipment(EquipmentData equipmentData)
    {
        // OpenEquipmentPopup(equipmentIcon.Id, equipmentIcon.EquipmentData, ItemType.Equipment);
        EquipmentInfoPopup equipmentInfoPopup = popupAgent.PushPopup("Popup/EquipmentInfo").GetComponent<EquipmentInfoPopup>();

        equipmentInfoPopup.SetEquipment(equipmentData);
    }

    public void OpenUsePopup(int id, ItemsData itemsData, ItemType itemType)
    {
        InventoryUsePopup inventoryUsePopup = popupAgent.PushPopup("Popup/InventoryItemUsePopup").GetComponent<InventoryUsePopup>(); 
        
        
        if(id == 1)
        {
            inventoryUsePopup.SetItem(id, itemsData, new StaminaItem(id, itemsData, 10));   
        }
        else if(id == 2)
        {
            inventoryUsePopup.SetItem(id, itemsData, new StaminaItem(id, itemsData, 30));   
        }
        else if(id == 3)
        {
            inventoryUsePopup.SetItem(id, itemsData, new StaminaItem(id, itemsData, 50));   
        }
        else if(id == 6)
        {
            inventoryUsePopup.SetItem(id, itemsData, new EpicNemoTicket()); 
        }
        else if(id == 26)
        {
            inventoryUsePopup.SetItem(id, itemsData, new GradeNemoSelectTicket(popupAgent));
        }
        else if(BoxItemFactory.IsBoxItem(id))
        {
            inventoryUsePopup.SetItem(id, itemsData, BoxItemFactory.CreateBoxItem(id, itemsData));
        }
        else
        {
            inventoryUsePopup.SetItem(id, itemsData, new DockItem(id, itemsData, true, (string err) => 
            {
                MessagePopup messagePopup = popupAgent.PushPopup("Popup/Message").GetComponent<MessagePopup>();
                messagePopup.SetMessage(err);
            }));
        }
    }

    public void OpenEquipmentPopup(int id, ItemsData itemsData, ItemType itemType)
    {
        // InventoryEquipmentPopup inventoryEquipmentPopup = popupAgent.PushPopup("Popup/InventoryEquipmentPopup").GetComponent<InventoryEquipmentPopup>();
        // inventoryEquipmentPopup.SetItem(id, itemsData);
    }

    public void OpenEtcPopup(int id, ItemsData itemsData, ItemType itemType)
    {
        InventoryItemInfo inventoryEtcPopup = popupAgent.PushPopup("Popup/ItemInfo").GetComponent<InventoryItemInfo>();
        inventoryEtcPopup.SetItem(id, itemsData);
    }
}

public interface IUseableItem
{
    KeyValuePair<int, ItemsData>[] Use(BigInteger count);
}

public interface IUseableDelayUseItem
{

}

public class StaminaItem : IUseableItem
{
    private ItemsData itemsData;
    private int id = 0;
    private int staminaCount = 0;
    public StaminaItem(int id, ItemsData itemsData, int staminaCount)
    {
        this.id = id;
        this.itemsData = itemsData;
        this.staminaCount = staminaCount;
    }

    public KeyValuePair<int, ItemsData>[] Use(BigInteger count)
    {
        KeyValuePair<int, ItemsData>[] reward = new KeyValuePair<int, ItemsData>[1];
        ItemsData itemsData = new ItemsData();
        itemsData.value = staminaCount * count;
        reward[0] = new KeyValuePair<int, ItemsData>(16, itemsData);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(reward);

        return reward;
    }
}
public class EpicNemoTicket : IUseableItem
{
    public EpicNemoTicket()
    {
    }

    public KeyValuePair<int, ItemsData>[] Use(BigInteger count)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData[] nemoInfoDatas = nemoInfoDatabase.GetNemoByRarity(GachaRatioInfoDatabase.Rarity.Epic);
        int[] nemoIds = nemoInfoDatas.Select(n => n.id).ToArray();

        List<ItemArgs> itemArgs = new List<ItemArgs>();

        for(int i = 0; i < count; ++i)
        {
            int randomIndex = Random.Range(0, nemoIds.Length);
            ItemArgs itemArg = new ItemArgs(nemoIds[randomIndex], 1);
            itemArgs.Add(itemArg);
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(itemArgs);

        List<KeyValuePair<int, ItemsData>> reward = new List<KeyValuePair<int, ItemsData>>();

        for(int i = 0; i < itemArgs.Count; ++i)
        {
            ItemsData itemsData = new ItemsData();
            itemsData.value = 1;
            reward.Add(new KeyValuePair<int, ItemsData>(itemArgs[i].id, itemsData));
        }
        

        return reward.ToArray();
    }
}

public class GradeNemoSelectTicket : IUseableItem, IUseableDelayUseItem
{
    private PopupAgent popupAgent;
    public GradeNemoSelectTicket(PopupAgent popupAgent)
    {
        this.popupAgent = popupAgent;
    }
    public KeyValuePair<int, ItemsData>[] Use(BigInteger count)
    {
        popupAgent.PushPopup("Popup/GradeSelect").GetComponent<NemoGradeSelectPopup>().Init(GachaRatioInfoDatabase.Rarity.Epic, (int)count, 26);
        return new KeyValuePair<int, ItemsData>[0];
    }
}

public class BoxItem : IUseableItem
{
    private ItemsData itemsData;
    private int id = 0;
    private List<ItemArgs> itemArgs = new List<ItemArgs>();
    private List<int> titleIds = new List<int>();
    public BoxItem(int id, ItemsData itemsData, List<ItemArgs> itemArgs, List<int> titleIds = null)
    {
        this.id = id;
        this.itemsData = itemsData;
        this.itemArgs = itemArgs;
        this.titleIds = titleIds;
    }

    public KeyValuePair<int, ItemsData>[] Use(BigInteger count)
    {
        List<ItemArgs> rewards = new List<ItemArgs>();
        for(int i = 0; i < itemArgs.Count; ++i)
        {
            ItemArgs itemArg = new ItemArgs(itemArgs[i].id, itemArgs[i].value * count);
            rewards.Add(itemArg);
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(rewards);

        List<KeyValuePair<int, ItemsData>> reward = new List<KeyValuePair<int, ItemsData>>();
        for(int i = 0; i < rewards.Count; ++i)
        {
            ItemsData itemsData = new ItemsData();
            itemsData.value = rewards[i].value;
            reward.Add(new KeyValuePair<int, ItemsData>(rewards[i].id, itemsData));
        }

        if(titleIds != null)
        {
            if(titleIds.Count > 0)
            {
                PlayerTitleDB titleDB = DatabaseCenter.Get<PlayerTitleDB>();
                
                for(int i = 0; i < titleIds.Count; ++i)
                {
                    titleDB.AddTitle(titleIds[i]);
                }
            }
        }
        return reward.ToArray();
    }
}

public class DockItem : IUseableItem
{
    private ItemsData itemsData;
    private int id = 0;
    private bool isAutoSave = true;
    private System.Action<string> onMaxAction = null;
    public DockItem(int id, ItemsData itemsData, bool isAutoSave = true, System.Action<string> onMaxAction = null)
    {
        this.id = id;
        this.itemsData = itemsData;
        this.isAutoSave = isAutoSave;
        this.onMaxAction = onMaxAction;
    }

    public KeyValuePair<int, ItemsData>[] Use(BigInteger count)
    {
        DockInfoDatabase dockInfoDatabase = DatabaseCenter.Get<DockInfoDatabase>();
        DockInfoDatabase.DockInfoData dockInfoData = dockInfoDatabase.GetDockInfoData(id);

        BigInteger maxEquipCount = dockInfoData.GetEquipCount() * count;
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        // int emptyCount = userEquipmentDB.GetEmptyCount();

        // if(emptyCount < maxEquipCount)
        // {
        //     string equipMaxErr = string.Format("장비칸이 최소{0}개 이상 필요합니다.", maxEquipCount);
        //     onMaxAction?.Invoke(equipMaxErr);
        //     return null;
        // }

        List<KeyValuePair<int, ItemsData>> reward = new List<KeyValuePair<int, ItemsData>>();
        Dictionary<int, int> savePeices = new Dictionary<int, int>();
        for(int i = 0; i < count; ++i)
        {
            KeyValuePair<int, ItemsData>[] randomReward = dockInfoData.GetRandomReward();
            for(int j = 0; j < randomReward.Length; ++j)
            {
                if(savePeices.ContainsKey(randomReward[j].Key) == false)
                {
                    savePeices.Add(randomReward[j].Key, 0);
                }
                // savePeices[randomReward[j].Key] += randomReward[j].Value.value;
                reward.Add(randomReward[j]);
            }
        }

        if(isAutoSave)
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.AddItem(savePeices);
        }
        EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.OpenBox, (int)count));
        return reward.ToArray();
    }
}

public interface IEquipmentItem
{
    EquipmentData GetEquip();
}

public interface IEtcItem
{
    ItemsData GetEtc();
}