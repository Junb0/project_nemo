using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;

public class VillageBuildPopup : MonoBehaviour
{
    [Header("Info Texts")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI descText;
    [SerializeField] private TextMeshProUGUI buildTimeText;

    [Header("Info")]
    [SerializeField] private TextMeshProUGUI nowStatusText;
    [SerializeField] private TextMeshProUGUI levelNextText;
    [SerializeField] private TextMeshProUGUI levelUpStatusText;

    [Header("Level-up Cost")]
    [SerializeField] private ItemIconUI[] costIcons;

    [Header("Level-up Button")]
    [SerializeField] private Button levelUpButton;
    public Button LevelUpButton => levelUpButton;
    [SerializeField] private TextMeshProUGUI levelUpButtonText;

    [SerializeField] private ItemCountText[] levelUpCostTexts;

    [Header("Stat Popup")]
    [SerializeField] private VillageBuildingStatPopup statPopupPrefab;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private Image buildingIcon;
    [SerializeField] private Sprite[] buildingIcons;

    [Inject] private ToastMessage toastMessage;

    [SerializeField] private VillageBuildingTimeTicketPopup timeTicketPopupPrefab;
    [SerializeField] private Button timeTicketOpenButton;


    private int _villageId;
    private Coroutine _buildingUpdateCoroutine;

    // -------------------------------------------------------
    // Public API
    // -------------------------------------------------------

    public void Start()
    {
        timeTicketOpenButton.onClick.AddListener(OpenTicket);
    }

    public void Setup(int villageId)
    {
        _villageId = villageId;

        if (_buildingUpdateCoroutine != null)
        {
            StopCoroutine(_buildingUpdateCoroutine);
            _buildingUpdateCoroutine = null;
        }

        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        if (villageDB.IsBuilding(_villageId))
        {
            if(villageDB.CompleteBuilding(_villageId))
            {
                DoLevelUpMessage();
            }
        }

        RefreshInfo();

        // int index = villageId - 1;
        // if (index >= 0 && index < buildingIcons.Length)
        // {   
            buildingIcon.sprite = buildingIcons[villageId - 1];
        // }
    }

    public void SetNowStatusUI()
    {
        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        var nowLevelInfo = villageDB.GetOutGameValueData(_villageId);
        
        nowStatusText.text = string.Empty;
        OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();

        foreach(var data in nowLevelInfo)
        {
            nowStatusText.text += outGameValueInfoDatabase.GetOutGameValueText(data.Key, data.Value.value1);
            nowStatusText.text += "\n";
        }
    }

    public void OnClickLevelUp()
    {
        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        villageDB.StartBuild(_villageId);
        RefreshInfo();
    }

    // -------------------------------------------------------
    // Internal refresh
    // -------------------------------------------------------

    private void RefreshInfo()
    {
        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();

        VillageBuildSaveData saveData = villageDB.GetVillageBuildSaveData(_villageId);
        if (saveData == null) return;

        VillageBuildInfoData infoData = villageInfoDatabase.GetVillageBuildInfoData(_villageId);
        VillageBuildLevelInfoData levelInfoData = villageInfoDatabase.GetVillageBuildLevelInfoData(_villageId, saveData.level);

        // 이름 / 레벨 / 설명
        if (nameText != null && infoData != null)
            nameText.text = infoData.name;

        if (levelText != null)
            levelText.text = $"Lv.{saveData.level}";

        if (descText != null && infoData != null)
            descText.text = infoData.desc;

        // 레벨업 비용 아이콘
        List<ItemArgs> costList = levelInfoData != null ? levelInfoData.GetLevelCost() : new List<ItemArgs>();
        Debug.Log("Level Info Data: " + (levelInfoData != null ? levelInfoData.id.ToString() : "null"));
        Debug.Log("Cost List Count: " + costList.Count);
        for (int i = 0; i < costIcons.Length; i++)
        {
            if (i < costList.Count)
            {
                costIcons[i].gameObject.SetActive(true);
                costIcons[i].SetItem(costList[i]);
            }
            else
            {
                costIcons[i].gameObject.SetActive(false);
            }
        }

        for(int i = 0; i < levelUpCostTexts.Length; i++)
        {
            if (i < costList.Count)
            {
                levelUpCostTexts[i].gameObject.SetActive(true);
                levelUpCostTexts[i].SetItem(costList[i].id);
            }
            else
            {
                levelUpCostTexts[i].gameObject.SetActive(false);
            }
        }

        // 레벨업에 필요한 시간
        if (buildTimeText != null)
        {
            buildTimeText.text = levelInfoData != null
                ? FormatSeconds((int)villageInfoDatabase.GetUpgradeTime(_villageId, saveData.level).TotalSeconds)
                : string.Empty;
        }

        // 버튼 상태 갱신
        RefreshButtonState();
        SetNowStatusUI();

        // 건축중이면 남은 시간 코루틴 시작
        if (villageDB.IsBuilding(_villageId) && _buildingUpdateCoroutine == null)
            _buildingUpdateCoroutine = StartCoroutine(BuildingUpdateCoroutine());

        // 레벨업 정보
        OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();
        
        VillageBuildLevelInfoData nextLevelInfo = villageInfoDatabase.GetVillageBuildLevelInfoData(_villageId, saveData.level + 1);
        bool isMaxLevel = villageDB.IsMaxLevel(_villageId);
        if (nextLevelInfo != null || !isMaxLevel)
        {
            levelNextText.text = "Lv." + (saveData.level + 1).ToString();
            levelUpStatusText.text = outGameValueInfoDatabase.GetOutGameValueText(nextLevelInfo.effect, nextLevelInfo.effect_value);
        }
        else
        {
            // levelNextText.text = "Lv." + saveData.level.ToString();
            levelNextText.text = "최대 레벨";
            levelUpStatusText.text = "최대 레벨입니다.";
            levelUpButton.interactable = false;
        }
    }

    public bool IsCanLevelUpComplete()
    {
        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        bool isBuilding = villageDB.IsBuilding(_villageId);
        return !isBuilding && villageDB.IsEnoughLevelUpCost(_villageId);
    }

    private void RefreshButtonState()
    {
        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        bool isBuilding = villageDB.IsBuilding(_villageId);

        if (levelUpButton != null)
            levelUpButton.interactable = !isBuilding && villageDB.IsEnoughLevelUpCost(_villageId);

        if (levelUpButtonText != null)
        {
            if (isBuilding)
            {
                DateTime endTime = villageDB.GetEndTime(_villageId);
                DateTime now = BackEndManager.Instance.GetCurrentServerTime();
                TimeSpan remaining = endTime - now;
                if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;
                levelUpButtonText.text = $"건축중\n({FormatTimeSpan(remaining)})";
            }
            else
            {
                levelUpButtonText.text = "레벨업";
            }
        }

        timeTicketOpenButton.gameObject.SetActive(isBuilding);
    }

    // -------------------------------------------------------
    // Building state helpers
    // -------------------------------------------------------

    private IEnumerator BuildingUpdateCoroutine()
    {
        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        while (villageDB.IsBuilding(_villageId))
        {
            RefreshButtonState();
            if (villageDB.CompleteBuilding(_villageId))
            {
                DoLevelUpMessage();
            }
            yield return new WaitForSeconds(1f);
        }

        // 건축 완료 → 전체 새로고침
        _buildingUpdateCoroutine = null;
        RefreshInfo();
    }

    public void DoLevelUpMessage()
    {
        VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();
        VillageBuildInfoData infoData = villageInfoDatabase.GetVillageBuildInfoData(_villageId);
        int level = DatabaseCenter.Get<VillageDB>().GetVillageBuildSaveData(_villageId).level;
        toastMessage.DoMessage(infoData.name + "의 레벨이 " + level + "로 상승했습니다!");
    }

    // -------------------------------------------------------
    // Time formatting
    // -------------------------------------------------------

    private string FormatSeconds(int totalSeconds)
    {
        return FormatTimeSpan(TimeSpan.FromSeconds(totalSeconds));
    }

    private string FormatTimeSpan(TimeSpan ts)
    {
        if (ts.TotalDays >= 1)
            return $"{(int)ts.TotalDays}일 {ts.Hours:D2}시간{ts.Minutes:D2}분{ts.Seconds:D2}초";
        return $"{ts.Hours:D2}시간{ts.Minutes:D2}분{ts.Seconds:D2}초";
    }

    public void OpenStatPopup()
    {
        VillageBuildingStatPopup statPopup = popupAgent.PushPopupPrefab<VillageBuildingStatPopup>(statPopupPrefab);
        statPopup.SetInfo(_villageId);
    }

    public void OpenTicket()
    {
        VillageBuildingTimeTicketPopup ticketPopup = popupAgent.PushPopupPrefab<VillageBuildingTimeTicketPopup>(timeTicketPopupPrefab);
        ticketPopup.SetBuildingId(_villageId);
    }
}
