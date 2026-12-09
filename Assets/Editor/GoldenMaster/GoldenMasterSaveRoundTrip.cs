using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 세이브 형식 왕복 검사. fixture 세이브의 최상위 키마다, 게임이 그 키를 읽을 때 쓰는 C# 타입으로
/// 역직렬화했다가 게임과 같은 JsonSerializer로 다시 직렬화해서 원본 JSON과 같은지 본다.
/// 게임 로직은 끼지 않으므로, 세이브 클래스의 필드 이름·타입을 바꿨을 때 유저 데이터가 깨지는지 확인할 수 있다.
/// 로비까지 들어가서 DB가 모두 키를 읽은 뒤에 실행해야 한다.
/// </summary>
public static class GoldenMasterSaveRoundTrip
{
    [MenuItem("Tools/Golden Master/6. 세이브 왕복 검사 (로비에서)")]
    private static void RunFromMenu()
    {
        if (!Application.isPlaying || !GoldenMasterFixture.IsActive || SaveDataManager.Instance == null)
        {
            EditorUtility.DisplayDialog("Golden Master", "Fixture를 설정하고 플레이해서 로비에 들어간 뒤 실행해 주세요.", "확인");
            return;
        }
        string reportPath = WriteReport(out int diffKeys, out _);
        Debug.Log($"[GoldenMaster] 세이브 왕복 검사: 차이 있는 키 {diffKeys}개. 보고서: {reportPath}");
        EditorUtility.RevealInFinder(reportPath);
    }

    /// <summary>
    /// 지금 플레이에서 게임이 읽은 세이브 키 → C# 타입 표를 GoldenMaster/save_types.json에 더한다.
    /// 플레이 없이 도는 EditMode 세이브 왕복 테스트(SaveRoundTripTests)가 이 표를 쓴다.
    /// </summary>
    internal static void UpdateTypeMap()
    {
        var saveDatas = (IDictionary)typeof(SaveDataManager)
            .GetField("_saveDatas", BindingFlags.NonPublic | BindingFlags.Instance)
            .GetValue(SaveDataManager.Instance);
        string path = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "GoldenMaster", "save_types.json");
        var map = File.Exists(path) ? JObject.Parse(File.ReadAllText(path)) : new JObject();
        foreach (DictionaryEntry entry in saveDatas)
        {
            Type type = entry.Value.GetType();
            map[(string)entry.Key] = type.FullName + ", " + type.Assembly.GetName().Name;
        }
        var sorted = new JObject(map.Properties().OrderBy(p => p.Name, StringComparer.Ordinal));
        File.WriteAllText(path, sorted.ToString(Formatting.Indented), new UTF8Encoding(false));
    }

    /// <summary>검사 보고서를 dumps/roundtrip_*.txt로 쓰고 경로를 돌려준다. diffKeys는 왕복 후 값이 달라진 키 수, okKeys는 같은 키 수.</summary>
    internal static string WriteReport(out int diffKeys, out int okKeys)
    {
        var saveDatas = (IDictionary)typeof(SaveDataManager)
            .GetField("_saveDatas", BindingFlags.NonPublic | BindingFlags.Instance)
            .GetValue(SaveDataManager.Instance);
        var serializer = (JsonSerializer)typeof(SaveDataManager)
            .GetField("_jsonSerializer", BindingFlags.NonPublic | BindingFlags.Static)
            .GetValue(null);

        JObject original = JObject.Parse(File.ReadAllText(GoldenMasterFixture.FixturePath));

        var report = new StringBuilder();
        var diffLines = new StringBuilder();
        diffKeys = 0;
        okKeys = 0;
        int addedFields = 0;

        foreach (var property in original.Properties().OrderBy(p => p.Name, StringComparer.Ordinal))
        {
            if (!saveDatas.Contains(property.Name)) continue;
            Type type = saveDatas[property.Name].GetType();

            string diff;
            try
            {
                object value = property.Value.ToObject(type, serializer);
                JToken roundTrip = JToken.FromObject(value, serializer);
                diff = Diff(property.Value, roundTrip, property.Name, ref addedFields);
            }
            catch (Exception e)
            {
                diff = $"{property.Name}: 예외 {e.GetType().Name}: {e.Message}\n";
            }

            if (string.IsNullOrEmpty(diff))
            {
                okKeys++;
            }
            else
            {
                diffKeys++;
                diffLines.AppendLine($"[{property.Name}] ({type.Name})");
                diffLines.Append(diff);
            }
        }

        var notLoaded = original.Properties().Select(p => p.Name).Where(k => !saveDatas.Contains(k)).OrderBy(k => k, StringComparer.Ordinal).ToList();
        var notInSave = saveDatas.Keys.Cast<string>().Where(k => original.Property(k) == null).OrderBy(k => k, StringComparer.Ordinal).ToList();

        report.AppendLine($"fixture: {Path.GetFileName(GoldenMasterFixture.FixturePath)}");
        report.AppendLine($"왕복 결과: 같음 {okKeys}개, 차이 {diffKeys}개 (기존 값이 바뀌거나 사라진 키)");
        report.AppendLine($"원본에 없어서 기본값으로 채워진 필드 {addedFields}개 (나중 버전에서 추가된 필드, 손실 아님)");
        report.AppendLine($"게임이 읽지 않은 키 {notLoaded.Count}개: {string.Join(", ", notLoaded)}");
        report.AppendLine($"세이브에 없어서 기본값으로 만든 키 {notInSave.Count}개: {string.Join(", ", notInSave)}");
        report.AppendLine();
        report.Append(diffLines);

        Directory.CreateDirectory(GoldenMasterMenu.OutputDirectory);
        string fixtureName = Path.GetFileNameWithoutExtension(GoldenMasterFixture.FixturePath);
        string path = Path.Combine(GoldenMasterMenu.OutputDirectory, $"roundtrip_{fixtureName}_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        File.WriteAllText(path, report.ToString(), new UTF8Encoding(false));
        return path;
    }

    /// <summary>객체 속성 순서는 무시하고 값만 비교한다. 기존 값이 바뀌거나 사라진 경로 목록을 돌려준다.</summary>
    private static string Diff(JToken before, JToken after, string rootPath, ref int addedFields)
    {
        var beforeValues = new Dictionary<string, string>();
        var afterValues = new Dictionary<string, string>();
        GoldenMasterMenu.FlattenToken(before, rootPath, beforeValues);
        GoldenMasterMenu.FlattenToken(after, rootPath, afterValues);

        var builder = new StringBuilder();
        foreach (string key in beforeValues.Keys.Union(afterValues.Keys).OrderBy(k => k, StringComparer.Ordinal))
        {
            beforeValues.TryGetValue(key, out string b);
            afterValues.TryGetValue(key, out string a);
            if (b == a) continue;
            // 원본에 없던 필드가 기본값으로 생긴 것(나중 버전에서 추가된 필드)은 데이터 손실이 아니므로 따로 센다.
            if (b == null)
            {
                if (!IsEditorOnlyProperty(key)) addedFields++;
                continue;
            }
            builder.AppendLine($"  {key}\n    원본: {b}\n    왕복: {a ?? "(없음)"}");
        }
        return builder.ToString();
    }

    /// <summary>
    /// 에디터에서 Vector2Int 등을 직렬화하면 읽기 전용 속성(magnitude, sqrMagnitude)까지 나온다.
    /// 실제 서버 세이브에는 없고(빌드에서는 빠짐), 읽을 때는 무시되므로 왕복 차이로 치지 않는다.
    /// </summary>
    private static bool IsEditorOnlyProperty(string key)
    {
        return key.EndsWith(".magnitude", StringComparison.Ordinal)
            || key.EndsWith(".sqrMagnitude", StringComparison.Ordinal)
            || key.EndsWith(".normalized", StringComparison.Ordinal) || key.Contains(".normalized.");
    }
}
