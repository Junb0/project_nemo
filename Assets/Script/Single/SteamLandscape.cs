using UnityEngine;

// 스팀판 가로 전장(docs/steam/PLAN.md 2-4). 전투 좌표 · 계산은 세로 그대로 두고 전장 카메라를 90도 돌려 보여 준다.
// 화면에서 아군은 왼쪽, 적은 오른쪽(전장 +y)에서 온다. 똑바로 서 있어야 하는 그림(체력바 · 데미지 숫자)은 SteamUpright를 붙인다.
public static class SteamLandscape
{
    public static bool Enabled => true;

    // 카메라 z 회전. +90이면 전장 +y(적 쪽)가 화면 오른쪽, 전장 -x가 화면 위.
    public const float ROLL = 90f;

    public static Quaternion ViewRotation => Enabled ? Quaternion.Euler(0, 0, ROLL) : Quaternion.identity;

    /// <summary>
    /// 전투 카메라의 직교 크기. portraitSize는 씬 값(4, 1080×1920 세로 기준: 전장 가로 4.5칸 · 세로 8칸).
    /// 모바일: 가로 4.5칸을 지킨다. 가로 전장: 화면 높이에 전장 가로 4.5칸, 화면 너비에 전장 세로 8칸이 다 들어오게.
    /// </summary>
    public static float OrthoSize(float portraitSize)
    {
        float aspect = (float)Screen.width / Screen.height;
        float halfFieldWidth = portraitSize * (1080 / 1920f); // 2.25
        if (!Enabled) return halfFieldWidth / aspect;
        return Mathf.Max(halfFieldWidth, portraitSize / aspect);
    }
}

// 가로 전장에서 화면 기준으로 똑바로 서 있게 한다(카메라와 같은 회전). 위치는 건드리지 않는다.
public class SteamUpright : MonoBehaviour
{
    private void LateUpdate()
    {
        if (SteamLandscape.Enabled) transform.rotation = SteamLandscape.ViewRotation;
    }
}

// 가로 전장에서 유닛 체력바(Namo 자식 2 · 3, 방패 바)를 화면 기준으로 세운다. 위치는 "화면에서 본 유닛 기준 오프셋 = 원래 local 오프셋"으로 둔다.
// 게임이 바꾼 localPosition(방패 바)은 지난번 이 컴포넌트가 쓴 값과 비교해 알아낸다. 자식 순서 · 계산은 건드리지 않는다.
public class SteamHpBarUpright : MonoBehaviour
{
    private Transform[] bars;
    private Vector3[] gameLocal;
    private Vector3[] writtenLocal;

    public void Init(params Transform[] targets)
    {
        bars = targets;
        gameLocal = new Vector3[bars.Length];
        writtenLocal = new Vector3[bars.Length];
        for (int i = 0; i < bars.Length; i++) gameLocal[i] = writtenLocal[i] = bars[i].localPosition;
    }

    private void LateUpdate()
    {
        if (bars == null || !SteamLandscape.Enabled) return;
        Quaternion view = SteamLandscape.ViewRotation;
        for (int i = 0; i < bars.Length; i++)
        {
            Transform b = bars[i];
            if (b == null) continue;
            if (b.localPosition != writtenLocal[i]) gameLocal[i] = b.localPosition; // 게임이 새로 정한 위치
            Transform parent = b.parent;
            // 부모(유닛 또는 테두리) 기준 오프셋을, 화면에서 유닛이 위를 본다고 치고 다시 놓는다.
            Vector3 parentOffsetLocal = parent == transform ? Vector3.zero : (Vector3)(Vector2)parent.localPosition;
            Vector3 offset = view * Vector3.Scale(parentOffsetLocal + gameLocal[i], transform.lossyScale);
            Vector3 world = transform.position + offset;
            world.z = b.position.z;
            b.SetPositionAndRotation(world, view);
            writtenLocal[i] = b.localPosition;
        }
    }
}
