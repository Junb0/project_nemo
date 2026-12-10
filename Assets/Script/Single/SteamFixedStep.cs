using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// 스팀판 배속 고정 간격(docs/steam/PLAN.md 2-12, decisions 30).
// 공격 · 쿨타임 · 투사체가 프레임 단위라 배속이나 낮은 프레임으로 한 프레임의 게임 시간이 길어지면 유닛 DPS가 달라진다(decisions 23).
// 전투 중에는 한 프레임의 게임 시간을 늘 1/60초로 고정하고, 배속은 프레임을 더 많이 돌려서 낸다(×1.5 = 초당 90프레임, ×2 = 120프레임).
// PC가 그만큼 못 돌리면 게임이 느려질 뿐 전투 결과는 같다. ×2에서는 두 프레임에 한 번만 그려 그래픽 부담은 ×1과 비슷하다.
[DefaultExecutionOrder(-10000)]
public class SteamFixedStep : MonoBehaviour
{
    public const float FPS = 60f;
    private const string STAGE_SCENE = "StageTest";

    /// <summary>시간을 스스로 다루는 도구(밸런스 테스트)가 켜면 손대지 않는다.</summary>
    public static bool Suspended;

    private float appliedScale; // 지금 맞춰 둔 배속. 0이면 안 걸림
    private int savedVSync;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        Suspended = false;
        if (!SteamMode.Enabled) return;
        DontDestroyOnLoad(new GameObject("SteamFixedStep", typeof(SteamFixedStep)));
    }

    private void Update()
    {
        float scale = !Suspended && SceneManager.GetSceneByName(STAGE_SCENE).isLoaded ? Time.timeScale : 0f;
        if (scale > 0f) Time.captureDeltaTime = 1f / (FPS * scale); // 게임 시간 간격 = captureDeltaTime × timeScale = 1/60
        if (scale == appliedScale) return;

        if (appliedScale == 0f) savedVSync = QualitySettings.vSyncCount;
        appliedScale = scale;
        if (scale > 0f)
        {
            QualitySettings.vSyncCount = 0; // 60Hz 모니터에서 120프레임을 못 돌게 막지 않도록
            Application.targetFrameRate = Mathf.RoundToInt(FPS * scale);
            OnDemandRendering.renderFrameInterval = Mathf.Max(1, Mathf.FloorToInt(scale));
        }
        else Release();
    }

    private void Release()
    {
        if (!Suspended) Time.captureDeltaTime = 0f;
        QualitySettings.vSyncCount = savedVSync;
        Application.targetFrameRate = (int)FPS;
        OnDemandRendering.renderFrameInterval = 1;
    }

    private void OnDestroy()
    {
        if (appliedScale > 0f) Release();
    }
}
