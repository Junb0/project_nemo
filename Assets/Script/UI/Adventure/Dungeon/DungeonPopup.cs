using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Numerics;
using Zenject;
using UniRx;
using BackEnd;
public class DungeonPopup : MonoBehaviour
{
    [SerializeField] private TMP_Text dungeonLevel;
    [SerializeField] private TMP_Text dungeonRewardAmount;

    [SerializeField] private PopupAgent popupAgent;

    [SerializeField] private Image dungeonImage;
    [SerializeField] private Image keyImage;
    [SerializeField] private TMP_Text keyAmount;
    [SerializeField] private TextMeshProUGUI dungeonTitle;

    [SerializeField] private Button playButton;
    [SerializeField] private Button skipButton;

    [SerializeField] private Button nextButton;
    [SerializeField] private Button prevButton;

    [SerializeField] private Button adsButton;
    [SerializeField] private TextMeshProUGUI adsButtonText;

    [Inject] private SceneLoadingSystem sceneLoadingSystem;

    public static DailyDungeonDB.DailyDungeonType recentType;

    private string infoString;
    private int level;
    private int lastLevel;
    private DailyDungeonDB.DailyDungeonType type;
    private StageInfoDatabase.StageInfo stageInfo;
    private BigInteger key;

    private System.IDisposable disposable;

    public void Init(DailyDungeonDB.DailyDungeonType type)
    {
        int level = DatabaseCenter.Get<DailyDungeonDB>().GetLastClearStage(type);
        Init(level, type);
    }
    public void Init(int level, DailyDungeonDB.DailyDungeonType type)
    {
        recentType = type;
        DailyDungeonInfoDB dailyDungeonInfoDB = DatabaseCenter.Get<DailyDungeonInfoDB>();
        StageInfoDatabase stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();
        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();

        lastLevel = dailyDungeonDB.GetLastClearStage(type);

        DailyDungeonInfoDB.DailyInfo dailyInfo = dailyDungeonInfoDB.GetDailyInfo(type.ToString() + "_" + level);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        if (disposable != null)
        {
            disposable.Dispose();
            disposable = null;
        }

        if (type == DailyDungeonDB.DailyDungeonType.Slime)
        {
            dungeonTitle.text = "킹슬라임 토벌작전";
            infoString = "Slime_" + level.ToString();
            dungeonImage.sprite = AddressableLoader.GetSprite("Item/12");
            keyImage.sprite = AddressableLoader.GetSprite("Item/40");
            key = itemsDB.GetItem(40).value;
            keyAmount.text = key.ToString() + " / 2";
            disposable = itemsDB.OnChangedItemValue
                .Where(id => id == 40)
                .Subscribe(_ =>
                {
                    key = itemsDB.GetItem(40).value;
                    keyAmount.text = key.ToString() + " / 2";
                    playButton.interactable = key > 0;
                    ButtonUpdate();
                }).AddTo(this);
        }
        else if (type == DailyDungeonDB.DailyDungeonType.Fight)
        {
            dungeonTitle.text = "파이터 군단의 습격";
            infoString = "Fight_" + level.ToString();
            dungeonImage.sprite = AddressableLoader.GetSprite("Item/11");
            keyImage.sprite = AddressableLoader.GetSprite("Item/41");
            key = itemsDB.GetItem(41).value;
            keyAmount.text = key.ToString() + " / 2";
            disposable = itemsDB.OnChangedItemValue
                .Where(id => id == 41)
                .Subscribe(_ =>
                {
                    key = itemsDB.GetItem(41).value;
                    keyAmount.text = key.ToString() + " / 2";
                    playButton.interactable = key > 0;
                    ButtonUpdate();
                }).AddTo(this);
        }
        else if (type == DailyDungeonDB.DailyDungeonType.Devil)
        {
            dungeonTitle.text = "악마성 대탈출";
            infoString = "Devil_" + level.ToString();
            dungeonImage.sprite = AddressableLoader.GetSprite("Item/30");
            keyImage.sprite = AddressableLoader.GetSprite("Item/42");
            key = itemsDB.GetItem(42).value;
            keyAmount.text = key.ToString() + " / 2";
            disposable = itemsDB.OnChangedItemValue
                .Where(id => id == 42)
                .Subscribe(_ =>
                {
                    key = itemsDB.GetItem(42).value;
                    keyAmount.text = key.ToString() + " / 2";
                    playButton.interactable = key > 0;
                    ButtonUpdate();
                }).AddTo(this);
        }
        this.level = level;
        this.type = type;
        ButtonUpdate();
        NormalStageSystem.STAGE_KEY = infoString;
        NormalStageSystem.STAGE_TYPE = StageType.DUNGEON;

        stageInfo = stageInfoDatabase.GetStageInfo(infoString);

        dungeonLevel.text = level.ToString();
        // dungeonRewardAmount.text = dailyInfo.rewardAmount.ToString();
        string count = BigNumber.BigIntegerManager.GetUnit(dailyInfo.rewardAmount);
        dungeonRewardAmount.text = count;
    }

    public BigInteger GetKeyCount(DailyDungeonDB.DailyDungeonType type)
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        if (type == DailyDungeonDB.DailyDungeonType.Slime)
        {
            return itemsDB.GetItem(40).value;
        }
        else if (type == DailyDungeonDB.DailyDungeonType.Fight)
        {
            return itemsDB.GetItem(41).value;
        }
        else if (type == DailyDungeonDB.DailyDungeonType.Devil)
        {
            return itemsDB.GetItem(42).value;
        }
        return 0;
    }

    public int GetKeyId(DailyDungeonDB.DailyDungeonType type)
    {
        if (type == DailyDungeonDB.DailyDungeonType.Slime)
        {
            return 40;
        }
        else if (type == DailyDungeonDB.DailyDungeonType.Fight)
        {
            return 41;
        }
        else if (type == DailyDungeonDB.DailyDungeonType.Devil)
        {
            return 42;
        }
        return -1;
    }

    public void ButtonUpdate()
    {
        if (key <= 0)
        {
            playButton.interactable = false;
            skipButton.interactable = false;
        }
        else
        {
            playButton.interactable = true;
            skipButton.interactable = true;
        }

        prevButton.gameObject.SetActive(level > 1);
        nextButton.gameObject.SetActive(level < lastLevel);
        CheckAdsButton();
    }
    public void DownLevel()
    {
        if (level > 1)
        {
            level--;
            Init(level, type);
        }
    }
    public void UpLevel()
    {
        if (level < DatabaseCenter.Get<DailyDungeonDB>().GetLastClearStage(type))
        {
            level++;
            Init(level, type);
        }
    }
    public void PlayStage()
    {
        if (key <= 0)
        {
            return;
        }
        DailyDungeonInfoDB dailyDungeonInfoDB = DatabaseCenter.Get<DailyDungeonInfoDB>();
        if (level > dailyDungeonInfoDB.GetDungeonLastStage(type))
        {
            popupAgent.ShowMessage("미출시 스테이지입니다.");
            return;
        }
        
        if(disposable != null)
        {
            disposable.Dispose();
            disposable = null;
        }
        StageFlowController.SetStageKey(infoString, -1, -1, infoString, new StageFlowData()
        {
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
            targetStageDB = DatabaseCenter.Get<StageDB>()
        });
        sceneLoadingSystem.StartLoad(2, 3);
    }
    public void SkipStage()
    {
        if (key <= 0)
        {
            return;
        }
        if (int.Parse(NormalStageSystem.STAGE_KEY.Split('_')[1]) <= 1)
        {
            popupAgent.ShowMessage("한 스테이지 이상 클리어 하여야 합니다.");
            return;
        }
        else
        {
            popupAgent.ShowYesOrNo(lastLevel-1 + " 스테이지 보상을 받겠습니까?",
                () =>
                {
                    if(!DungeonClearUseKey())
                    {
                        popupAgent.ShowMessage("입장권이 부족합니다.");
                        return;
                    }
                    List<ItemArgs> items = new List<ItemArgs>();
                    ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

                    string tempKey = NormalStageSystem.STAGE_KEY;
                    tempKey = tempKey.Split('_')[0] +"_" + (lastLevel - 1).ToString();
                    StageInfoDatabase.StageInfo temp = DatabaseCenter.Get<StageInfoDatabase>().GetStageInfo(tempKey);

                    List<KeyValuePair<int, ItemsData>> rewards = new List<KeyValuePair<int, ItemsData>>();
                    KeyValuePair<int, ItemsData>[] itemRewards = temp.reward.GetRandomReward(false);
                    foreach (var item in itemRewards)
                    {
                        items.Add(new ItemArgs(item.Key, item.Value.value));
                    }
                    ItemRewardPopup itemRewardPopup;
                    itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                    itemRewardPopup.SetReward(items);
                    itemsDB.AddItem(items);
                    
                    Param param = new Param();
                    param.Add("stageKey", tempKey);
                    Backend.GameLog.InsertLogV2("DungeonSkip", param);
                },
                () =>
                {
                    // Do nothing on cancel
                });
        }
    }

    public bool DungeonClearUseKey()
    {
        if(NormalStageSystem.STAGE_TYPE == StageType.DUNGEON)
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            if(NormalStageSystem.STAGE_KEY.Split('_')[0] == "Slime")
            {
                if(itemsDB.GetItem(40).value <= 0)
                {
                    return false;
                }
                itemsDB.AddItem(40, -1);
            }
            else if(NormalStageSystem.STAGE_KEY.Split('_')[0] == "Fight")
            {
                if(itemsDB.GetItem(41).value <= 0)
                {
                    return false;
                }
                itemsDB.AddItem(41, -1);
            }
            else if(NormalStageSystem.STAGE_KEY.Split('_')[0] == "Devil")
            {
                if(itemsDB.GetItem(42).value <= 0)
                {
                    return false;
                }
                itemsDB.AddItem(42, -1);
            }
        }
        return true;
    }


    public void CheckAdsButton()
    {
        BigInteger keyCount = GetKeyCount(type);
        SetActiveAdsButton(keyCount <= 0);
    }

    public void SetActiveAdsButton(bool isActive)
    {
        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        playButton.gameObject.SetActive(!isActive);
        skipButton.gameObject.SetActive(!isActive);
        adsButton.gameObject.SetActive(isActive);

        adsButtonText.text = string.Format("입장권 획득({0}/{1})", dailyDungeonDB.GetAdsCount(type), dailyDungeonDB.GetMaxAdsCount(type));

        adsButton.interactable = dailyDungeonDB.GetAdsCount(type) < dailyDungeonDB.GetMaxAdsCount(type);
    }

    public void OnClickAds()
    {
        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        if (dailyDungeonDB.GetAdsCount(type) < dailyDungeonDB.GetMaxAdsCount(type))
        {
            AdjustManager.Instance.ShowAds(() =>
            {
                int addCount = 2;
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                itemsDB.AddItem(GetKeyId(type), addCount);
                dailyDungeonDB.AddAdsCount(type);
                ItemRewardPopup itemRewardPopup;
                itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();

                List<ItemArgs> items = new List<ItemArgs>();
                items.Add(new ItemArgs(GetKeyId(type), addCount)); // Add the key item as a reward
                itemRewardPopup.SetReward(items);
                
                Init(level, type);
            }, "DailyDungeon " + type.ToString());
        }
        else
        {
            popupAgent.ShowMessage("광고를 더 이상 시청할 수 없습니다.");
        }
    }
}
