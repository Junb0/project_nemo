using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 스팀판 첫 판 안내(docs/steam/PLAN.md 3-2). 기존 튜토리얼 말풍선(TutorialCanvas, 로그인 씬에서 만들어 계속 남는다)을 그대로 쓰고, 모바일 튜토리얼(TutorialDB)은 꺼 둔다.
// 화면이 처음 나오는 순간에 한 번씩만 말한다: 배치(로비) → 출발 선물 → 속성 → 전투 · 단축키 → 유물 → 이벤트 → 축복 → 연구소(판이 끝난 뒤).
// 글은 문자열 표의 tutorial.<이름>.1, .2 …(이어서 있는 만큼). 본 안내는 SteamMetaDB에 저장한다. 자동 전투 중에는 말하지 않는다.
public class SteamTutorial : MonoBehaviour
{
    private class Guide { public string name; public Func<bool> when; }

    private static readonly Guide[] guides =
    {
        new Guide { name = "deck", when = () => Lobby("deck") },
        new Guide { name = "gift", when = () => FindFirstObjectByType<SteamStartGift>() != null },
        new Guide { name = "trait", when = () => Reward("trait") },
        new Guide { name = "battle", when = () => SteamMetrics.InFight },
        new Guide { name = "artifact", when = () => Reward("artifact") },
        new Guide { name = "event", when = () => Event() },
        new Guide { name = "blessing", when = () => Reward("blessing") },
        new Guide { name = "lab", when = () => Lobby("map") && DatabaseCenter.Get<SteamMetaDB>().Medals > 0 },
    };

    private static bool Lobby(string panel) => SteamLobby.Instance != null && SteamLobby.Instance.isActiveAndEnabled && SteamLobby.Instance.IsShown && SteamLobby.Instance.CurrentPanel == panel;
    private static bool Reward(string kind) => SteamMetrics.OpenOffer == kind;
    private static bool Event()
    {
        var ui = FindFirstObjectByType<StageEventObjUI>();
        return ui != null && ui.IsChoosing;
    }

    /// <summary>지금 말하는 안내(없으면 null). 단축키가 말풍선 뒤의 화면을 건드리지 않게 막는 데도 쓴다.</summary>
    public static string Showing { get; private set; }
    /// <summary>지금 떠 있는 글의 번호까지(예: trait.2). 확인 도구용.</summary>
    public static string ShowingLine { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        Showing = null;
        if (SteamMode.Enabled) DontDestroyOnLoad(new GameObject("SteamTutorial", typeof(SteamTutorial)));
    }

    private float nextCheck, seenAt;
    private string seen;

    private void Update()
    {
        if (Showing != null || Time.realtimeSinceStartup < nextCheck) return;
        nextCheck = Time.realtimeSinceStartup + 0.2f;
        if (TutorialCanvas.Instance == null || AutoSystem.IsAuto() || SteamSettings.Opened != null || !DatabaseCenter.IsRegistered(typeof(SteamMetaDB))) return;
        var meta = DatabaseCenter.Get<SteamMetaDB>();
        foreach (var g in guides)
        {
            if (meta.HasSeenGuide(g.name) || !g.when()) continue;
            // 등장 연출이 끝나고 말하도록 0.6초 기다린다
            if (seen != g.name) { seen = g.name; seenAt = Time.realtimeSinceStartup; }
            else if (Time.realtimeSinceStartup - seenAt > 0.6f) Say(g.name, 1);
            return;
        }
        seen = null;
    }

    private void Say(string guide, int line)
    {
        Showing = guide;
        ShowingLine = guide + "." + line;
        var canvas = TutorialCanvas.Instance;
        FitLandscape(canvas);
        canvas.ShowMessage(SteamText.T($"tutorial.{guide}.{line}"), TutorialMessagePosition.Bottom, () =>
        {
            if (SteamText.Has($"tutorial.{guide}.{line + 1}")) { Say(guide, line + 1); return; }
            Showing = null;
            var meta = DatabaseCenter.Get<SteamMetaDB>();
            meta.SetSeenGuide(guide);
            meta.Save();
            SteamMetrics.TutorialStep(guide);
        }).SetTutorialImage((Sprite)null); // 프리팹에 남은 유물 설명 그림은 쓰지 않는다
    }

    // 말풍선 캔버스는 세로 1080×1920 기준이라 가로 화면에 맞춘다. 로비(200) · 선물(300) · 일시정지 설정(400)보다 위.
    private static void FitLandscape(TutorialCanvas canvas)
    {
        var c = canvas.GetComponentInChildren<CanvasScaler>(true);
        c.referenceResolution = new Vector2(1080, 1920);
        c.matchWidthOrHeight = 1f; // 높이에 맞춰 말풍선이 화면 아래 가운데에 들어온다
        c.GetComponent<Canvas>().sortingOrder = 450;
    }
}
