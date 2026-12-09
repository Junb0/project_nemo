using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Linq;
using UniRx;
using UnityEngine.UI;
using TMPro;
using CodeStage.AntiCheat.ObscuredTypes;
using System.Numerics;

public class SMEventRoulletPopup : MonoBehaviour
{
    [Inject(Id = "1")] private SummerEventSystem summerEventSystem;
    [SerializeField] private SMEventRoulletElement[] roulletElements;
    private SMEventRoulletSystem currentRoulletSystem;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private Button button;

    [SerializeField] private TextMeshProUGUI userItemText;
    [SerializeField] private ItemIconUI targetItemIcon;
    private static ObscuredInt useCount = 10;

    public void Start()
    {
        // currentRoulletSystem = summerEventSystem.RoulletSystem;
        SetUI();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue.Subscribe(_ =>
        {
            if (currentRoulletSystem != null)
            {
                // SetUI();
                SetButtonInteractable();
            }
        }).AddTo(this);
    }

    public void OnEnable()
    {
        if (currentRoulletSystem != null)
        {
            SetUI();
        }
    }

    public void SetUI()
    {
        int[] ids = currentRoulletSystem.RoulletDatas.Keys.ToArray();
        for (int i = 0; i < roulletElements.Length; ++i)
        {
            if (i < ids.Length)
            {
                roulletElements[i].gameObject.SetActive(true);
                roulletElements[i].Init(ids[i], currentRoulletSystem, popupAgent);
            }
            else
            {
                roulletElements[i].gameObject.SetActive(false);
            }
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger itemValue = itemsDB.GetItem(102).value;
        userItemText.text = string.Format("{0}/{1}", itemValue, useCount);
        
        SetButtonInteractable();

        targetItemIcon.SetItem(102, itemValue);
    }

    public void SetButtonInteractable()
    {
        button.interactable = IsCanPlay();
    }

    public bool IsCanPlay()
    {
        if(currentRoulletSystem == null)
        {
            return false;
        }

        if (currentRoulletSystem.IsDone())
        {
            return false; // All items already claimed
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger itemValue = itemsDB.GetItem(102).value;
        return itemValue >= useCount;
    }

    public void StartRoutine()
    {
        if(!IsCanPlay())
        {
            return;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(102, -useCount);


        int resultId;
        ItemArgs itemArgs = currentRoulletSystem.GetClaim(out resultId);
        int keyCount = currentRoulletSystem.RoulletDatas.Keys.Count;

        DisableAll();
        button.interactable = false;

        int randomCount = keyCount * 5;
        int targetIndex = currentRoulletSystem.RoulletDatas.Keys.ToList().IndexOf(resultId);

        double time = 0.2f;
        for(int i = 0; i < randomCount; ++i)
        {
            int index = (i) % keyCount;
            time += 0.025f + (i * 0.006f);
            Observable.Timer(System.TimeSpan.FromSeconds(time))
                .Subscribe(_ => 
                {
                    SetFrameIndex(index);
                    EventBroadcaster.Broadcast(new PlaySFX(50, UnityEngine.Vector3.zero));
                })
                .AddTo(this);

            int nextIndex = (i + 1) % keyCount;
            if(nextIndex == targetIndex && i > keyCount * 2)
            {
                Observable.Timer(System.TimeSpan.FromSeconds(time + 0.8f))
                    .Subscribe(__ =>
                    {
                        SetFrameIndex(targetIndex);
                        OnClaim(itemArgs);
                        SetButtonInteractable();
                    })
                    .AddTo(this);
                break;
            }
        }
    }

    public void SetFrame(int id)
    {
        for (int i = 0; i < roulletElements.Length; ++i)
        {
            if (roulletElements[i].RoulletData.id == id)
            {
                roulletElements[i].SetActiveSelectFrame(true);
            }
            else
            {
                roulletElements[i].SetActiveSelectFrame(false);
            }
        }
    }

    public void SetFrameIndex(int index)
    {
        if (index < 0 || index >= roulletElements.Length)
        {
            Debug.LogError("Index out of range for roullet elements.");
            return;
        }

        for (int i = 0; i < roulletElements.Length; ++i)
        {
            if (i == index)
            {
                roulletElements[i].SetActiveSelectFrame(true);
            }
            else
            {
                roulletElements[i].SetActiveSelectFrame(false);
            }
        }
    }

    public void DisableAll()
    {
        for (int i = 0; i < roulletElements.Length; ++i)
        {
            roulletElements[i].SetActiveSelectFrame(false);
        }
    }

    public void OnClaim(ItemArgs itemArgs)
    {
        if (itemArgs != null)
        {
            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(new List<ItemArgs> { itemArgs });
        }
        else
        {
            Debug.LogError("Failed to claim item from Roullet.");
        }
        SetUI();
    }
}
