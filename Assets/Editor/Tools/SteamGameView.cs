using System;
using System.Reflection;
using UnityEditor;

/// <summary>
/// 게임 뷰 해상도를 스팀 기본 창(1920×1080)으로 맞춘다. 가로 전장 확인 · 스크린샷용. 셸: tools/editor_cmd.sh "run SteamGameView.Landscape"
/// </summary>
public static class SteamGameView
{
    [MenuItem("Tools/Dev/게임 뷰 1920x1080")]
    private static void Menu() => Landscape();

    public static string Landscape() => Select(1920, 1080, "Steam 1920x1080");

    public static string Select(int width, int height, string label)
    {
        Assembly asm = typeof(Editor).Assembly;
        Type sizesType = asm.GetType("UnityEditor.GameViewSizes");
        object sizes = typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
        object group = sizesType.GetMethod("GetGroup").Invoke(sizes, new object[] { (int)GameViewSizeGroupType.Standalone });
        Type groupType = group.GetType();
        int total = (int)groupType.GetMethod("GetTotalCount").Invoke(group, null);
        int index = -1;
        for (int i = 0; i < total; i++)
        {
            object size = groupType.GetMethod("GetGameViewSize").Invoke(group, new object[] { i });
            Type st = size.GetType();
            if ((int)st.GetProperty("width").GetValue(size) == width && (int)st.GetProperty("height").GetValue(size) == height &&
                st.GetProperty("sizeType").GetValue(size).ToString() == "FixedResolution") { index = i; break; }
        }
        if (index < 0)
        {
            Type sizeType = asm.GetType("UnityEditor.GameViewSize");
            Type enumType = asm.GetType("UnityEditor.GameViewSizeType");
            object newSize = sizeType.GetConstructor(new[] { enumType, typeof(int), typeof(int), typeof(string) })
                .Invoke(new object[] { Enum.Parse(enumType, "FixedResolution"), width, height, label });
            groupType.GetMethod("AddCustomSize").Invoke(group, new[] { newSize });
            index = (int)groupType.GetMethod("GetTotalCount").Invoke(group, null) - 1;
        }
        Type gameViewType = asm.GetType("UnityEditor.GameView");
        EditorWindow gameView = EditorWindow.GetWindow(gameViewType, false, null, false);
        gameViewType.GetMethod("SizeSelectionCallback", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(gameView, new object[] { index, null });
        return $"ok {width}x{height} (index {index})";
    }
}
