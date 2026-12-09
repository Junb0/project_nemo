using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 리팩토링 전후 스탯이 완전히 같은지 확인하기 위한 도구.
/// 1) 유저 세이브(fixture)를 선택하고 LoginScene부터 플레이하면 그 세이브로 게임이 뜬다.
/// 2) 로비까지 들어간 뒤 덤프하면 모든 네모의 최종 스탯과 전투력이 파일로 기록된다.
/// 3) 리팩토링 전 덤프와 후 덤프를 비교한다. float는 비트 단위로 비교한다.
/// </summary>
public static class GoldenMasterMenu
{
    private const string MENU_ROOT = "Tools/Golden Master/";

    internal static string OutputDirectory =>
        Path.Combine(Directory.GetParent(Application.dataPath).FullName, "GoldenMaster", "dumps");

    [MenuItem(MENU_ROOT + "1. Fixture 세이브 선택")]
    private static void SelectFixture()
    {
        string path = EditorUtility.OpenFilePanel("유저 세이브(JSON) 선택", GoldenMasterFixture.FixturePath, "");
        if (string.IsNullOrEmpty(path)) return;

        GoldenMasterFixture.FixturePath = path;
        EditorUtility.DisplayDialog("Golden Master",
            $"Fixture 설정됨:\n{path}\n\n" +
            "LoginScene부터 플레이하면 이 세이브로 시작합니다.\n" +
            "클라우드 업로드와 ShowUserData 쓰기는 막혀 있지만, 랭킹 등록 같은 다른 서버 쓰기는 막혀 있지 않습니다.\n" +
            "반드시 테스트 계정으로 로그인하고, 로비에서 덤프만 한 뒤 플레이를 멈춰 주세요.",
            "확인");
    }

    [MenuItem(MENU_ROOT + "Fixture 해제")]
    private static void ClearFixture()
    {
        GoldenMasterFixture.FixturePath = "";
        EditorUtility.DisplayDialog("Golden Master", "Fixture를 해제했습니다. 다음 플레이부터 원래 계정 세이브를 씁니다.", "확인");
    }

    [MenuItem(MENU_ROOT + "Fixture 해제", true)]
    private static bool ClearFixtureValidate() => GoldenMasterFixture.IsActive;

    [MenuItem(MENU_ROOT + "2. 네모 스탯 덤프 (플레이 중)")]
    private static void DumpNemoStats()
    {
        if (!Application.isPlaying)
        {
            EditorUtility.DisplayDialog("Golden Master", "플레이 중에 로비까지 들어간 뒤 실행해 주세요.", "확인");
            return;
        }
        if (!GoldenMasterFixture.IsActive)
        {
            EditorUtility.DisplayDialog("Golden Master", "Fixture가 설정되어 있지 않습니다. 실제 계정 데이터는 덤프하지 않습니다.", "확인");
            return;
        }
        if (DatabaseCenter.Get<NemoInfoDatabase>() == null)
        {
            EditorUtility.DisplayDialog("Golden Master", "DB가 아직 로드되지 않았습니다. 로비까지 들어간 뒤 실행해 주세요.", "확인");
            return;
        }

        string outputPath = WriteNemoStatDump();
        EditorUtility.RevealInFinder(outputPath);
    }

    /// <summary>플레이 중 fixture로 로비에 들어간 상태에서 아웃게임 스탯을 덤프하고 파일 경로를 돌려준다.</summary>
    internal static string WriteNemoStatDump()
    {
        var nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        if (nemoInfoDatabase == null) throw new InvalidOperationException("DB가 아직 로드되지 않았습니다.");

        var root = new JObject
        {
            ["meta"] = BuildMeta(),
            ["outGameValues"] = DumpOutGameValues(),
            ["nemos"] = DumpNemos(nemoInfoDatabase),
        };

        Directory.CreateDirectory(OutputDirectory);
        string fixtureName = Path.GetFileNameWithoutExtension(GoldenMasterFixture.FixturePath);
        string outputPath = Path.Combine(OutputDirectory, $"{fixtureName}_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        File.WriteAllText(outputPath, root.ToString(Formatting.Indented), new UTF8Encoding(false));

        Debug.Log($"[GoldenMaster] 덤프 완료: {outputPath}");
        return outputPath;
    }

    [MenuItem(MENU_ROOT + "3. 덤프 두 개 비교")]
    private static void CompareDumps()
    {
        string before = EditorUtility.OpenFilePanel("리팩토링 전 덤프", OutputDirectory, "json");
        if (string.IsNullOrEmpty(before)) return;
        string after = EditorUtility.OpenFilePanel("리팩토링 후 덤프", OutputDirectory, "json");
        if (string.IsNullOrEmpty(after)) return;

        int diffCount = CompareFiles(before, after, out int valueCount, out string report);

        string reportPath = Path.ChangeExtension(after, ".diff.txt");
        File.WriteAllText(reportPath, diffCount == 0 ? "차이 없음\n" : report, new UTF8Encoding(false));

        if (diffCount == 0)
        {
            Debug.Log($"[GoldenMaster] 차이 없음 ({valueCount}개 값 비교)");
            EditorUtility.DisplayDialog("Golden Master", $"차이 없음\n{valueCount}개 값이 완전히 같습니다.", "확인");
        }
        else
        {
            Debug.LogError($"[GoldenMaster] 차이 {diffCount}개. 보고서: {reportPath}\n{report}");
            EditorUtility.DisplayDialog("Golden Master", $"차이 {diffCount}개\n보고서: {reportPath}", "확인");
        }
    }

    /// <summary>두 덤프를 meta를 빼고 값 단위로 비교한다. 차이 개수를 돌려주고, report에 차이 목록을 담는다.</summary>
    internal static int CompareFiles(string before, string after, out int valueCount, out string report)
    {
        var beforeValues = Flatten(JObject.Parse(File.ReadAllText(before)));
        var afterValues = Flatten(JObject.Parse(File.ReadAllText(after)));

        var builder = new StringBuilder();
        int diffCount = 0;
        foreach (string key in beforeValues.Keys.Union(afterValues.Keys).OrderBy(k => k, StringComparer.Ordinal))
        {
            beforeValues.TryGetValue(key, out string b);
            afterValues.TryGetValue(key, out string a);
            if (b == a) continue;

            diffCount++;
            builder.AppendLine($"{key}\n  전: {b ?? "(없음)"}\n  후: {a ?? "(없음)"}");
        }

        valueCount = beforeValues.Count;
        report = builder.ToString();
        return diffCount;
    }

    internal static JObject BuildMeta()
    {
        var meta = new JObject
        {
            ["fixture"] = Path.GetFileName(GoldenMasterFixture.FixturePath),
            ["appVersion"] = Application.version,
            ["unityVersion"] = Application.unityVersion,
            ["dumpedAtLocal"] = DateTime.Now.ToString("o", CultureInfo.InvariantCulture),
        };
        try
        {
            meta["clockNow"] = Clock.Now.ToString("o", CultureInfo.InvariantCulture);
        }
        catch (Exception e)
        {
            meta["clockNow"] = "error: " + e.Message;
        }
        return meta;
    }

    private static JObject DumpOutGameValues()
    {
        var result = new JObject();
        var outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        if (outGameValueDatabase == null) return result;

        foreach (OutGameValueDatabase.OutGameValueType type in Enum.GetValues(typeof(OutGameValueDatabase.OutGameValueType)))
        {
            var value = outGameValueDatabase.GetValue(type);
            result[type.ToString()] = $"{FormatFloat(value.value1)} / {FormatFloat(value.value2)} / {FormatFloat(value.value3)}";
        }
        return result;
    }

    private static JObject DumpNemos(NemoInfoDatabase nemoInfoDatabase)
    {
        var result = new JObject();
        var userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        foreach (int nemoId in nemoInfoDatabase.NemoInfoDataDic.Keys.OrderBy(id => id))
        {
            var entry = new JObject();
            try
            {
                entry["level"] = userNemoDB.GetLevel(nemoId);
                entry["grade"] = userNemoDB.GetNemoGrade(nemoId);
                entry["power"] = NemoStatGetter.GetTotalPower(nemoId);
                entry["stat"] = DumpStatData(NemoStatGetter.GetNemoStatData(nemoId));
            }
            catch (Exception e)
            {
                entry["error"] = e.GetType().Name + ": " + e.Message;
            }
            result[nemoId.ToString(CultureInfo.InvariantCulture)] = entry;
        }
        return result;
    }

    internal static JObject DumpStatData(NemoInfoDatabase.NemoStatData statData)
    {
        var result = new JObject();
        object boxed = statData;
        foreach (FieldInfo field in typeof(NemoInfoDatabase.NemoStatData)
                     .GetFields(BindingFlags.Public | BindingFlags.Instance)
                     .OrderBy(f => f.Name, StringComparer.Ordinal))
        {
            object value = field.GetValue(boxed);
            switch (value)
            {
                case float f:
                    result[field.Name] = FormatFloat(f);
                    break;
                case float[] array:
                    result[field.Name] = new JArray(array.Select(FormatFloat));
                    break;
                case null:
                    result[field.Name] = null;
                    break;
                default:
                    result[field.Name] = Convert.ToString(value, CultureInfo.InvariantCulture);
                    break;
            }
        }
        return result;
    }

    /// <summary>사람이 읽을 값과 정확한 비트를 같이 남긴다. 비교는 이 문자열 그대로 한다.</summary>
    internal static string FormatFloat(float value)
    {
        int bits = BitConverter.ToInt32(BitConverter.GetBytes(value), 0);
        return value.ToString("R", CultureInfo.InvariantCulture) + " (0x" + bits.ToString("X8") + ")";
    }

    /// <summary>meta를 제외한 모든 값을 "경로 → 문자열"로 펼친다.</summary>
    private static Dictionary<string, string> Flatten(JObject root)
    {
        var values = new Dictionary<string, string>();
        foreach (var property in root.Properties())
        {
            if (property.Name == "meta") continue;
            FlattenToken(property.Value, property.Name, values);
        }
        return values;
    }

    internal static void FlattenToken(JToken token, string path, Dictionary<string, string> values)
    {
        switch (token)
        {
            case JObject obj:
                foreach (var property in obj.Properties())
                    FlattenToken(property.Value, path + "." + property.Name, values);
                break;
            case JArray array:
                for (int i = 0; i < array.Count; i++)
                    FlattenToken(array[i], $"{path}[{i}]", values);
                break;
            default:
                values[path] = token.ToString(Formatting.None);
                break;
        }
    }
}
