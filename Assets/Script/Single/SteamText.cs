using System.Collections.Generic;
using System.Text;
using UnityEngine;

// 스팀판 문자열 표(docs/steam/PLAN.md 3-3). Resources/SteamText/steam_text.csv의 key · ko · en · en_status.
// 화면 코드는 한국어를 직접 쓰지 않고 SteamText.T("lobby.map")처럼 부른다. 값은 {0} 자리에 넣는다.
// en_status가 "초벌"이면 사람이 아직 안 본 번역이다. 빠진 키 · 남은 한국어는 tools/steam_text_check.py로 찾는다.
public static class SteamText
{
    // 화면 글자와, 게임 표 · 프리팹에서 뽑은 글자(SteamTables).
    private static readonly string[] TABLES = { "SteamText/steam_text", "SteamText/db_text" };
    private const string KEY_LANGUAGE = "steam_language";
    public static readonly string[] Languages = { "ko", "en" };
    public static readonly string[] LanguageNames = { "한국어", "English (draft)" };

    private static Dictionary<string, string[]> table;
    private static Dictionary<string, string> fromKorean;
    private static int language = -1;

    /// <summary>Languages의 번호. 영어가 아직 초벌이라 기본은 한국어다.</summary>
    public static int Language
    {
        get => language >= 0 ? language : language = Mathf.Max(0, System.Array.IndexOf(Languages, PlayerPrefs.GetString(KEY_LANGUAGE, Languages[0])));
        set { language = value; PlayerPrefs.SetString(KEY_LANGUAGE, Languages[value]); SteamTables.ApplyAll(); SteamSprites.Apply(); }
    }

    public static string T(string key)
    {
        if (table == null) Load();
        if (!table.TryGetValue(key, out var row)) { Debug.LogError("[SteamText] 표에 없는 키: " + key); return key; }
        string s = row[Language];
        return s.Length > 0 ? s : row[0]; // 번역이 비면 한국어
    }

    public static bool Has(string key)
    {
        if (table == null) Load();
        return table.ContainsKey(key);
    }

    public static string T(string key, params object[] args) => string.Format(T(key), args);

    /// <summary>프리팹에 박힌 한국어 원문의 영어. 표에 없거나 번역이 비면 null.</summary>
    public static string FromKorean(string ko)
    {
        if (table == null) Load();
        if (fromKorean == null)
        {
            fromKorean = new Dictionary<string, string>();
            foreach (var row in table.Values) 
            {
                if (row[1].Length == 0) continue;
                fromKorean[row[0].Trim()] = row[1];
                // 움직이는 글자(TextAnimator)는 그려질 때 <shake> 같은 표시가 빠진 채로 온다
                fromKorean[System.Text.RegularExpressions.Regex.Replace(row[0], "</?(rainb|shake)>", "").Trim()] = row[1];
            }
        }
        return fromKorean.TryGetValue(ko.Replace("\r", "").Trim(), out string en) ? en : null;
    }

    private static void Load()
    {
        table = new Dictionary<string, string[]>();
        foreach (string path in TABLES)
        {
            var asset = Resources.Load<TextAsset>(path);
            if (asset == null) { Debug.LogError("[SteamText] 표가 없습니다: " + path); continue; }
            var rows = ParseCsv(asset.text);
            for (int i = 1; i < rows.Count; i++)
                if (rows[i].Count >= 3 && rows[i][0].Length > 0) table[rows[i][0]] = new[] { rows[i][1].Replace("\\n", "\n"), rows[i][2].Replace("\\n", "\n") };
        }
    }

    // 따옴표로 감싼 칸 안의 쉼표 · 줄바꿈 · ""까지 읽는 CSV.
    public static List<List<string>> ParseCsv(string text)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var cell = new StringBuilder();
        bool quoted = false;
        text = text.TrimStart('﻿');
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (quoted)
            {
                if (c != '"') cell.Append(c);
                else if (i + 1 < text.Length && text[i + 1] == '"') { cell.Append('"'); i++; }
                else quoted = false;
            }
            else if (c == '"') quoted = true;
            else if (c == ',') { row.Add(cell.ToString()); cell.Clear(); }
            else if (c == '\n') { row.Add(cell.ToString()); cell.Clear(); rows.Add(row); row = new List<string>(); }
            else if (c != '\r') cell.Append(c);
        }
        if (cell.Length > 0 || row.Count > 0) { row.Add(cell.ToString()); rows.Add(row); }
        return rows;
    }
}
