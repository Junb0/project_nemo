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
