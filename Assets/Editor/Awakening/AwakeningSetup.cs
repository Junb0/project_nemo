using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;

/// <summary>
/// 유닛 각성 표(Table/Nemo/nemo_awakening.csv)를 주소 Table/nemo_awakening으로 등록한다. 기획 docs/units/awakening.md.
/// 각성 유닛을 추가할 때는 표에 행을 넣고 유닛 스크립트에서 NemoAwakening.IsAwakened(this)로 효과를 나누면 된다(이 메뉴는 표를 처음 등록할 때만).
/// </summary>
public static class AwakeningSetup
{
    private const string TablePath = "Assets/Table/Nemo/nemo_awakening.csv";

    [MenuItem("Tools/Awakening/각성 표 주소 등록")]
    public static void RegisterTable()
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        var group = settings.FindGroup("Default Local Group");
        string guid = AssetDatabase.AssetPathToGUID(TablePath);
        if (string.IsNullOrEmpty(guid)) { Debug.LogError("[Awakening] 표 없음 " + TablePath); return; }
        settings.CreateOrMoveEntry(guid, group, false, false).address = "Table/nemo_awakening";
        settings.SetDirty(UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.ModificationEvent.EntryModified, null, true, true);
        AssetDatabase.SaveAssets();
        Debug.Log("[Awakening] 표 주소 등록 완료");
    }
}
