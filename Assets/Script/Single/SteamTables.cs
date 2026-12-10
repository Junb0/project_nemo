using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 스팀판에서 게임 표(유닛 · 유물 · 축복 · 속성 · 이벤트 · 키워드 · 스킬)의 이름 · 설명을 지금 언어로 바꿔 끼운다(docs/steam/PLAN.md 3-3).
// 글자는 Resources/SteamText/db_text.csv에 있고 tools/steam_text_extract.py가 원본 표와 프리팹에서 뽑는다. 원본 표의 글자를 고치면 다시 돌린다.
// 부르는 쪽은 그대로 DB의 name · desc를 읽는다. DB를 등록할 때와 언어를 바꿀 때 불린다.
public static class SteamTables
{
    public static void ApplyAll()
    {
        foreach (var db in DatabaseCenter.GetAll()) Apply(db);
    }

    public static void Apply(Database db)
    {
        if (!SteamMode.Enabled) return;
        switch (db)
        {
            case NemoInfoDatabase d:
                foreach (int id in d.NemoInfoDataDic.Keys.ToList()) { var v = d.NemoInfoDataDic[id]; Set($"unit.{id}.name", s => v.name = s); d.NemoInfoDataDic[id] = v; }
                break;
            case LabTreeInfoDatabase d:
                foreach (int id in d.GetLapTreeIds()) Set($"lab.node.{id}", s => d.GetLabTreeInfo(id).name = s);
                break;
            case NemoNameDatabase d:
                foreach (int id in d.NamoNameDic.Keys.ToList()) { Set($"unit.{id}.name", s => d.NamoNameDic[id] = s); Set($"enemy.{id}.name", s => d.NamoNameDic[id] = s); }
                break;
            case ArtifactInfoDB d:
                foreach (var v in d.ArtifactDic.Values)
                {
                    Set($"artifact.{v.id}.name", s => v.name = s);
                    Set($"artifact.{v.id}.description", s => v.desc = s.Replace("/", "\n"));
                    Set($"artifact.{v.id}.effect_name", s => v.effectName = s);
                    Set($"artifact.{v.id}.effect_desc", s => v.effectDesc = s.Replace("/", "\n"));
                }
                break;
            case BlessingInfoDB d:
                foreach (var v in d.BlessingDic.Values) { Set($"blessing.{v.id}.name", s => v.name = s); Set($"blessing.{v.id}.description", s => v.desc = s); }
                break;
            case TraitInfoDB d:
                foreach (var v in d.TraitDic.Values)
                {
                    Set($"trait.{v.id}.name", s => v.name = s);
                    for (int i = 0; i < v.levelDescription.Count; i++) { int n = i; Set($"trait.{v.id}.desc{n + 1}", s => v.levelDescription[n] = Tuple.Create(v.levelDescription[n].Item1, s)); }
                }
                break;
            case StageEventInfoDatabase d:
                foreach (int id in d.STAGE_EVENT.Keys.ToList()) { var v = d.STAGE_EVENT[id]; Set($"event.{id}.name", s => v.name = s); Set($"event.{id}.desc", s => v.desc = s); d.STAGE_EVENT[id] = v; }
                break;
            case KeywordInfoDB d:
                foreach (var v in d.KeywordDic.Values) { Set($"keyword.{v.id}.name", s => v.name = s); Set($"keyword.{v.id}.desc", s => v.desc = s); Set($"keyword.{v.id}.category", s => v.categoryText = s); }
                break;
            case SkillInfoDatabase d:
                foreach (var v in d.skillScription.Values)
                {
                    string k = $"skill.{v.unit_id}.unit_skill";
                    Set(k + "1_name", s => v.unit_skill1_name = s); Set(k + "1_effect", s => v.unit_skill1_effect = s);
                    Set(k + "2_name", s => v.unit_skill2_name = s); Set(k + "2_effect", s => v.unit_skill2_effect = s);
                    Set(k + "3_name", s => v.unit_skill3_name = s); Set(k + "3_effect", s => v.unit_skill3_effect = s);
                }
                break;
            case NemoTypeInfoDatabase d:
                for (int i = 1; i < d.NemoRaceTypeString.Length; i++) { int n = i; Set($"trait.{n}.name", s => d.NemoRaceTypeString[n] = s); }
                break;
        }
    }

    // 표를 읽는 CSVReader와 같은 바꿈 글자(<br>, <c>).
    private static void Set(string key, Action<string> set)
    {
        if (SteamText.Has(key)) set(SteamText.T(key).Replace("<br>", "\n").Replace("<c>", ","));
    }

    // 프리팹 · 씬에 박힌 한국어: 글자가 그려질 때 원문을 표에서 찾아 영어로 바꾼다. 한국어일 때는 아무것도 하지 않는다.
    private static readonly List<TMP_Text> labels = new List<TMP_Text>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void HookLabels()
    {
        if (!SteamMode.Enabled) return;
        _ = CanvasUpdateRegistry.instance; // 캔버스가 글자를 다 만든 뒤에 불리도록 먼저 등록시킨다
        TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnText);
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnText);
        Canvas.willRenderCanvases -= ReplaceLabels;
        Canvas.willRenderCanvases += ReplaceLabels;
    }

    private static void OnText(UnityEngine.Object o)
    {
        if (SteamText.Language == 0 || !(o is TMP_Text t)) return;
        string s = t.text;
        if (string.IsNullOrEmpty(s)) return;
        foreach (char c in s) if (c >= '가' && c <= '힣') { labels.Add(t); return; }
        if (HasBrokenWord(t)) labels.Add(t);
    }

    private static void ReplaceLabels()
    {
        // 바꾼 글자가 다시 OnText로 들어와 낱말이 잘렸는지 본다(두 번이면 끝난다)
        for (int pass = 0; pass < 2 && labels.Count > 0; pass++)
        {
            var now = labels.ToArray();
            labels.Clear();
            foreach (var t in now)
            {
                if (t == null) continue;
                if (SteamText.FromKorean(t.text) is string en) { t.text = en; t.ForceMeshUpdate(); }
                else if (HasBrokenWord(t)) ShrinkToWords(t);
            }
        }
    }

    // 영어 낱말이 칸보다 길어 중간에서 줄이 바뀌었나("Rewar/ds").
    private static bool HasBrokenWord(TMP_Text t)
    {
        var info = t.textInfo;
        if (info == null || info.lineCount < 2) return false;
        for (int i = 1; i < info.lineCount; i++)
        {
            int a = info.lineInfo[i - 1].lastCharacterIndex, b = info.lineInfo[i].firstCharacterIndex;
            if (b == a + 1 && b < info.characterCount && IsLatin(info.characterInfo[a].character) && IsLatin(info.characterInfo[b].character)) return true;
        }
        return false;
    }

    private static bool IsLatin(char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');

    // 가장 긴 낱말이 한 줄에 들어갈 때까지 글자를 줄인다(원래 크기의 절반까지).
    private static void ShrinkToWords(TMP_Text t)
    {
        if (t.enableAutoSizing)
        {
            float min = t.fontSizeMax * 0.4f;
            if (t.fontSizeMin <= min) return;
            t.fontSizeMin = min;
            t.ForceMeshUpdate();
            return;
        }
        float full = t.fontSize;
        while (HasBrokenWord(t) && t.fontSize > full * 0.5f) { t.fontSize *= 0.93f; t.ForceMeshUpdate(); }
    }
}
