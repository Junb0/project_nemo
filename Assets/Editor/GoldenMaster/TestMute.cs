using UnityEditor;

/// <summary>자동 검증 · 자동 플레이 · 밸런스 측정은 소리 없이 돌린다(감독 지시 2026-12-10).
/// 이 도구들은 모두 fixture로 플레이를 시작하므로 그때 Game 뷰 음소거를 켠다. 끝나도 켜 둔다(소리를 들으려면 Game 뷰의 스피커 단추).</summary>
[InitializeOnLoad]
public static class TestMute
{
    static TestMute()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.ExitingEditMode && GoldenMasterFixture.IsActive) EditorUtility.audioMasterMute = true;
        };
    }

    /// <summary>지금 바로 음소거. tools/editor_cmd.sh "run TestMute.Mute"</summary>
    public static string Mute()
    {
        EditorUtility.audioMasterMute = true;
        return "음소거 " + EditorUtility.audioMasterMute;
    }
}
