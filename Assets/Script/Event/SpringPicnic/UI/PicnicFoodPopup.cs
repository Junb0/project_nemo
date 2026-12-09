using UnityEngine;
using Zenject;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Linq;
using UniRx;

public class PicnicFoodPopup : MonoBehaviour
{
    [Inject] private PicnicFoodSystem picnicFoodSystem;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private PicnicFoodElement[] foodElements;

    [SerializeField] private Button goCookButton;
    [SerializeField] private GameObject[] canCheckCounterObj;
    [SerializeField] private Button getRewardButton;
    [SerializeField] private GameObject cookingObj;

    private void Start()
    {
        var picnicDataList = picnicFoodSystem.GetAllPicnicData();
        for(int i = 0; i < foodElements.Length; i++)
        {
            if (i < picnicDataList.Count)
            {
                foodElements[i].SetData(picnicDataList[i]);
                int index = i; // Capture the current index for the lambda
                foodElements[i].OnChange.Subscribe(_ => RefreshUI()).AddTo(this);
            }
            else
            {
                foodElements[i].gameObject.SetActive(false);
            }
        }

        picnicFoodSystem.OnCompleteCooking.Subscribe(_ => RefreshUI()).AddTo(this);

        goCookButton.onClick.AddListener(OnClickStartCooking);
        getRewardButton.onClick.AddListener(OnClickReward);

        RefreshUI();
    }

    public void Update()
    {
    }

    public void RefreshUI()
    {
        goCookButton.gameObject.SetActive(!picnicFoodSystem.IsCooking());
        getRewardButton.gameObject.SetActive(picnicFoodSystem.IsCooking() && picnicFoodSystem.IsCanGetReward());
        cookingObj.SetActive(picnicFoodSystem.IsCooking() && !picnicFoodSystem.IsCanGetReward());

        bool canSelect = GetSelectedCount() < 3 && !picnicFoodSystem.IsCooking();
        for(int i = 0; i < foodElements.Length; i++)
        {
            foodElements[i].SetCanSelect(canSelect);
        }
    
        if(picnicFoodSystem.IsCooking())
        {
            var selectedFood = picnicFoodSystem.GetSelectedFood();
            for(int i = 0; i < foodElements.Length; i++)
            {
                if (selectedFood.Any(x => x.id == foodElements[i].PicnicData.id))
                {
                    var data = selectedFood.First(x => x.id == foodElements[i].PicnicData.id);
                    foodElements[i].SetCheckImage(data.isNormalMode, true);   
                }
            }
        }

        int selectedCount = GetSelectedCount();
        goCookButton.interactable = selectedCount == 3;

        for(int i = 0; i < canCheckCounterObj.Length; i++)
        {
            if(i >= selectedCount)
            {
                canCheckCounterObj[i].SetActive(true);
            }
            else
            {
                canCheckCounterObj[i].SetActive(false);
            }
        }
    }

    public int GetSelectedCount()
    {
        int count = 0;
        for(int i = 0; i < foodElements.Length; i++)
        {
            if (foodElements[i].IsSelected)
            {
                count++;
            }
        }
        return count;
    }

    public bool HasSelected(int id)
    {
        for (int i = 0; i < foodElements.Length; i++)
        {
            if (foodElements[i].IsSelected && foodElements[i].PicnicData.id == id)
            {
                return true;
            }
        }
        return false;
    }

    public void OnClickStartCooking()
    {
        if(GetSelectedCount() != 3)
        {
            return;
        }
        List<PicnicFoodSystem.FoodSaveData> selectedIds = new List<PicnicFoodSystem.FoodSaveData>();
        for (int i = 0; i < foodElements.Length; i++)
        {
            if (foodElements[i].IsSelected)
            {
                PicnicFoodSystem.FoodSaveData data = new PicnicFoodSystem.FoodSaveData();
                data.id = foodElements[i].PicnicData.id;
                data.isNormalMode = foodElements[i].SelectType == PicnicFoodElement.FoodSelectType.Normal;
                selectedIds.Add(data);
            }
        }
        picnicFoodSystem.StartCooking(selectedIds);
        RefreshUI();
    }

    public void OnClickReward()
    {
        var rewards = picnicFoodSystem.GetRandomReward();
        
        BackEndSaveWaiter.Instance.WaitCall(() =>
        {
            for(int i = 0; i < rewards.Length; i++)
            {
                PicnicFoodElement picnicFoodElement = foodElements.Where(x => x.PicnicData.id == rewards[i].id).FirstOrDefault();
                bool isSuccess = rewards[i].reward.value > 0;

                int index = i;
                
                Observable.Timer(System.TimeSpan.FromSeconds(0.5f * index)).Subscribe(_ =>
                {
                    DoResultEffect(picnicFoodElement, isSuccess);
                });
            }


            Observable.Timer(System.TimeSpan.FromSeconds(2.5f)).Subscribe(_ =>
            {
                List<ItemArgs> rewardItems = rewards.Select(x => x.reward).ToList();
                ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(rewardItems);
                
                for(int i = 0; i < foodElements.Length; i++)
                {
                    foodElements[i].SetReset();
                }

                RefreshUI();
            });
        });

        SaveDataManager.Instance.SaveImmediately();
    }

    public void DoResultEffect(PicnicFoodElement picnicFoodElement, bool isSuccess)
    {
        picnicFoodElement.DoResultEffect(isSuccess);
    }
}
