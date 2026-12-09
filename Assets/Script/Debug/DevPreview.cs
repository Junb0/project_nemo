#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;

/// <summary>
/// 에디터 전용 미리보기 모드(메뉴 Tools/Dev). 켜면 출시 전 이벤트(차원 콜로세움 18, 검투사 패스 19)의 기간을
/// 표(event_list.csv)를 바꾸지 않고 '어제부터 3주'로 연다. 빌드에는 들어가지 않는다. 설정은 EditorPrefs라 이 PC의 에디터에만 적용된다.
/// </summary>
public static class DevPreview
{
    private const string KEY = "DevPreview.On";
    public static readonly HashSet<int> PreviewEventIds = new HashSet<int> { 18, 19 };

    public static bool IsOn
    {
        get => EditorPrefs.GetBool(KEY, false);
        set => EditorPrefs.SetBool(KEY, value);
    }
}
#endif
