using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// MCP 없이 셸에서 에디터를 움직이기 위한 파일 트리거. 에디터 창에 포커스가 없어도 동작한다.
/// 프로젝트 루트의 `Temp/editor_trigger.txt`에 명령 한 줄을 쓰면 실행하고 지운다.
///   refresh : AssetDatabase.Refresh (스크립트 컴파일 포함)
///   gm      : Tools > Golden Master > 5. 전체 자동 검증
///   status  : 상태만 기록
/// 결과는 `Temp/editor_trigger_status.txt`에 남는다(컴파일 실패 여부, 플레이 중 여부).
/// 사용: tools/editor_cmd.sh refresh | gm
/// </summary>
[InitializeOnLoad]
public static class EditorFileTrigger
{
    private static readonly string Root = Directory.GetParent(Application.dataPath).FullName;
    private static string TriggerPath => Path.Combine(Root, "Temp", "editor_trigger.txt");
    private static string StatusPath => Path.Combine(Root, "Temp", "editor_trigger_status.txt");
    private static double nextCheck;
    private static bool compilingReported;

    static EditorFileTrigger()
    {
        EditorApplication.update += Tick;
        UnityEditor.Compilation.CompilationPipeline.assemblyCompilationFinished += OnAssemblyCompiled;
        WriteStatus("loaded");
    }

    // 컴파일이 실패하면 도메인 리로드가 없어 "loaded"가 다시 쓰이지 않으므로 여기서 에러를 남긴다.
    private static void OnAssemblyCompiled(string assembly, UnityEditor.Compilation.CompilerMessage[] messages)
    {
        var sb = new StringBuilder();
        foreach (var m in messages)
            if (m.type == UnityEditor.Compilation.CompilerMessageType.Error) sb.AppendLine(m.message);
        if (sb.Length > 0) WriteStatus("compile error " + Path.GetFileName(assembly) + "\n" + sb);
    }

    private static void Tick()
    {
        if (EditorApplication.isCompiling)
        {
            if (!compilingReported) WriteStatus("compiling");
            compilingReported = true;
            return;
        }
        if (EditorApplication.timeSinceStartup < nextCheck) return;
        nextCheck = EditorApplication.timeSinceStartup + 0.5;
        if (!File.Exists(TriggerPath)) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;

        string command;
        try
        {
            command = File.ReadAllText(TriggerPath).Trim();
            File.Delete(TriggerPath);
        }
        catch (IOException) { return; }

        try
        {
            switch (command)
            {
                case "refresh":
                    // 플레이 중 리로드는 자동 검증을 깨뜨린다.
                    if (EditorApplication.isPlaying) { WriteStatus("refresh 거부: 플레이 중"); return; }
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    break;
                case "gm":
                    if (EditorUtility.scriptCompilationFailed) { WriteStatus("gm 거부: 컴파일 실패"); return; }
                    EditorApplication.ExecuteMenuItem("Tools/Golden Master/5. 전체 자동 검증 (세 fixture)");
                    break;
                case "gmsteam":
                    if (EditorUtility.scriptCompilationFailed) { WriteStatus("gm 거부: 컴파일 실패"); return; }
                    EditorApplication.ExecuteMenuItem("Tools/Golden Master/6. 스팀 모드 자동 검증 (세 fixture)");
                    break;
                case "status":
                    break;
                case var c when c.StartsWith("run "):
                    // run 클래스.메서드 : 인자 없는 public static 에디터 메서드를 부른다. 반환값(문자열)은 상태 파일에 남긴다.
                    if (EditorApplication.isPlaying && !c.Contains(".Play")) { WriteStatus("run 거부: 플레이 중(플레이 중에 부를 메서드는 이름을 Play로 시작)"); return; }
                    string target = c.Substring(4).Trim();
                    int dot = target.LastIndexOf('.');
                    Type type = null;
                    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                        if ((type = asm.GetType(target.Substring(0, dot))) != null) break;
                    var method = type?.GetMethod(target.Substring(dot + 1), System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                    if (method == null) { WriteStatus("error run: 메서드 없음 " + target); return; }
                    WriteStatus("done " + command + "\n" + method.Invoke(null, null));
                    return;
                default:
                    WriteStatus("모르는 명령: " + command);
                    return;
            }
            WriteStatus("done " + command);
        }
        catch (Exception e)
        {
            WriteStatus("error " + command + ": " + e.Message);
        }
    }

    private static void WriteStatus(string last)
    {
        try
        {
            var sb = new StringBuilder();
            sb.AppendLine(last);
            sb.AppendLine("time " + DateTime.Now.ToString("HH:mm:ss"));
            sb.AppendLine("compileFailed " + EditorUtility.scriptCompilationFailed);
            sb.AppendLine("playing " + EditorApplication.isPlaying);
            File.WriteAllText(StatusPath, sb.ToString(), new UTF8Encoding(false));
        }
        catch (IOException) { }
    }
}
