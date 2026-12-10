using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static SteamText;

// 스팀판 설정(docs/steam/PLAN.md 2-11): 해상도 · 창 모드 · 음량 3종 · 배속 기본값 · 데미지 숫자 · 화면 흔들림.
// PC마다 다른 값이라 세이브(save.json)가 아니라 PlayerPrefs에 둔다. 배경음 · 효과음 · 데미지 숫자는 기존 저장 자리(OptionDatabase, GraphicSystemDB)를 그대로 쓴다.
// 해상도 · 창 모드는 Unity가 다음 실행 때 스스로 되살린다.
public class SteamSettings : MonoBehaviour
{
    private const string MASTER = "steam_master_volume", SPEED = "steam_default_speed", SHAKE = "steam_screen_shake";
    public static readonly float[] Speeds = { 1f, 1.5f, 2f };

    public static SteamSettings Opened { get; private set; }

    public static float Master
    {
        get => PlayerPrefs.GetFloat(MASTER, 1f);
        set { PlayerPrefs.SetFloat(MASTER, value); AudioListener.volume = Muted ? 0 : value; }
    }

    /// <summary>`-mute`로 켜면 저장된 음량과 상관없이 소리를 내지 않는다(출시형 빌드 점검용, 저장값은 그대로).</summary>
    public static readonly bool Muted = System.Environment.GetCommandLineArgs().Contains("-mute");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void MuteOnStart() { if (Muted) AudioListener.volume = 0; }

    public static float DefaultSpeed
    {
        get => PlayerPrefs.GetFloat(SPEED, 1f);
        set => PlayerPrefs.SetFloat(SPEED, value);
    }

    // 흔들림은 이펙트 에셋의 카메라 흔들림과 보스 · 결정타 때 카메라가 당겨지는 연출(GraphicSystemDB.expansionEffect) 둘 다.
    public static bool Shake
    {
        get => PlayerPrefs.GetInt(SHAKE, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(SHAKE, value ? 1 : 0);
            CartoonFX.CFXR_Effect.GlobalDisableCameraShake = !value;
            DatabaseCenter.Get<GraphicSystemDB>().Set(GraphicType.ExpansionEffect, value);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplyOnStart()
    {
        if (!SteamMode.Enabled) return;
        AudioListener.volume = Muted ? 0 : Master;
        CartoonFX.CFXR_Effect.GlobalDisableCameraShake = !Shake;
    }

    public static void Open()
    {
        if (Opened != null) return;
        Opened = SteamUi.Canvas("SteamSettings", 500).gameObject.AddComponent<SteamSettings>();
        Opened.Draw();
    }

    public static void Close()
    {
        if (Opened == null) return;
        PlayerPrefs.Save();
        Destroy(Opened.gameObject);
        Opened = null;
    }

    private static void Quit()
    {
        PlayerPrefs.Save();
        Application.Quit();
    }

    private void Update() { if (Input.GetKeyDown(KeyCode.Escape)) Close(); }
    private void OnDestroy() { if (Opened == this) Opened = null; }

    private void Draw()
    {
        SteamUi.Clear(transform);
        SteamUi.Image(SteamUi.Fill(transform, "Back"), SteamUi.Dim);
        var root = SteamUi.Frame(transform);
        SteamUi.Text(SteamUi.Box(root, "Title", 0, 40, 1920, 90), T("common.settings"), 60);

        var option = DatabaseCenter.Get<OptionDatabase>();
        var graphic = DatabaseCenter.Get<GraphicSystemDB>();
        float y = 150;

        Row(root, ref y, T("settings.language"), LanguageNames, Language, i => { Language = i; SteamLobby.Instance?.Rebuild(); Draw(); });

        var sizes = Screen.resolutions.Select(r => new Vector2Int(r.width, r.height)).Where(r => r.x >= 1280 && r.y >= 720).Distinct().ToList();
        var now = new Vector2Int(Screen.width, Screen.height);
        if (!sizes.Contains(now)) sizes.Add(now);
        sizes = sizes.OrderBy(r => r.x).ThenBy(r => r.y).ToList();
        Row(root, ref y, T("settings.resolution"), sizes.Select(r => $"{r.x} × {r.y}").ToArray(), sizes.IndexOf(now),
            i => Screen.SetResolution(sizes[i].x, sizes[i].y, Screen.fullScreenMode));

        var modes = new[] { FullScreenMode.FullScreenWindow, FullScreenMode.ExclusiveFullScreen, FullScreenMode.Windowed };
        Row(root, ref y, T("settings.window"), new[] { T("settings.borderless"), T("settings.fullscreen"), T("settings.windowed") }, Mathf.Max(0, System.Array.IndexOf(modes, Screen.fullScreenMode)),
            i => Screen.SetResolution(Screen.width, Screen.height, modes[i]));

        Volume(root, ref y, T("settings.master"), Master, v => Master = v);
        Volume(root, ref y, T("settings.bgm"), option.GetBGMVolume(), option.SetBGMVolume);
        Volume(root, ref y, T("settings.sfx"), option.GetSFXVolume(), option.SetSFXVolume);

        Row(root, ref y, T("settings.speed"), Speeds.Select(s => $"×{s}").ToArray(), Mathf.Max(0, System.Array.IndexOf(Speeds, DefaultSpeed)), i => DefaultSpeed = Speeds[i]);
        Row(root, ref y, T("settings.damage"), new[] { T("common.off"), T("common.on") }, graphic.damageEffect ? 1 : 0, i => graphic.Set(GraphicType.DamageEffect, i == 1));
        Row(root, ref y, T("settings.shake"), new[] { T("common.off"), T("common.on") }, Shake ? 1 : 0, i => Shake = i == 1);

        SteamUi.Text(SteamUi.Box(root, "Keys", 0, y + 6, 1920, 40), T("settings.keys"), 26, color: new Color(0.8f, 0.85f, 0.95f));
        bool inLobby = SteamLobby.Instance != null && SteamLobby.Instance.IsShown;
        SteamUi.Button(root, T("common.close"), inLobby ? 580 : 780, 960, 360, 96, Close, green: true, size: 40);
        if (inLobby) SteamUi.Button(root, T("settings.quit"), 980, 960, 360, 96, Quit, size: 40); // 세이브는 AppPauseCheck.OnApplicationQuit이 쓴다
    }

    private static void Volume(Transform root, ref float y, string label, float value, System.Action<float> set) =>
        Row(root, ref y, label, Enumerable.Range(0, 11).Select(i => i * 10 + "%").ToArray(), Mathf.RoundToInt(value * 10), i => set(i / 10f));

    // 이름  ◀ 값 ▶
    private static void Row(Transform root, ref float y, string label, string[] values, int index, System.Action<int> set)
    {
        var row = SteamUi.Box(root, "Row " + label, 410, y, 1100, 74);
        SteamUi.Image(row, SteamUi.Panel);
        SteamUi.Text(SteamUi.Box(row, "Label", 40, 0, 400, 74), label, 34, TextAlignmentOptions.Left);
        TextMeshProUGUI text = SteamUi.Text(SteamUi.Box(row, "Value", 590, 0, 370, 74), values[index], 34);
        Button prev = null, next = null;
        void Move(int d)
        {
            index += d;
            text.text = values[index];
            set(index);
            prev.interactable = index > 0;
            next.interactable = index < values.Length - 1;
        }
        prev = SteamUi.Button(row, "<", 500, 5, 80, 64, () => Move(-1));
        next = SteamUi.Button(row, ">", 970, 5, 80, 64, () => Move(1));
        prev.interactable = index > 0;
        next.interactable = index < values.Length - 1;
        y += 82;
    }
}
