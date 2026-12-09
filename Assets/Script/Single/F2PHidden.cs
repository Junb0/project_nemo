using UnityEngine;

// 스팀판 2단계: F2P 기능(가챠 · 상점 · 패스 · 출석 · VIP · 장비 · 마을 등)의 진입 버튼에 붙인다. 켜지면 바로 꺼진다.
// 목록과 다시 붙이는 방법은 docs/steam/PLAN.md 2단계 표, 도구는 Assets/Editor/Tools/SteamF2PButtons.cs.
public class F2PHidden : MonoBehaviour
{
    private void OnEnable()
    {
        if (F2PCut.Enabled) gameObject.SetActive(false);
    }
}
