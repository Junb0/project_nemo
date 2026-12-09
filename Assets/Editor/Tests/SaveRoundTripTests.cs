using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CodeStage.AntiCheat.ObscuredTypes.Converters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// 세이브 형식 왕복 테스트(플레이 없이). Golden Master 메뉴 6과 같은 검사를 EditMode에서 한다.
/// fixture 세이브의 키마다, 게임이 그 키를 읽는 C# 타입(GoldenMaster/save_types.json, 자동 검증이 갱신)으로
/// 역직렬화했다가 다시 직렬화해서 기존 값이 바뀌거나 사라지지 않는지 본다.
/// 세이브 클래스의 필드 이름이나 타입을 바꾸면 여기서 걸린다.
/// </summary>
public class SaveRoundTripTests
{
    private static string Root => Directory.GetParent(Application.dataPath).FullName;

    /// <summary>SaveDataManager와 같은 설정의 직렬화기. 설정이 바뀌면 여기도 맞춘다.</summary>
    private static JsonSerializer CreateGameSerializer()
    {
        var serializer = new JsonSerializer();
        serializer.Converters.Add(new ObscuredTypesNewtonsoftConverter());
        return serializer;
    }

    private static IEnumerable<string> Fixtures()
    {
        return new[] { "top_devil", "mid_2-3", "beginner_1-5" };
    }

    [TestCaseSource(nameof(Fixtures))]
    public void Fixture_RoundTrip_KeepsExistingValues(string fixture)
    {
        string mapPath = Path.Combine(Root, "GoldenMaster", "save_types.json");
        Assume.That(File.Exists(mapPath), "save_types.json이 없다. Golden Master 자동 검증을 한 번 돌리면 생긴다.");
        JObject typeMap = JObject.Parse(File.ReadAllText(mapPath));
        JObject save = JObject.Parse(File.ReadAllText(Path.Combine(Root, "GoldenMaster", "fixtures", fixture + ".json")));
        JsonSerializer serializer = CreateGameSerializer();

        var problems = new List<string>();
        int checkedKeys = 0;
        foreach (var property in save.Properties())
        {
            string typeName = (string)typeMap[property.Name];
            if (typeName == null) continue; // 게임이 읽지 않는 키
            Type type = Type.GetType(typeName);
            if (type == null)
            {
                problems.Add($"{property.Name}: 타입 {typeName}을 찾지 못함(클래스 이름·위치가 바뀌었나?)");
                continue;
            }
            checkedKeys++;
            try
            {
                object value = property.Value.ToObject(type, serializer);
                JToken roundTrip = JToken.FromObject(value, serializer);
                problems.AddRange(ChangedOrLost(property.Value, roundTrip, property.Name));
            }
            catch (Exception e)
            {
                problems.Add($"{property.Name}: {e.GetType().Name}: {e.Message}");
            }
        }

        Assert.Greater(checkedKeys, 0);
        Assert.IsEmpty(problems, string.Join("\n", problems.Take(30)));
    }

    /// <summary>원본에 있던 값이 바뀌거나 사라진 경로. 원본에 없던 필드가 기본값으로 생긴 것은 손실이 아니라서 뺀다.</summary>
    private static IEnumerable<string> ChangedOrLost(JToken before, JToken after, string root)
    {
        var b = new Dictionary<string, string>();
        var a = new Dictionary<string, string>();
        GoldenMasterMenu.FlattenToken(before, root, b);
        GoldenMasterMenu.FlattenToken(after, root, a);
        foreach (var pair in b)
        {
            a.TryGetValue(pair.Key, out string afterValue);
            if (afterValue != pair.Value) yield return $"{pair.Key}: {pair.Value} -> {afterValue ?? "(없음)"}";
        }
    }
}
