using System.Linq;
using UnityEditor;
using UnityEditor.Build.Player;
using UnityEngine;

// 스팀판 빌드 설정(docs/steam/PLAN.md 1-7). tools/editor_cmd.sh "run SteamBuildSettings.메서드"로도 부른다.
public static class SteamBuildSettings
{
    [MenuItem("Tools/Steam/빌드 대상을 Windows로")]
    public static string SwitchToWindows()
    {
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.StandaloneWindows64)
            return "이미 StandaloneWindows64";
        bool ok = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
        return ok ? "전환 시작: StandaloneWindows64" : "전환 실패";
    }

    // Windows 기본 창: 가로 16:9 1920×1080, 창 크기 조절 가능, 전체화면(창 모드 전체화면) 지원.
    // 로비 · 전투 UI의 가로 재배치는 설계에 맞춘 별도 작업이다(PLAN.md).
    [MenuItem("Tools/Steam/Windows 창 설정 (가로 1920x1080)")]
    public static string ApplyWindowSettings()
    {
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultIsNativeResolution = false;
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.allowFullscreenSwitch = true;
        AssetDatabase.SaveAssets();
        return "창 설정 적용: 1920x1080, 크기 조절, 전체화면 전환 허용";
    }

    public static string ActiveTarget()
    {
        return EditorUserBuildSettings.activeBuildTarget.ToString();
    }

    // 에디터 컴파일은 플랫폼 분기(#if)를 확인하지 못해 Windows 플레이어 스크립트를 따로 컴파일한다.
    [MenuItem("Tools/Steam/Windows 플레이어 스크립트 컴파일")]
    public static string CompileWindowsScripts()
    {
        var settings = new ScriptCompilationSettings
        {
            group = BuildTargetGroup.Standalone,
            target = BuildTarget.StandaloneWindows64,
        };
        string dir = "Temp/SteamPlayerScripts";
        ScriptCompilationResult result = PlayerBuildInterface.CompilePlayerScripts(settings, dir);
        bool ok = result.assemblies != null && result.assemblies.Contains("Assembly-CSharp.dll");
        string msg = ok ? "Windows 플레이어 스크립트 컴파일 성공 (" + result.assemblies.Count + "개 어셈블리)"
                        : "Windows 플레이어 스크립트 컴파일 실패 — Editor.log의 error CS 줄을 본다";
        Debug.Log(msg);
        return msg;
    }

    private const string MOBILE_LOBBY = "Assets/Scenes/LobbyScene_Lobby_back_back.unity", STEAM_LOBBY = "Assets/Scenes/SteamLobby.unity";

    // 씬은 번호로 부르므로(2 = 로비) 같은 자리에서 모바일 로비만 스팀 로비로 바꾼다. 에디터의 씬 목록은 자동 검증이 쓰므로 그대로 둔다.
    private static string[] BuildScenes()
    {
        var list = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        int i = System.Array.IndexOf(list, MOBILE_LOBBY);
        if (i != 2 || !System.IO.File.Exists(STEAM_LOBBY)) throw new UnityEditor.Build.BuildFailedException("로비 씬이 2번이 아니거나 스팀 로비 씬이 없습니다.");
        list[i] = STEAM_LOBBY;
        return list;
    }

    /// <summary>스팀 로비 씬을 만든다(카메라 · EventSystem뿐, 화면은 SteamLobby가 코드로 짠다). 처음 한 번만 쓴다.</summary>
    public static string MakeLobbyScene()
    {
        var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Additive);
        var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
        var c = cam.GetComponent<Camera>();
        c.clearFlags = CameraClearFlags.SolidColor;
        c.backgroundColor = Color.black;
        c.orthographic = true;
        var es = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
        foreach (var go in new[] { cam, es }) UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, scene);
        bool ok = UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, STEAM_LOBBY);
        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true);
        return ok ? "만듦: " + STEAM_LOBBY : "error: 저장 실패";
    }

    /// <summary>확인용 개발 빌드(Builds/SteamBench). 이름을 잠깐 NemoBench로 바꿔 세이브 · PlayerPrefs가 이 PC의 본 게임 것과 섞이지 않는다.</summary>
    [MenuItem("Tools/Steam/확인용 개발 빌드")]
    public static string BuildBench()
    {
        string name = PlayerSettings.productName;
        try
        {
            PlayerSettings.productName = "NemoBench";
            UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.BuildPlayerContent(out var content);
            if (!string.IsNullOrEmpty(content.Error)) return "error: Addressables " + content.Error;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = BuildScenes(),
                locationPathName = "Builds/SteamBench/NemoBench.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development,
            });
            return $"빌드 {report.summary.result}, 에러 {report.summary.totalErrors}, {report.summary.totalSize / 1048576}MB, {report.summary.totalTime.TotalSeconds:0}초";
        }
        finally
        {
            PlayerSettings.productName = name;
            AssetDatabase.SaveAssets();
        }
    }

    /// <summary>출시용 빌드(Builds/SteamRelease, Development 끔). 들어간 파일 목록은 Temp/release_assets.csv. 실행하면 이 PC의 진짜 세이브를 쓴다.</summary>
    [MenuItem("Tools/Steam/출시용 빌드")]
    public static string BuildRelease() => Release(PlayerSettings.productName, "Builds/SteamRelease/NemoExpedition.exe", null);

    /// <summary>출시용과 설정이 같고 자동 점검(SteamSelfTest)만 더한 빌드. 세이브가 섞이지 않게 이름이 NemoReleaseTest다.</summary>
    public static string BuildReleaseTest() => Release("NemoReleaseTest", "Builds/SteamReleaseTest/NemoReleaseTest.exe", new[] { "STEAM_SELFTEST" });

    /// <summary>오프라인 판이라 게임이 유니티 서버(분석 · 하드웨어 통계 · 광고)에 접속하지 않게 한다. 모바일판에서 켜져 있던 설정이다.</summary>
    public static string TurnOffUnityServices()
    {
        var connect = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/UnityConnectSettings.asset")[0]);
        foreach (var key in new[] { "m_Enabled", "CrashReportingSettings.m_Enabled", "UnityPurchasingSettings.m_Enabled", "UnityAnalyticsSettings.m_Enabled",
                     "UnityAnalyticsSettings.m_InitializeOnStartup", "UnityAdsSettings.m_Enabled", "UnityAdsSettings.m_InitializeOnStartup", "PerformanceReportingSettings.m_Enabled" })
            connect.FindProperty(key).boolValue = false;
        connect.ApplyModifiedPropertiesWithoutUndo();
        var player = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        player.FindProperty("submitAnalytics").boolValue = false;
        player.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        return "유니티 서버 접속 끔";
    }

    private static string Release(string product, string path, string[] defines)
    {
        TurnOffUnityServices();
        string name = PlayerSettings.productName;
        try
        {
            PlayerSettings.productName = product;
            UnityEditor.AddressableAssets.Settings.ProjectConfigData.GenerateBuildLayout = true; // Library/com.unity.addressables/buildlayout.json
            UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.BuildPlayerContent(out var content);
            if (!string.IsNullOrEmpty(content.Error)) return "error: Addressables " + content.Error;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = BuildScenes(),
                locationPathName = path,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.CleanBuildCache,
                extraScriptingDefines = defines,
            });
            var lines = report.packedAssets.SelectMany(p => p.contents.Select(c => (p.shortPath, c.sourceAssetPath, c.type.Name, c.packedSize)))
                .GroupBy(x => (x.shortPath, x.sourceAssetPath, x.Name)).Select(g => (g.Key, size: g.Sum(x => (long)x.packedSize))).OrderByDescending(x => x.size)
                .Select(x => $"{x.size},{x.Key.Name},{x.Key.shortPath},\"{x.Key.sourceAssetPath}\"");
            System.IO.File.WriteAllLines("Temp/release_assets.csv", new[] { "bytes,type,file,asset" }.Concat(lines));
            string dir = System.IO.Path.GetDirectoryName(path);
            foreach (var d in System.IO.Directory.GetDirectories(dir, "*DoNotShip")) System.IO.Directory.Delete(d, true); // 크래시 분석용, 배포하지 않는 폴더
            return $"빌드 {report.summary.result}, 에러 {report.summary.totalErrors}, {report.summary.totalSize / 1048576}MB, {report.summary.totalTime.TotalSeconds:0}초";
        }
        finally
        {
            PlayerSettings.productName = name;
            AssetDatabase.SaveAssets();
        }
    }

    // 게임 코드가 부르지 않는 개발 도구 DLL은 출시 빌드에서 뺀다.
    private class SkipDevAssemblies : UnityEditor.Build.IFilterBuildAssemblies
    {
        private static readonly string[] Skip = { "MCPForUnity", "Unity.Recorder", "Unity.MemoryProfiler", "Unity.VisualScripting" };
        public int callbackOrder => 0;
        public string[] OnFilterAssemblies(BuildOptions options, string[] assemblies) =>
            (options & BuildOptions.Development) != 0 ? assemblies
                : assemblies.Where(a => !Skip.Any(s => System.IO.Path.GetFileName(a).StartsWith(s))).ToArray();
    }

    // 개발 빌드는 스팀 밖에서 바로 켜도 붙도록 steam_appid.txt를 실행 파일 옆에 둔다. 출시 빌드에는 넣지 않는다(스팀이 번호를 준다).
    private class CopyAppId : UnityEditor.Build.IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;
        public void OnPostprocessBuild(UnityEditor.Build.Reporting.BuildReport report)
        {
            var s = report.summary;
            if (s.platform != BuildTarget.StandaloneWindows64 || (s.options & BuildOptions.Development) == 0) return;
            System.IO.File.Copy("steam_appid.txt", System.IO.Path.Combine(System.IO.Path.GetDirectoryName(s.outputPath), "steam_appid.txt"), true);
        }
    }
}
