using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>
/// docs/DB_CATALOG.md를 코드에서 다시 만든다. Database 하위 클래스마다 종류(정적 테이블/유저 데이터),
/// 소스 파일, 의존 DB, 읽는 테이블 주소, 세이브 키, 서버 호출 여부, 사용 횟수를 표로 정리한다.
/// DB를 추가·변경하면 다시 실행한다.
/// </summary>
public static class DatabaseCatalogGenerator
{
    private static readonly Regex ReadResourceRegex = new Regex(@"ReadResource\(\s*""([^""]+)""");
    private static readonly Regex SaveKeyRegex = new Regex(@"\.Get<[^>]+>\(\s*""([^""]+)""");
    private static readonly Regex ConstStringRegex = new Regex(@"const\s+string\s+(\w+)\s*=\s*""([^""]+)""");
    private static readonly Regex SaveKeyConstRegex = new Regex(@"\.Get<[^>]+>\(\s*([A-Za-z_]\w*)\s*\)");

    [MenuItem("Tools/Docs/DB 목록 갱신 (docs/DB_CATALOG.md)")]
    public static void Generate()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        string scriptRoot = Path.Combine(Application.dataPath, "Script");
        var files = Directory.GetFiles(scriptRoot, "*.cs", SearchOption.AllDirectories)
            .Where(File.Exists)
            .ToDictionary(p => p, File.ReadAllText);

        var dbTypes = typeof(Database).Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(Database)))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .ToList();

        var rows = new List<string>();
        foreach (Type t in dbTypes)
        {
            var declRegex = new Regex(@"\bclass\s+" + Regex.Escape(t.Name) + @"\b");
            string file = files.Keys.FirstOrDefault(p => declRegex.IsMatch(files[p]));
            string source = file != null ? files[file] : "";
            string relative = file != null ? file.Substring(scriptRoot.Length + 1).Replace('\\', '/') : "?";

            string kind = typeof(WritableDatabase).IsAssignableFrom(t) ? "유저 데이터" : "정적 테이블";
            if (typeof(INotLoadDatabase).IsAssignableFrom(t)) kind += "(자동 로드 안 함)";

            var dependency = t.GetCustomAttribute<DatabaseDependencyAttribute>();
            string deps = dependency != null ? string.Join(", ", dependency.dependencies.Select(d => d.Name)) : "";

            var tables = ReadResourceRegex.Matches(source).Cast<Match>().Select(m => m.Groups[1].Value).Distinct().ToList();

            var consts = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (Match m in ConstStringRegex.Matches(source))
            {
                if (!consts.ContainsKey(m.Groups[1].Value)) consts[m.Groups[1].Value] = m.Groups[2].Value;
            }
            var keys = SaveKeyRegex.Matches(source).Cast<Match>().Select(m => m.Groups[1].Value)
                .Concat(SaveKeyConstRegex.Matches(source).Cast<Match>()
                    .Select(m => consts.TryGetValue(m.Groups[1].Value, out string v) ? v : "(" + m.Groups[1].Value + ")"))
                .Where(k => source.Contains("SaveDataManager"))
                .Distinct().ToList();

            bool server = source.Contains("Backend.") || source.Contains("SendQueue.");
            int uses = files.Values.Sum(s => CountOccurrences(s, "Get<" + t.Name + ">()"));

            rows.Add($"| `{t.Name}` | {kind} | `{relative}` | {Code(tables)} | {Code(keys)} | {deps} | {(server ? "예" : "")} | {uses} |");
        }

        var sb = new StringBuilder();
        sb.AppendLine("# DB 목록");
        sb.AppendLine();
        sb.AppendLine("`Tools > Docs > DB 목록 갱신`이 코드에서 자동으로 만든 문서다. 직접 고치지 말고 다시 생성한다.");
        sb.AppendLine($"마지막 생성: {DateTime.Now:yyyy-MM-dd}. DB {dbTypes.Count}개.");
        sb.AppendLine();
        sb.AppendLine("- 모든 DB는 `DatabaseCenter.Get<T>()`로 꺼낸다. `DatabaseLoader`가 로그인 후 리플렉션으로 전부 만들고 `[DatabaseDependency]` 순서를 지킨다.");
        sb.AppendLine("- **정적 테이블**: CSV/TXT(Addressables 주소)를 생성자에서 읽는다. **유저 데이터**(`WritableDatabase`): 등록될 때 `Load()`가 세이브의 자기 키를 읽는다.");
        sb.AppendLine("- 세이브 키는 코드의 문자열 그대로 JSON 최상위 키다. 키 이름과 필드 이름을 바꾸지 않는다.");
        sb.AppendLine("- 서버 호출 \"예\"는 소스에 뒤끝 호출(`Backend.`/`SendQueue.`)이 있다는 뜻이다. 생성자나 Load에서 부르면 플레이 없이는 만들 수 없다.");
        sb.AppendLine("- 사용 횟수는 `Get<이름>()` 문자열을 센 값이다. 0이어도 팩토리·`GetAll()`로 쓰일 수 있으니 지우기 전에 이름 참조와 생성자 부작용을 확인한다(예: `LoginTimeDatabase`는 생성될 때 세이브의 `LoginTime`을 갱신해서 남겨 둠).");
        sb.AppendLine("- 테이블 주소와 세이브 키는 소스의 문자열 리터럴(과 같은 파일의 const)만 찾는다. 변수로 넘기는 주소(예: `TableManager`, `stageInfoDatabase` 팩토리)는 비어 보일 수 있다.");
        sb.AppendLine();
        sb.AppendLine("| DB | 종류 | 소스 (`Assets/Script/` 기준) | 테이블 주소 | 세이브 키 | 의존 | 서버 호출 | 사용 |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|");
        foreach (string row in rows) sb.AppendLine(row);

        string path = Path.Combine(root, "docs", "DB_CATALOG.md");
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
        Debug.Log($"[Docs] DB 목록 생성: {path} ({dbTypes.Count}개)");
    }

    private static string Code(List<string> items)
    {
        return items.Count == 0 ? "" : string.Join(", ", items.Select(i => "`" + i + "`"));
    }

    private static int CountOccurrences(string text, string token)
    {
        int count = 0, index = 0;
        while ((index = text.IndexOf(token, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += token.Length;
        }
        return count;
    }
}
