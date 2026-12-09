using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Unity.EditorCoroutines.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 스테이지 이벤트 점검. 스테이지 안에서 실행하면 Addressables의 "Event/UI/{id}" 이벤트를 하나씩 띄워서
/// 시작 화면 → 선택 화면 → 선택지 버튼 → 진행 화면 → 결과 화면까지 진행하고, 단계마다 에러가 없는지 기록한다.
/// 선택지는 이벤트 클래스에 선언된 Button 필드를 하나씩 눌러 본다.
/// 소스에 BindChanceChoice/BindSureChoice로 연결된 버튼은 기대한 결과 id가 나오는지도 비교한다.
/// 이벤트를 끝내지는 않으므로(보상 적용 안 함) 점검 후에는 플레이를 멈춘다.
/// </summary>
public static class StageEventSmokeTest
{
    private const float TIME_SCALE = 4f;
    private const float START_WAIT = 1.6f;    // 시작 화면 1초 + 여유
    private const float PROGRESS_WAIT = 2.6f; // 진행 화면 2초 + 여유

    private static readonly Regex BindRegex = new Regex(@"Bind(Chance|Sure)Choice\(\s*([\w\.\[\]]+)\s*,\s*(\d+)");

    [MenuItem("Tools/Golden Master/7. 스테이지 이벤트 점검 (스테이지 안에서)")]
    private static void Run()
    {
        var eventUI = UnityEngine.Object.FindFirstObjectByType<StageEventUI>(FindObjectsInactive.Include);
        if (!Application.isPlaying || eventUI == null)
        {
            EditorUtility.DisplayDialog("Golden Master", "플레이해서 스테이지에 들어간 뒤 실행해 주세요.", "확인");
            return;
        }
        EditorCoroutineUtility.StartCoroutineOwnerless(RunAll(eventUI));
    }

    private static IEnumerator RunAll(StageEventUI eventUI)
    {
        var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
        var ids = settings.groups.SelectMany(g => g.entries)
            .Where(e => e.address.StartsWith("Event/UI/"))
            .Select(e => int.TryParse(e.address.Substring("Event/UI/".Length), out int id) ? id : -1)
            .Where(id => id >= 0)
            .OrderBy(id => id)
            .ToList();

        var report = new StringBuilder();
        var errors = new List<string>();
        Application.LogCallback onLog = (condition, stack, type) =>
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            // 스테이지에서 늘 나오는 Unity 렌더링 경고. 이벤트와 무관하다.
            if (condition.StartsWith("Invalid AABB")) return;
            errors.Add(condition.Split('\n')[0]);
        };
        Application.logMessageReceived += onLog;

        float previousTimeScale = Time.timeScale;
        Time.timeScale = TIME_SCALE;
        int okCount = 0, problemCount = 0;
        try
        {
            foreach (int id in ids)
            {
                var flags = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
                StageNormalEvent stageEvent = null;
                try { stageEvent = DatabaseCenter.Get<StageEventInfoDatabase>().GetStageEvent(id) as StageNormalEvent; }
                catch (Exception e) { errors.Add(e.GetType().Name + ": " + e.Message); }
                if (stageEvent == null)
                {
                    report.AppendLine($"[{id}] 이벤트 데이터 없음 (stage_event.csv에 행이 없음)");
                    problemCount++;
                    errors.Clear();
                    continue;
                }

                // 먼저 한 번 띄워서 버튼 목록과 기대값을 얻는다.
                StageEventObjUI probe = Spawn(eventUI, stageEvent, errors);
                if (probe == null)
                {
                    report.AppendLine($"[{id}] 프리팹 생성 실패: {string.Join(" / ", errors)}");
                    problemCount++;
                    errors.Clear();
                    continue;
                }
                Type eventType = probe.GetType();
                Dictionary<string, int> expected = ReadExpectedBindings(probe);
                List<string> buttonNames = GetButtonNames(eventType);
                string mainButton = FindButtonName(probe, probe.GetMainButton());

                var lines = new List<string>();
                bool problem = false;

                foreach (string buttonName in buttonNames)
                {
                    StageEventObjUI obj = buttonName == buttonNames[0] ? probe : Spawn(eventUI, stageEvent, errors);
                    if (obj == null) { lines.Add($"  {buttonName}: 생성 실패"); problem = true; continue; }

                    yield return new EditorWaitForSeconds(START_WAIT / TIME_SCALE + 0.3f);
                    string stateAfterStart = GetState(obj);
                    bool selectActive = GetSelectObject(obj) != null && GetSelectObject(obj).activeSelf;

                    Button button = GetButton(obj, buttonName);
                    if (button == null || !button.gameObject.activeInHierarchy || !button.interactable)
                    {
                        lines.Add($"  {buttonName}: 선택 화면에서 보이지 않음/비활성 (시작 후 상태 {stateAfterStart}, 선택 화면 {(selectActive ? "열림" : "닫힘")})");
                        if (expected.ContainsKey(buttonName)) problem = true;
                        continue;
                    }

                    errors.Clear();
                    try { button.onClick.Invoke(); }
                    catch (Exception e) { errors.Add(e.GetType().Name + ": " + e.Message); }

                    var result = (StageEventResult)typeof(StageEventObjUI).GetField("result", flags).GetValue(obj);
                    string stateAfterClick = GetState(obj);
                    if (stateAfterClick != "Processing")
                    {
                        lines.Add($"  {buttonName}: 누른 뒤 상태 {stateAfterClick} (진행 화면으로 안 감){Errors(errors)}");
                        if (expected.ContainsKey(buttonName) || errors.Count > 0) problem = true;
                        continue;
                    }

                    yield return new EditorWaitForSeconds(PROGRESS_WAIT / TIME_SCALE + 0.3f);
                    string stateAfterProgress = GetState(obj);

                    string expectText = "";
                    if (expected.TryGetValue(buttonName, out int expectedId))
                    {
                        expectText = result.id == expectedId ? $" (기대 id {expectedId} 일치)" : $" (기대 id {expectedId} 불일치!)";
                        if (result.id != expectedId) problem = true;
                    }
                    if (stateAfterProgress != "ResultDisplaying" || errors.Count > 0) problem = true;
                    lines.Add($"  {buttonName}: id={result.id} 성공={result.isSuccess} → {stateAfterProgress}{expectText}{Errors(errors)}");
                }

                foreach (string bound in expected.Keys.Where(k => !buttonNames.Contains(k)))
                {
                    lines.Add($"  {bound}: 소스에서 연결했지만 Button 필드로 찾지 못함(배열 등, 직접 확인 필요)");
                }

                if (problem) problemCount++; else okCount++;
                report.AppendLine($"[{id}] {eventType.Name} {(problem ? "확인 필요" : "정상")} (주 버튼 {mainButton})");
                foreach (string line in lines) report.AppendLine(line);
                errors.Clear();
            }
        }
        finally
        {
            Time.timeScale = previousTimeScale;
            Application.logMessageReceived -= onLog;
        }

        string text = $"이벤트 {ids.Count}개: 정상 {okCount}, 확인 필요 {problemCount}\n\n" + report;
        Directory.CreateDirectory(GoldenMasterMenu.OutputDirectory);
        string path = Path.Combine(GoldenMasterMenu.OutputDirectory, $"events_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        File.WriteAllText(path, text, new UTF8Encoding(false));
        Debug.Log($"[GoldenMaster] 스테이지 이벤트 점검 완료: 정상 {okCount}, 확인 필요 {problemCount}. 보고서: {path}");
    }

    private static StageEventObjUI Spawn(StageEventUI eventUI, StageNormalEvent stageEvent, List<string> errors)
    {
        try
        {
            eventUI.Init(stageEvent);
            return eventUI.stageEventObjUI;
        }
        catch (Exception e)
        {
            errors.Add(e.GetType().Name + ": " + e.Message);
            return null;
        }
    }

    private static List<string> GetButtonNames(Type type)
    {
        var names = new List<string>();
        for (Type t = type; t != null && t != typeof(StageEventObjUI); t = t.BaseType)
        {
            foreach (FieldInfo field in t.GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (field.FieldType == typeof(Button)) names.Add(field.Name);
            }
        }
        return names;
    }

    private static Button GetButton(StageEventObjUI obj, string name)
    {
        FieldInfo field = null;
        for (Type t = obj.GetType(); t != null && field == null; t = t.BaseType)
            field = t.GetField(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        return field?.GetValue(obj) as Button;
    }

    private static string FindButtonName(StageEventObjUI obj, Button button)
    {
        foreach (string name in GetButtonNames(obj.GetType()))
            if (GetButton(obj, name) == button) return name;
        return "?";
    }

    private static Dictionary<string, int> ReadExpectedBindings(StageEventObjUI obj)
    {
        var result = new Dictionary<string, int>();
        var script = MonoScript.FromMonoBehaviour(obj);
        string path = script != null ? AssetDatabase.GetAssetPath(script) : null;
        if (string.IsNullOrEmpty(path)) return result;
        foreach (Match m in BindRegex.Matches(File.ReadAllText(path)))
            result[m.Groups[2].Value] = int.Parse(m.Groups[3].Value);
        return result;
    }

    private static string GetState(StageEventObjUI obj)
    {
        return typeof(StageEventObjUI).GetField("eventState", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(obj).ToString();
    }

    private static GameObject GetSelectObject(StageEventObjUI obj)
    {
        return typeof(StageEventObjUI).GetField("eventSelectObj", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(obj) as GameObject;
    }

    private static string Errors(List<string> errors)
    {
        return errors.Count == 0 ? "" : " 에러: " + string.Join(" / ", errors.Distinct().Take(3));
    }
}
