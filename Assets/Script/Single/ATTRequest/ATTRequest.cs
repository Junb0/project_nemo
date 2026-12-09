using UnityEngine;
using System.Runtime.InteropServices; // ✅ iOS 네이티브 기능 사용
#if UNITY_IOS
using Unity.Advertisement.IosSupport; // ✅ iOS 전용 네임스페이스 (ATT 요청)
using UnityEngine.iOS;
#endif

public class ATTRequest : MonoBehaviour
{
    void Start()
    {
        RequestTrackingPermission();
    }

    void RequestTrackingPermission()
    {
#if UNITY_IOS
        if (ATTrackingStatusBinding.GetAuthorizationTrackingStatus() == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
        {
            ATTrackingStatusBinding.RequestAuthorizationTracking();
            Debug.Log("✅ ATT Request Sent (iOS에서 실행됨)");
        }
        else
        {
            Debug.Log($"🔍 ATT Status: {ATTrackingStatusBinding.GetAuthorizationTrackingStatus()}");
        }
#else
        Debug.Log("⚠️ ATT 요청은 iOS에서만 실행됩니다.");
#endif
    }
}