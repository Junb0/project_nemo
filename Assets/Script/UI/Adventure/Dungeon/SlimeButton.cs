using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SlimeButton : MonoBehaviour
{
    [SerializeField] private PopupAgent popupAgent;
    public DailyDungeonDB.DailyDungeonType type;

    [SerializeField] private GameObject popup;
    [SerializeField] private int rewardId;
    [SerializeField] private ItemIconUI rewardIcon;
    [SerializeField] private TextMeshProUGUI progressText;

    public void Start()
    {
        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        int level = dailyDungeonDB.GetLastClearStage(type);
        progressText.text = $"{level}단계 진행중!";

        rewardIcon.SetItem(rewardId, 0);
    }
    public void OnOpen()
    {
        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        int level = dailyDungeonDB.GetLastClearStage(type);

        popup = popupAgent.PushPopup("Popup/Dungeon");
        //뭔가해
        DungeonPopup dungeonPopup = popup.GetComponent<DungeonPopup>();
        dungeonPopup.Init(level, type);
    }
}
