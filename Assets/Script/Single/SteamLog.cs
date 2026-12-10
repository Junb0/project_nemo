using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// 스팀판 세션 로그(docs/steam/PLAN.md 4-4). 실행 한 번에 파일 하나: %USERPROFILE%/AppData/LocalLow/FlowDot/네모원정대/logs/<날짜_시각>.log, 최근 5개만 남긴다.
// 경고 · 에러 · 예외와 호출 위치를 적는다. 마지막 줄에 "정상 종료"가 없으면 그 실행은 도중에 꺼진 것이다.
// 이 PC에만 남고 어디에도 보내지 않는다. 계정 · PC 이름은 적지 않는다.
public static class SteamLog
{
    private const int KEEP = 5;
    private const long MAX_BYTES = 2 * 1024 * 1024; // 같은 에러가 프레임마다 나도 디스크를 채우지 않게
    private static StreamWriter writer;
    private static long written;
    private static string last;
    private static int repeat;
    private static readonly object gate = new object();

    public static string Dir => Path.Combine(Application.persistentDataPath, Application.isEditor ? "logs/editor" : "logs");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Open()
    {
        if (!SteamMode.Enabled || Application.isBatchMode) return;
        Close("새 실행");
        try
        {
            Directory.CreateDirectory(Dir);
            foreach (var old in new DirectoryInfo(Dir).GetFiles("*.log").OrderByDescending(f => f.Name).Skip(KEEP - 1)) old.Delete();
            writer = new StreamWriter(Path.Combine(Dir, DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".log"), false, new UTF8Encoding(false)) { AutoFlush = true };
        }
        catch (Exception e) { writer = null; Debug.LogWarning("[SteamLog] 로그 파일을 못 열었습니다: " + e.Message); return; }
        written = 0; last = null; repeat = 0;
        Write($"{Application.version} · Unity {Application.unityVersion} · {SystemInfo.operatingSystem}\n{SystemInfo.processorType} · {SystemInfo.graphicsDeviceName} · 메모리 {SystemInfo.systemMemorySize}MB · 화면 {Screen.width}×{Screen.height}");
        Application.logMessageReceivedThreaded -= OnLog;
        Application.logMessageReceivedThreaded += OnLog;
        Application.quitting -= Quit;
        Application.quitting += Quit;
    }

    private static void Quit() => Close("정상 종료");

    private static void Close(string reason)
    {
        Application.logMessageReceivedThreaded -= OnLog;
        lock (gate)
        {
            if (writer == null) return;
            FlushRepeat();
            Write(reason);
            writer.Dispose();
            writer = null;
        }
    }

    private static void OnLog(string message, string stack, LogType type)
    {
        if (type == LogType.Log) return;
        lock (gate)
        {
            if (writer == null) return;
            if (message == last) { repeat++; return; }
            FlushRepeat();
            last = message;
            Write($"[{type}] {message}" + (type == LogType.Warning ? "" : "\n" + stack.TrimEnd()));
        }
    }

    private static void FlushRepeat()
    {
        if (repeat > 0) Write($"  (같은 줄 {repeat}번 더)");
        repeat = 0;
    }

    private static void Write(string line)
    {
        if (written > MAX_BYTES) return;
        line = DateTime.Now.ToString("HH:mm:ss ") + line;
        written += line.Length * 2;
        if (written > MAX_BYTES) line += "\n(로그가 너무 커서 여기까지만 적음)";
        try { writer.WriteLine(line); } catch (IOException) { written = MAX_BYTES + 1; } // 디스크가 꽉 참
    }
}
