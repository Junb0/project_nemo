using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 스팀판 판 안 단축키(docs/steam/PLAN.md 2-11): 1 · 2 · 3 배속(×1 · ×1.5 · ×2), Space 일시정지, R 보상 새로고침. 판이 시작되면 배속 기본값을 건다.
public class SteamHotkeys : MonoBehaviour
{
    private const string STAGE_SCENE = "StageTest";

    private StagePause pause;      // 배속 단추가 있는 쪽(일시정지 창 안에도 StagePause가 하나 더 있다)
    private GameObject pausedHint; // 일시정지 동안 보이는 설정 단추

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (!SteamMode.Enabled) return;
        DontDestroyOnLoad(new GameObject("SteamHotkeys", typeof(SteamHotkeys)));
    }

    private void Awake() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == STAGE_SCENE) StartCoroutine(BindStage());
    }

    private IEnumerator BindStage()
    {
        yield return null;
        pause = null;
        foreach (var p in FindObjectsByType<StagePause>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (p.HasSpeedButton) pause = p;
        if (pause != null && SteamDevRun.CurrentRunNo > 0) pause.SetSpeed(SteamSettings.DefaultSpeed);
    }

    private void Update()
    {
        // Space · Enter가 마지막에 누른 단추를 다시 누르지 않게
        var es = EventSystem.current;
        if (es != null && es.sendNavigationEvents) es.sendNavigationEvents = false;

        if (pause == null) { ShowHint(false); return; }
        pause.ResumeIfPopupClosed();
        ShowHint(pause.IsPaused);
        if (SteamSettings.Opened != null || SteamTutorial.Showing != null) return;

        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) Speed(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) Speed(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) Speed(2);
        else if (Input.GetKeyDown(KeyCode.Space)) TogglePause();
        else if (Input.GetKeyDown(KeyCode.R)) Reroll();
    }

    public void Speed(int index) { if (pause != null) pause.SetSpeed(SteamSettings.Speeds[index]); }

    /// <summary>스팀 오버레이가 열리면 판을 멈춘다(이미 멈췄으면 그대로).</summary>
    public static void PauseForOverlay()
    {
        var keys = FindFirstObjectByType<SteamHotkeys>();
        if (keys != null && keys.pause != null && !keys.pause.IsPaused) keys.TogglePause();
    }

    public void TogglePause()
    {
        // 출발 선물 창은 일시정지 창보다 위에 그려지고 어차피 전투 전이라 건너뛴다.
        if (pause == null || FindFirstObjectByType<SteamStartGift>() != null) return;
        pause.TogglePause();
    }

    public bool Reroll()
    {
        var reload = FindFirstObjectByType<StageReloadButton>();
        if (reload == null || pause == null || pause.IsPaused || reload.transform.localScale.x < 0.9f) return false;
        var button = reload.GetComponent<Button>();
        if (!button.interactable) return false;
        button.onClick.Invoke();
        return true;
    }

    private void ShowHint(bool on)
    {
        if (!on) { if (pausedHint != null) Destroy(pausedHint); pausedHint = null; return; }
        if (pausedHint != null) return;
        pausedHint = SteamUi.Canvas("SteamPausedHint", 400).gameObject;
        var b = (RectTransform)SteamUi.Button(pausedHint.transform, SteamText.T("common.settings"), 0, 0, 220, 84, SteamSettings.Open).transform;
        b.anchorMin = b.anchorMax = b.pivot = Vector2.zero;
        b.anchoredPosition = new Vector2(40, 176); // 일시정지 창 아래 막대(사운드 · 계속하기 · 퇴각) 바로 위
    }
}
