using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Zenject;
using UnityEngine.UI;

public class DisplayStageInformation : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI stageText;

    [SerializeField]
    private NemoIcon[] nemoIcons;

    [SerializeField] private ItemIconUI[] randomRewardObjects;
    [SerializeField] private ItemIconUI[] rewardObjects;
    [SerializeField] private ItemIconUI[] firstRewardObject;
    [SerializeField] private TextMeshProUGUI staminaText;

    private StageInfoDatabase.StageInfo stageInfo;
    [SerializeField] private PopupAgent popupAgent;
    [SerializeField] private ItemIconUI costIcon;
    private SceneLoadingSystem sceneLoadingSystem;

    [SerializeField] private Button startButton;
    public Button StartButton
    {
        get { return startButton; }
    }

    public class StagePopupInfo
    {
        public int world;
        public int stage;
        public string infoString;
        public StageDB stageDB;
        public StageInfoDatabase stageInfoDatabase;
        public int costId;
        public string anotherStoryKey = null;
    }

    private StagePopupInfo stagePopupInfo;

    [Inject]
    public void Inject(SceneLoadingSystem sceneLoadingSystem)
    {
        this.sceneLoadingSystem = sceneLoadingSystem;
    }

    public void Initialize(StagePopupInfo stagePopupInfo)
    {
        this.stagePopupInfo = stagePopupInfo;

        stageText.text = string.Format("스테이지 {0}-{1}", stagePopupInfo.world, stagePopupInfo.stage);

        HashSet<int> waveUnits = new HashSet<int>();
        if(stagePopupInfo.stageInfoDatabase == null)
        {
            stagePopupInfo.stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();
        }
        
        if(stagePopupInfo.stageDB == null)
        {
            stagePopupInfo.stageDB = DatabaseCenter.Get<StageDB>();
        }

        for (int i = 0; i < nemoIcons.Length; ++i)
        {
            nemoIcons[i].SetId(i < waveUnits.Count ? waveUnits.ElementAt(i) : 0);
        }

        stageInfo = stagePopupInfo.stageInfoDatabase.GetStageInfo(stagePopupInfo.infoString);
        
        
        rewardObjects[0].SetItem(11, 0);
        rewardObjects[0].SetText(string.Format("{0}", stageInfo.reward.goldRange[0]));

        for(int i = 1; i < rewardObjects.Length; ++i)
        {
            if(stageInfo.reward.clearReward == null)
            {
                rewardObjects[i].gameObject.SetActive(false);
                continue;
            }
            if(stageInfo.reward.clearReward.Length > (i - 1))
            {
                rewardObjects[i].gameObject.SetActive(true);
                rewardObjects[i].SetItem(stageInfo.reward.clearReward[i - 1].id, stageInfo.reward.clearReward[i - 1].count);
                // if(rewardObjects[i].TryGetComponent<)
            }
            else
            {
                rewardObjects[i].gameObject.SetActive(false);
            }
        }

        bool toClear = stagePopupInfo.stageDB.IsToClearStage(stagePopupInfo.world, stagePopupInfo.stage, stagePopupInfo.stageInfoDatabase);
        // rewardObjects[3].SetActive(toClear);
        // rewardObjects[4].SetActive(toClear);
        if (toClear)
        {
            for(int i = 0; i < firstRewardObject.Length; ++i)
            {
                if (stageInfo.reward.firstClearReward == null)
                {
                    firstRewardObject[i].gameObject.SetActive(false);
                    continue;
                }
                if (stageInfo.reward.firstClearReward.Length > i)
                {
                    firstRewardObject[i].gameObject.SetActive(true);
                    firstRewardObject[i].SetItem(stageInfo.reward.firstClearReward[i].Key, stageInfo.reward.firstClearReward[i].Value);
                }
                else
                {
                    firstRewardObject[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            for (int i = 0; i < firstRewardObject.Length; ++i)
            {
                firstRewardObject[i].gameObject.SetActive(false);
            }
        }
        
        costIcon.SetItem(stagePopupInfo.costId, 0);
        int entryCost = F2PCut.EntryCost(stagePopupInfo.costId, stageInfo.stageCostStamina);
        costIcon.gameObject.SetActive(entryCost > 0);
        staminaText.text = entryCost > 0 ? string.Format("-{0} 시작", entryCost) : "시작";


        List<ItemArgs> randomRewards = stageInfo.reward.GetClaimableRandomRewardList();
        if(randomRewards == null)
        {
            for (int i = 0; i < randomRewardObjects.Length; ++i)
            {
                randomRewardObjects[i].gameObject.SetActive(false);
            }
        }
        else
        {
            for (int i = 0; i < randomRewardObjects.Length; ++i)
            {
                if (randomRewards.Count > i)
                {
                    randomRewardObjects[i].gameObject.SetActive(true);
                    randomRewardObjects[i].SetItem(randomRewards[i].id, randomRewards[i].value);
                }
                else
                {
                    randomRewardObjects[i].gameObject.SetActive(false);
                }
            }
        }
    }
    public void InitializeDungeon(int stage)
    {

    }

    public void OnClickAutoEquipment()
    {
        UnityAction yes = () =>
        {
            UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
            userEquipmentDB.AutoDeckEquip();
        };
        popupAgent.ShowYesOrNo("자동으로 장비를 장착합니다.\n기존에 장착하고 있던 장비가 있다면 해제됩니다.", yes, null);
    }

    public void PlayStage()
    {
        OnPlayStage();
    }
    public void OnPlayStage()
    {
        BigInteger stamina = DatabaseCenter.Get<ItemsDB>().GetItem(stagePopupInfo.costId).value;

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        if(userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType()).nemoPosition.Count == 0)
        {
            popupAgent.ShowMessage("편성된 네모가 없습니다.");
            return;
        }
        if (F2PCut.EntryCost(stagePopupInfo.costId, stageInfo.stageCostStamina) <= stamina)
        {
            if(!(stagePopupInfo.stageDB is AnotherStoryStageDB))
            {
                if(F2PCut.EntryCost(stagePopupInfo.costId, stageInfo.stageCostStamina) <= stamina)
                {
                    DatabaseCenter.Get<ItemsDB>().AddItem(stagePopupInfo.costId, -F2PCut.EntryCost(stagePopupInfo.costId, stageInfo.stageCostStamina));
                }
                else
                {
                    DatabaseCenter.Get<ItemsDB>().SetItem(stagePopupInfo.costId, 0);
                }
            }
        }
        else
        {
            if(stagePopupInfo.costId == 16)
            {
                int need = F2PCut.EntryCost(stagePopupInfo.costId, stageInfo.stageCostStamina) - (int)stamina;
                popupAgent.PushPopup("Popup/StaminaPopup").GetComponent<StaminaPopup>().SetRequireStamina(need);
            }
            else
            {
                popupAgent.ShowMessage("입장에 필요한 재화가 부족합니다.");
            }
            return;
        }
        if(stagePopupInfo.stageDB is AnotherStoryStageDB)
        {
            NormalStageSystem.STAGE_TYPE = StageType.ANOTHER_STAGE;
            NormalStageSystem.STAGE_KEY = stagePopupInfo.anotherStoryKey;
        }
        else
        {
            NormalStageSystem.STAGE_TYPE = StageType.STAGE;
            NormalStageSystem.STAGE_KEY = stagePopupInfo.infoString;
        }
        StageFlowController.SetStageKey(stagePopupInfo.infoString, stagePopupInfo.world, stagePopupInfo.stage, stagePopupInfo.infoString, new StageFlowData()
        {
            stageInfoDatabase = stagePopupInfo.stageInfoDatabase,
            targetStageDB = stagePopupInfo.stageDB
        });

        if(sceneLoadingSystem == null)
        {
            SceneManager.UnloadSceneAsync(2);
            SceneManager.LoadScene(3, LoadSceneMode.Additive);
        }
        else
        {
            sceneLoadingSystem.StartLoad(2, 3);
        }
    }
    public void PlaySkipStage()
    {
        BigInteger stamina = DatabaseCenter.Get<ItemsDB>().GetItem(stagePopupInfo.costId).value;

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        if (userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType()).nemoPosition.Count == 0)
        {
            popupAgent.ShowMessage("편성된 네모가 없습니다.");
            return;
        }
        StageDB stageDB = stagePopupInfo.stageDB;
        (int world,int stage) stageLevel = stageDB.GetLastClearStageData();
        string stageinfoKey = stageLevel.world.ToString() + "-" + stageLevel.stage.ToString();
        StageInfoDatabase.StageInfo stageInfo = stagePopupInfo.stageInfoDatabase.GetStageInfo(stageinfoKey);

        if (F2PCut.EntryCost(stagePopupInfo.costId, stageInfo.stageCostStamina) <= stamina)
        {

        }
        else
        {
            if(stagePopupInfo.costId == 16)
            {
                int need = F2PCut.EntryCost(stagePopupInfo.costId, stageInfo.stageCostStamina) - (int)stamina;
                popupAgent.PushPopup("Popup/StaminaPopup").GetComponent<StaminaPopup>().SetRequireStamina(need);
            }
            else
            {
                popupAgent.ShowMessage("소탕에 필요한 재화가 부족합니다.");
            }
            return;
        }
        if(stagePopupInfo.stageDB is AnotherStoryStageDB)
        {
            NormalStageSystem.STAGE_TYPE = StageType.ANOTHER_STAGE;
            NormalStageSystem.STAGE_KEY = stagePopupInfo.anotherStoryKey;
        }
        else
        {
            NormalStageSystem.STAGE_TYPE = StageType.STAGE;
            NormalStageSystem.STAGE_KEY = stageinfoKey;
        }

        string useCostString = null;

        if(stagePopupInfo.costId == 16)
        {
            useCostString = F2PCut.EntryCost(stagePopupInfo.costId, stageInfo.stageCostStamina) + "개의 스태미너가 소모됩니다.";
        }
        else
        {
            useCostString = F2PCut.EntryCost(stagePopupInfo.costId, stageInfo.stageCostStamina) + "개의 재화가 소모됩니다.";
        }

         popupAgent.ShowYesOrNo(
                stageInfo.world + "-" + stageInfo.stage + " 스테이지를 즉시 완료하여 보상을 받습니다.\n"
                + useCostString,
                () =>
                {
                    if (F2PCut.EntryCost(stagePopupInfo.costId, stageInfo.stageCostStamina) <= stamina)
                    {
                        DatabaseCenter.Get<ItemsDB>().AddItem(stagePopupInfo.costId, -F2PCut.EntryCost(stagePopupInfo.costId, stageInfo.stageCostStamina));
                    }
                    else
                    {
                        DatabaseCenter.Get<ItemsDB>().SetItem(stagePopupInfo.costId, 0);
                    }

                    StageDB stageDB = stagePopupInfo.stageDB;
                    StageDB.StageReward stageReward = stageDB.ClaimSkipReward(stageInfo.world, stageInfo.stage, stagePopupInfo.stageInfoDatabase);


                    ItemRewardPopup itemRewardPopup;
                    itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                    itemRewardPopup.SetReward(stageReward.items);
                    Param param = new Param();
                    param.Add("stageKey", stageInfo.stage);
                    OfflineGameLog.InsertLogV2("StageSkip", param);
                },
                () =>
                {
                    // Do nothing on cancel
                });
    }
}
