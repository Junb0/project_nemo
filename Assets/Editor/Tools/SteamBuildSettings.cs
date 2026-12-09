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
}
