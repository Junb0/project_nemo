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
/// 스테이지 결과 처리 덤프. 스테이지 안에서 실제 클리어 처리(StageFlowController.OpenStageClear)와
/// 실패 처리(OpenStageFail)를 차례로 실행하고, 결과 화면에 넘어가는 값(경험치·레벨 변화, 보상 목록)과
/// 아이템 변화량을 기록한다. 보상 난수는 고정 시드로 굴린다.
/// 세 fixture 모두 1-1이 이미 클리어되어 있어 진행 저장과 랭킹 등록은 일어나지 않는다. 덤프 후에는 플레이를 멈춘다.
/// </summary>
public static class GoldenMasterResultDump
{
    private const int RANDOM_SEED = 20261018;

    [MenuItem("Tools/Golden Master/8. 결과 처리 덤프 (스테이지 안에서)")]
    private static void RunFromMenu()
    {
        if (!Application.isPlaying || !GoldenMasterFixture.IsActive || UnityEngine.Object.FindFirstObjectByType<StageFlowController>() == null)
        {
            EditorUtility.DisplayDialog("Golden Master", "Fixture를 설정하고 플레이해서 스테이지에 들어간 뒤 실행해 주세요.", "확인");
            return;
        }
        EditorUtility.RevealInFinder(WriteResultDump());
    }

    internal static string WriteResultDump()
    {
        var flow = UnityEngine.Object.FindFirstObjectByType<StageFlowController>();
        var panel = UnityEngine.Object.FindFirstObjectByType<StageResultPanel>(FindObjectsInactive.Include);
        if (flow == null || panel == null) throw new InvalidOperationException("스테이지를 찾지 못했습니다.");

        var root = new JObject
        {
            ["meta"] = GoldenMasterMenu.BuildMeta(),
            ["stage"] = new JObject
            {
                ["stageType"] = NormalStageSystem.STAGE_TYPE.ToString(),
                ["world"] = NormalStageSystem.GetStageWorld(),
                ["level"] = NormalStageSystem.GetStageLevel(),
                ["rewardKey"] = StageFlowController.REWARD_KEY,
            },
        };
        // 클리어를 먼저 한다. 실패 처리는 REWARD_KEY를 바꾸기 때문이다.
        root["clear"] = Run(flow, panel, true);
        root["fail"] = Run(flow, panel, false);

        Directory.CreateDirectory(GoldenMasterMenu.OutputDirectory);
        string fixtureName = Path.GetFileNameWithoutExtension(GoldenMasterFixture.FixturePath);
        string path = Path.Combine(GoldenMasterMenu.OutputDirectory, $"result_{fixtureName}_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        File.WriteAllText(path, root.ToString(Formatting.Indented), new UTF8Encoding(false));
        Debug.Log($"[GoldenMaster] 결과 처리 덤프 완료: {path}");
        return path;
    }

    private static JObject Run(StageFlowController flow, StageResultPanel panel, bool isClear)
    {
        var flags = BindingFlags.NonPublic | BindingFlags.Instance;
        typeof(StageFlowController).GetField("isFlowEnd", flags).SetValue(flow, false);

        Dictionary<int, string> before = SnapshotItems();
        UnityEngine.Random.InitState(RANDOM_SEED);
        if (isClear) flow.OpenStageClear(); else flow.OpenStageFail();
        Dictionary<int, string> after = SnapshotItems();

        var format = (StageResultPanel.ResultFormat)typeof(StageResultPanel).GetField("resultFormat", flags).GetValue(panel);
        var units = new JArray();
        if (format.unitFormats != null)
        {
            foreach (var unit in format.unitFormats)
            {
                units.Add(new JObject
                {
                    ["unitID"] = unit.unitID,
                    ["preLevel"] = unit.preLevel,
                    ["preExp"] = unit.preExp,
                    ["postLevel"] = unit.postLevel,
                    ["postExp"] = unit.postExp,
                    ["totalDealt"] = unit.totalDealt,
                });
            }
        }
        var rewards = new JArray();
        if (format.rewardItems != null)
        {
            foreach (var reward in format.rewardItems)
                rewards.Add($"{reward.Key}:{reward.Value.value}");
        }
        var itemChanges = new JObject();
        foreach (int id in before.Keys.Union(after.Keys).OrderBy(id => id))
        {
            before.TryGetValue(id, out string b);
            after.TryGetValue(id, out string a);
            if (b != a) itemChanges[id.ToString(CultureInfo.InvariantCulture)] = $"{b ?? "(없음)"} -> {a ?? "(없음)"}";
        }

        return new JObject
        {
            ["isClear"] = format.isClear,
            ["rewardKey"] = StageFlowController.REWARD_KEY,
            ["player"] = $"{format.prePlayerLevel}/{format.prePlayerExp} -> {format.postPlayerLevel}/{format.postPlayerExp}",
            ["units"] = units,
            ["rewardItems"] = rewards,
            ["itemChanges"] = itemChanges,
        };
    }

    private static Dictionary<int, string> SnapshotItems()
    {
        return DatabaseCenter.Get<ItemsDB>().GetAllItems()
            .ToDictionary(kv => kv.Key, kv => kv.Value.value.ToString());
    }
}
