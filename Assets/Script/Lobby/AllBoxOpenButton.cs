using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UniRx;
using DG.Tweening;
using System.Numerics;

public class AllBoxOpenButton : MonoBehaviour
{
    [SerializeField] private int[] boxIds;
    [SerializeField] private ItemIconUI boxIconPrefab;
    [SerializeField] private PopupAgent popupAgent;

    [SerializeField] private Transform content;

    [SerializeField] private GameObject redDot;
    [SerializeField] private GameObject boxImage;

    public void Start()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        BigInteger count = 0;

        for (int i = 0; i < boxIds.Length; i++)
        {
            ItemsData boxData = itemsDB.GetItem(boxIds[i]);

            ItemIconUI newBoxIcon = ObjectPool.Spawn(boxIconPrefab, content);
            newBoxIcon.transform.localScale = UnityEngine.Vector3.one;
            newBoxIcon.SetItem(boxIds[i], boxData.value);
            newBoxIcon.gameObject.SetActive(true);
            newBoxIcon.gameObject.SetActive(boxData.value > 0);

            count += (BigInteger)boxData.value;

            int index = i;
            itemsDB.OnChangedItemValue.Subscribe((id) =>
            {
                if (id == boxIds[index])
                {
                    ItemsData reboxData = itemsDB.GetItem(boxIds[index]);
                    newBoxIcon.SetItem(boxIds[index], reboxData.value);
                    newBoxIcon.gameObject.SetActive(reboxData.value > 0);

                    RestoreBox();
                }
            }).AddTo(this);
        }

        RestoreBox();
    }

    public void SetActiveOpen(bool isCan)
    {
        redDot.SetActive(isCan);
        
        if(isCan)
        {
            boxImage.transform.DOKill();
            boxImage.transform.localScale = UnityEngine.Vector3.one;
            boxImage.transform.DOScale(UnityEngine.Vector3.one * 1.15f, 0.5f).SetLoops(-1, LoopType.Yoyo);
        }
        else
        {
            boxImage.transform.DOKill();
            boxImage.transform.localScale = UnityEngine.Vector3.one;
        }
    }


    public void AllBoxOpen()
    {
        List<DockItem> dockItems = new List<DockItem>();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        Dictionary<int, int> rewardItems = new Dictionary<int, int>();

        int targetId = 0;

        for(int i = boxIds.Length - 1; i >= 0; --i)
        {
            ItemsData boxCount = itemsDB.GetItem(boxIds[i]);
            if(boxCount.value == 0)
            {
                continue;
            }
            targetId = boxIds[i];
            break;
        }
        if(targetId == 0)
        {
            return;
        }

        ItemsData boxData = itemsDB.GetItem(targetId);

        BigInteger useCount = boxData.value > 10 ? 10 : boxData.value;

        DockItem newDockItem = new DockItem(targetId, boxData, true, (string err) => 
        {
            MessagePopup messagePopup = popupAgent.PushPopup("Popup/Message").GetComponent<MessagePopup>();
            messagePopup.SetMessage(err);
        });

        KeyValuePair<int, ItemsData>[] result = newDockItem.Use(useCount);

        if(result == null)
        {
            return;
        }

        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(result);

        itemsDB.AddItem(targetId, -useCount);

        RestoreBox();
    }

    public void RestoreBox()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        for (int i = 0; i < boxIds.Length; i++)
        {
            ItemsData boxData = itemsDB.GetItem(boxIds[i]);

            if(boxData.value > 0)
            {
                SetActiveOpen(true);
                return;
            }
        }

        SetActiveOpen(false);
    }
}
