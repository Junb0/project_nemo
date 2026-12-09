using System;
using UniRx;
using UnityEngine;

/// <summary>
/// 검투사 패스 이벤트(SystemSceneInstaller.BindGameEvent에서 한 번 만든다). 기획 docs/events/gladiator_pass.md.
/// 기간은 event_list.csv EVENT_ID(차원 콜로세움과 같은 기간으로 연다). 기간 중 날짜가 바뀌어 로그인하거나 패스를 열면 접속일이 하루 오르고,
/// 패스 레벨 = 접속일(최대 18). 화면은 로비 왼쪽 사이드바 버튼 → Popup GladiatorPass(GladiatorPassPopup).
/// </summary>
public class GladiatorPassEvent
{
    public const int EVENT_ID = 19;
    public const int NEMO_ID = 1047;
    private const int SAVE_VERSION = 1;
    private const string SAVE_KEY = "GladiatorPassEvent";

    [Serializable]
    public class SaveData
    {
        public string lastLoginDate = "";
        public int loginDays;
    }

    public GladiatorPass Pass { get; }
    public SaveData Data => saveData;
    public Subject<Unit> OnChanged { get; } = new Subject<Unit>();

    private readonly SaveData saveData;
    private static OutGameEventSystem eventPeriod;
    private static OutGameEventSystem EventPeriod => eventPeriod ?? (eventPeriod = new OutGameEventSystem());

    public static bool IsEventActive => EventPeriod.IsEventActive(EVENT_ID);

    public GladiatorPassEvent(Pass.Factory passFactory)
    {
        saveData = SaveDataManager.Instance.Get<SaveData>(SAVE_KEY + SAVE_VERSION);
        Pass = new GladiatorPass(passFactory, SAVE_VERSION);
        Pass.CurrentPass.LinkRedDot(GladiatorPass.RED_DOT);
        Pass.SetLoginDays(saveData.loginDays);
        CheckLogin();
    }

    /// <summary>기간 중이고 오늘 처음이면 접속일을 올린다. 로그인과 패스 열기에서 부른다.</summary>
    public void CheckLogin()
    {
        if (!IsEventActive) return;
        string today = BackEndManager.Instance.GetCurrentServerTime().ToString("yyyyMMdd");
        if (saveData.lastLoginDate == today) return;
        saveData.lastLoginDate = today;
        saveData.loginDays = Mathf.Min(saveData.loginDays + 1, Pass.CurrentPass.MaxLevel);
        Pass.SetLoginDays(saveData.loginDays);
        SaveDataManager.Instance.Save();
        OnChanged.OnNext(Unit.Default);
    }
}
