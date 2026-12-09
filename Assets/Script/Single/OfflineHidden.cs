using UnityEngine;

/// <summary>
/// 스팀판(오프라인)에서 쓰지 않는 온라인 기능의 진입 버튼에 붙인다. 켜지는 순간 다시 끈다(다른 코드가 SetActive(true)를 해도 숨는다).
/// 붙인 곳 목록은 docs/steam/PLAN.md 1-5. 기능 코드를 지울 때 버튼과 함께 이 컴포넌트를 지운다.
/// </summary>
public class OfflineHidden : MonoBehaviour
{
    private void OnEnable()
    {
        if (OfflineMode.Enabled) gameObject.SetActive(false);
    }
}
