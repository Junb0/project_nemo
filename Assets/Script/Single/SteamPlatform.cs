using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if STEAMWORKS_NET
using Steamworks;
#endif

// 스팀 클라이언트 연결(docs/steam/PLAN.md 3-4). Steamworks.NET 패키지가 들어오면 STEAMWORKS_NET이 정의되면서 켜진다.
// 패키지가 없거나 스팀이 꺼져 있으면 조용히 쉰다(게임은 그대로 돈다).
// - 오버레이: 초기화만 되면 스팀이 알아서 그린다. 오버레이가 열리면 판을 멈춘다.
// - 업적: 로비로 돌아올 때 SteamAchievements.Earned()와 맞춘다.
// - 클라우드 세이브: 코드 없이 Steamworks 사이트의 Auto-Cloud로 save.json을 올린다(설정값은 PLAN 3-4).
public class SteamPlatform : MonoBehaviour
{
    public const uint APP_ID = 480; // 개발용 공용 번호(Spacewar). 실제 App ID가 나오면 여기와 빌드 폴더 steam_appid.txt만 바꾼다.

    /// <summary>스팀에 연결됐는가.</summary>
    public static bool Connected { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        Connected = false;
#if STEAMWORKS_NET
        if (!SteamMode.Enabled || Application.isBatchMode) return; // 자동 검증 · 측정에서는 붙지 않는다
        try { Connected = SteamAPI.Init(); }
        catch (DllNotFoundException) { } // 스팀 라이브러리가 없는 PC
        if (Connected) DontDestroyOnLoad(new GameObject("SteamPlatform", typeof(SteamPlatform)));
#endif
    }

#if STEAMWORKS_NET
    private Callback<GameOverlayActivated_t> overlay;

    private void Awake()
    {
        overlay = Callback<GameOverlayActivated_t>.Create(e => { if (e.m_bActive != 0) SteamHotkeys.PauseForOverlay(); });
        SceneManager.sceneUnloaded += OnSceneUnloaded; // 판이 끝나 스테이지 씬이 내려갈 때
        SyncAchievements();
    }

    private void OnSceneUnloaded(Scene scene) => SyncAchievements();

    private void Update() => SteamAPI.RunCallbacks();

    private void OnDestroy()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        overlay?.Dispose();
        SteamAPI.Shutdown();
        Connected = false;
    }

    private static void SyncAchievements()
    {
        if (APP_ID == 480 || !DatabaseCenter.IsRegistered(typeof(SteamMetaDB))) return; // 480에는 우리 업적이 없다
        bool changed = false;
        foreach (string id in SteamAchievements.Earned())
            if (SteamUserStats.GetAchievement(id, out bool got) && !got) changed |= SteamUserStats.SetAchievement(id);
        if (changed) SteamUserStats.StoreStats();
    }
#endif
}
