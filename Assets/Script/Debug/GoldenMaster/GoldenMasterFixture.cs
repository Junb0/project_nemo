#if UNITY_EDITOR
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 에디터 전용. 유저 세이브 파일(fixture)로 게임을 띄워 리팩토링 전후 스탯을 비교하기 위한 스위치.
/// 활성화되면 클라우드 세이브 다운로드 대신 파일을 읽고, 클라우드 업로드와 ShowUserData 쓰기를 막는다.
/// 빌드에는 포함되지 않는다.
/// </summary>
public static class GoldenMasterFixture
{
    private const string FIXTURE_PATH_KEY = "GoldenMaster.FixturePath";

    public static string FixturePath
    {
        get => EditorPrefs.GetString(FIXTURE_PATH_KEY, "");
        set
        {
            if (string.IsNullOrEmpty(value)) EditorPrefs.DeleteKey(FIXTURE_PATH_KEY);
            else EditorPrefs.SetString(FIXTURE_PATH_KEY, value);
        }
    }

    public static bool IsActive => !string.IsNullOrEmpty(FixturePath);

    // 이번 플레이를 fixture로 시작했는지. 플레이 도중 경로가 지워져도(자동 검증 종료·중단, 해제 메뉴)
    // 그 플레이가 끝날 때까지 fixture 데이터가 실제 계정에 올라가지 않게 막는다. 플레이마다 도메인 리로드로 초기화된다.
    private static bool loadedThisPlay;
    public static bool BlocksServerWrites => IsActive || loadedThisPlay;

    public static bool TryLoad(out JObject data)
    {
        data = null;
        if (!IsActive) return false;

        if (!File.Exists(FixturePath))
        {
            Debug.LogError($"[GoldenMaster] fixture 파일이 없습니다: {FixturePath}");
            return false;
        }

        data = JObject.Parse(File.ReadAllText(FixturePath));
        loadedThisPlay = true;
        Debug.LogWarning($"[GoldenMaster] 클라우드 세이브 대신 fixture로 시작합니다: {FixturePath}");
        return true;
    }
}
#endif
