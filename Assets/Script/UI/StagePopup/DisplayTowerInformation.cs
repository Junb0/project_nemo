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
using UniRx;

public class DisplayTowerInformation : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI stageText;

    [SerializeField]
    private NemoIcon[] nemoIcons;

    [SerializeField]
    private ItemIconUI[] rewardObjects;
    [SerializeField] private ItemIconUI[] firstRewardObject;
    [SerializeField] private TextMeshProUGUI staminaText;

    private StageInfoDatabase.StageInfo stageInfo;
    [SerializeField] private PopupAgent popupAgent;
    [Inject] private SceneLoadingSystem sceneLoadingSystem;

    [SerializeField] private Button startButton;

    [SerializeField] private TMP_Text conditionText;
    [SerializeField] private TMP_Text conditionDetailText;
    public Button StartButton
    {
        get { return startButton; }
    }

    private int world;
    private int stage;

    private string infoString;

    public void Initialize(int stage, string infoString)
    {
        this.infoString = infoString;
        this.stage = stage;

        NormalStageSystem.STAGE_TYPE = StageType.TOWER;

        stageText.text = string.Format("고대의 탑 {0}F", stage);

        StageInfoDatabase stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();
        StageDB stageDB = DatabaseCenter.Get<StageDB>();

        stageInfo = stageInfoDatabase.GetStageInfo(infoString);

        rewardObjects[0].SetItem(11, 0);
        rewardObjects[0].SetText(string.Format("{0}", stageInfo.reward.goldRange[0]));

        for (int i = 1; i < rewardObjects.Length; ++i)
        {
            if (stageInfo.reward.clearReward == null)
            {
                rewardObjects[i].gameObject.SetActive(false);
                continue;
            }
            if (stageInfo.reward.clearReward.Length > (i - 1))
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

        TowerDB towerDB = DatabaseCenter.Get<TowerDB>();
        bool toClear = towerDB.GetTowerLastClearFloor() < stage;
        // rewardObjects[3].SetActive(toClear);
        // rewardObjects[4].SetActive(toClear);
        if (toClear)
        {
            for (int i = 0; i < firstRewardObject.Length; ++i)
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
        TowerInfoDataBase towerInfoDB = DatabaseCenter.Get<TowerInfoDataBase>();

        /*
        0	없음
        1	종족 제한
        2	종족 포함
        3	편성 인원 제한
        4	역할군 제한
        5	포지션 제한
        6	필수 네모
        7	시간 제한
        8	스킬 제한
        9	사망 제한
        10	쿨타임 저주
*/
        conditionText.text = TowerInfoDataBase.TowerConditionTypeString[(int)towerInfoDB.GetTowerData(stage.ToString()).conditionType];
        ShowConditionDetailText(towerInfoDB.GetTowerData(stage.ToString()).conditionType, towerInfoDB.GetTowerData(stage.ToString()).conditionValue);

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        userDeckDB.OnDeckDataChange.Subscribe(_ =>
        {
            ShowConditionDetailText(towerInfoDB.GetTowerData(stage.ToString()).conditionType, towerInfoDB.GetTowerData(stage.ToString()).conditionValue);
        }).AddTo(this);

        staminaText.text = string.Format("-{0} 시작", 0);
    }
    public void ShowConditionDetailText()
    {
        TowerInfoDataBase towerInfoDB = DatabaseCenter.Get<TowerInfoDataBase>();
        ShowConditionDetailText(towerInfoDB.GetTowerData(stage.ToString()).conditionType, towerInfoDB.GetTowerData(stage.ToString()).conditionValue);
    }
    public void ShowConditionDetailText(TowerConditionType conditionType, string conditionValue)
    {
        string result = "";
        if (conditionType == TowerConditionType.None)
        {
            conditionDetailText.gameObject.SetActive(false);
            return;
        }
        else if (conditionType == TowerConditionType.KindLimit)
        {

            conditionDetailText.gameObject.SetActive(true);
            NemoTypeInfoDatabase nemoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
            var kinds = conditionValue.Split('/');
            for (int i = 0; i < kinds.Length; i++)
            {
                int kindId = int.Parse(kinds[i]);
                var raceType = nemoTypeInfoDatabase.GetRaceTypeString(kindId);
                result += raceType + (i < kinds.Length - 1 ? ", " : "");
            }
        }
        else if (conditionType == TowerConditionType.KindInclude)
        {
            conditionDetailText.gameObject.SetActive(true);
            NemoTypeInfoDatabase nemoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
            var kinds = conditionValue.Split('/');
            for (int i = 0; i < kinds.Length; i++)
            {
                int kindId = int.Parse(kinds[i]);
                var raceType = nemoTypeInfoDatabase.GetRaceTypeString(kindId);
                result += raceType + (i < kinds.Length - 1 ? ", " : "");
            }
        }
        else if (conditionType == TowerConditionType.NemoCountLimit)
        {
            conditionDetailText.gameObject.SetActive(true);
            result = conditionValue + "체 이하로만 편성 가능";
        }
        else if (conditionType == TowerConditionType.NemoRoleLimit)
        {
            conditionDetailText.gameObject.SetActive(true);
            NemoTypeInfoDatabase nemoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
            var kinds = conditionValue.Split('/');
            for (int i = 0; i < kinds.Length; i++)
            {
                int kindId = int.Parse(kinds[i])-1;
                var raceType = nemoTypeInfoDatabase.GetTypeString(kindId + 2);
                result += raceType + (i < kinds.Length - 1 ? ", " : "");
            }
        }
        else if (conditionType == TowerConditionType.NemoPositionLimit)
        {
            conditionDetailText.gameObject.SetActive(true);
            NemoTypeInfoDatabase nemoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
            var kinds = conditionValue.Split('/');
            for (int i = 0; i < kinds.Length; i++)
            {
                int kindId = int.Parse(kinds[i])-1;
                var raceType = nemoTypeInfoDatabase.GetTypeString(kindId);
                result += raceType + (i < kinds.Length - 1 ? ", " : "");
            }
        }
        else if (conditionType == TowerConditionType.EssentialNemo)
        {
            conditionDetailText.gameObject.SetActive(true);
            NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
            var kinds = conditionValue.Split('/');
            for (int i = 0; i < kinds.Length; i++)
            {
                int kindId = int.Parse(kinds[i]);
                var raceType = nemoInfoDatabase.NemoInfoDataDic[kindId].name;
                result += raceType + (i < kinds.Length - 1 ? ", " : "");
            }
        }
        else if (conditionType == TowerConditionType.TimeLimit)
        {
            conditionDetailText.gameObject.SetActive(true);
            result = conditionValue + "초 이내 클리어";
        }
        else if (conditionType == TowerConditionType.SkillLimit)
        {
            conditionDetailText.gameObject.SetActive(true);
            result = string.Format("{0}번 스킬 사용 불가", conditionValue);
        }
        else if (conditionType == TowerConditionType.DeadLimit)
        {
            conditionDetailText.gameObject.SetActive(true);
            result = string.Format("{0}체 이상 사망 시 클리어 실패", conditionValue);
        }
        else if (conditionType == TowerConditionType.CoolTimeLimit)
        {
            conditionDetailText.gameObject.SetActive(true);
            result = string.Format("쿨타임 {0}배 증가", conditionValue);
        }
        else
        {
            conditionDetailText.gameObject.SetActive(false);
            return;
        }

        conditionDetailText.text = result;
        if(CheckCondition(conditionType, conditionValue))
        {
            conditionDetailText.color = Color.white;
        }
        else
        {
            conditionDetailText.color = Color.red;
        }
    }


    public bool CheckCondition(TowerConditionType conditionType, string conditionValue)
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType());

        if (conditionType == TowerConditionType.None)
        {
            return true;
        }
        else if (conditionType == TowerConditionType.KindLimit)
        {

            conditionDetailText.gameObject.SetActive(true);
            NemoTypeInfoDatabase nemoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
            var kinds = conditionValue.Split('/');

            foreach (var id in deckData.nemoPosition.Keys.ToList())
            {
                int raceType = nemoTypeInfoDatabase.GetNemoTypeInfo(id).race;
                for (int i = 0; i < kinds.Length; i++)
                {
                    int kindId = int.Parse(kinds[i]);
                    if (raceType == kindId)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        else if (conditionType == TowerConditionType.KindInclude)
        {
            conditionDetailText.gameObject.SetActive(true);
            NemoTypeInfoDatabase nemoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
            var kinds = conditionValue.Split('/');

            foreach (var id in deckData.nemoPosition.Keys.ToList())
            {
                int raceType = nemoTypeInfoDatabase.GetNemoTypeInfo(id).race;
                if(!kinds.Contains(raceType.ToString()))
                {
                    return false;
                }
            }
            return true;
        }
        else if (conditionType == TowerConditionType.NemoCountLimit)
        {
            conditionDetailText.gameObject.SetActive(true);
            int limitCount = int.Parse(conditionValue);
            if (deckData.nemoPosition.Count > limitCount)
            {
                return false;
            }
            return true;
        }
        else if (conditionType == TowerConditionType.NemoRoleLimit)
        {
            conditionDetailText.gameObject.SetActive(true);
            NemoTypeInfoDatabase nemoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
            int kinds = int.Parse(conditionValue)-1;
            for (int i = 0; i < deckData.nemoPosition.Keys.ToList().Count; i++)
            {
                int id = deckData.nemoPosition.Keys.ToList()[i];
                NemoTypeInfoDatabase.NemoType roleType = nemoTypeInfoDatabase.GetNemoTypeInfo(id).roleType;
                if ((int)roleType != kinds + 2)
                {
                    return false;
                }
            }
            return true;
        }
        else if (conditionType == TowerConditionType.NemoPositionLimit)
        {
            conditionDetailText.gameObject.SetActive(true);
            NemoTypeInfoDatabase nemoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
            int kinds = int.Parse(conditionValue)-1;
            for (int i = 0; i < deckData.nemoPosition.Keys.ToList().Count; i++)
            {
                int id = deckData.nemoPosition.Keys.ToList()[i];
                NemoTypeInfoDatabase.NemoType attackType = nemoTypeInfoDatabase.GetNemoTypeInfo(id).attackType;
                if ((int)attackType != kinds)
                {
                    return false;
                }
            }
            return true;
        }
        else if (conditionType == TowerConditionType.EssentialNemo)
        {
            conditionDetailText.gameObject.SetActive(true);
            NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
            var kinds = conditionValue.Split('/');
            for (int i = 0; i < kinds.Length; i++)
            {
                int kindId = int.Parse(kinds[i]);

                if (!deckData.nemoPosition.Keys.ToList().Contains(kindId))
                {
                    return false;
                }
            }
            return true;
        }
        else if (conditionType == TowerConditionType.TimeLimit)
        {
            return true;
        }
        else if (conditionType == TowerConditionType.SkillLimit)
        {
            return true;
        }
        else if (conditionType == TowerConditionType.DeadLimit)
        {
            return true;
        }
        else if (conditionType == TowerConditionType.CoolTimeLimit)
        {
            return true;
        }
        else
        {
            return true;
        }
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
        BigInteger stamina = DatabaseCenter.Get<ItemsDB>().GetItem(16).value;

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        if (userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType()).nemoPosition.Count == 0)
        {
            popupAgent.ShowMessage("편성된 네모가 없습니다.");
            return;
        }
        if(CheckCondition(DatabaseCenter.Get<TowerInfoDataBase>().GetTowerData(stage.ToString()).conditionType,
            DatabaseCenter.Get<TowerInfoDataBase>().GetTowerData(stage.ToString()).conditionValue) == false)
        {
            popupAgent.ShowMessage("스테이지 조건을 만족하지 못했습니다.");
            return;
        }

        if (F2PCut.EntryCost(F2PCut.STAMINA_ITEM_ID, stageInfo.stageCostStamina) <= stamina)
        {
            if(F2PCut.EntryCost(F2PCut.STAMINA_ITEM_ID, stageInfo.stageCostStamina) <= stamina)
            {
                DatabaseCenter.Get<ItemsDB>().AddItem(16, -F2PCut.EntryCost(F2PCut.STAMINA_ITEM_ID, stageInfo.stageCostStamina));
            }
            else
            {
                DatabaseCenter.Get<ItemsDB>().SetItem(16, 0);
            }
        }
        else
        {
            int need = F2PCut.EntryCost(F2PCut.STAMINA_ITEM_ID, stageInfo.stageCostStamina) - (int)stamina;
            popupAgent.PushPopup("Popup/StaminaPopup").GetComponent<StaminaPopup>().SetRequireStamina(need);
            return;
        }
        NormalStageSystem.STAGE_TYPE = StageType.TOWER;
        TowerSystem.STAGE_KEY = stage.ToString();
        StageFlowController.REWARD_KEY = infoString;
        StageFlowController.SetStageKey(infoString, -1, -1, infoString, new StageFlowData()
        {
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
            targetStageDB = DatabaseCenter.Get<StageDB>()
        });
        sceneLoadingSystem.StartLoad(2, 3);
    }
    public void PlaySkipStage()
    {
        BigInteger stamina = DatabaseCenter.Get<ItemsDB>().GetItem(16).value;

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        if (userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType()).nemoPosition.Count == 0)
        {
            popupAgent.ShowMessage("편성된 네모가 없습니다.");
            return;
        }
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        (int world,int stage) stageLevel = stageDB.GetLastClearStageData();
        string stageinfoKey = stageLevel.world.ToString() + "-" + stageLevel.stage.ToString();
        StageInfoDatabase.StageInfo stageInfo = DatabaseCenter.Get<StageInfoDatabase>().GetStageInfo(stageinfoKey);

        if (F2PCut.EntryCost(F2PCut.STAMINA_ITEM_ID, stageInfo.stageCostStamina) <= stamina)
        {

        }
        else
        {
            int need = F2PCut.EntryCost(F2PCut.STAMINA_ITEM_ID, stageInfo.stageCostStamina) - (int)stamina;
            popupAgent.PushPopup("Popup/StaminaPopup").GetComponent<StaminaPopup>().SetRequireStamina(need);
            return;
        }
        NormalStageSystem.STAGE_KEY = stageinfoKey;
        NormalStageSystem.STAGE_TYPE = StageType.STAGE;
         popupAgent.ShowYesOrNo(
                stageLevel.world + "-" + stageLevel.stage + " 스테이지를 즉시 완료하여 보상을 받습니다.\n"
                + F2PCut.EntryCost(F2PCut.STAMINA_ITEM_ID, stageInfo.stageCostStamina) + "개의 스태미너가 소모됩니다.",
                () =>
                {
                    if (F2PCut.EntryCost(F2PCut.STAMINA_ITEM_ID, stageInfo.stageCostStamina) <= stamina)
                    {
                        DatabaseCenter.Get<ItemsDB>().AddItem(16, -F2PCut.EntryCost(F2PCut.STAMINA_ITEM_ID, stageInfo.stageCostStamina));
                    }
                    else
                    {
                        DatabaseCenter.Get<ItemsDB>().SetItem(16, 0);
                    }

                    StageDB stageDB = DatabaseCenter.Get<StageDB>();
                    StageDB.StageReward stageReward = stageDB.ClaimSkipReward(stageLevel.world, stageLevel.stage, DatabaseCenter.Get<StageInfoDatabase>());


                    ItemRewardPopup itemRewardPopup;
                    itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                    itemRewardPopup.SetReward(stageReward.items);
                    Param param = new Param();
                    param.Add("stageKey", stageLevel.stage);
                    OfflineGameLog.InsertLogV2("StageSkip", param);
                },
                () =>
                {
                    // Do nothing on cancel
                });
    }
}
