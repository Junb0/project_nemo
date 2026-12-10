using System;
using System.IO;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UniRx;
using UnityEngine;

/// <summary>
/// 진행 데이터 전체("Player" JSON 하나)를 읽고 쓴다. 스팀판은 오프라인이라 뒤끝 CloudSave 대신
/// `persistentDataPath/save.json` 파일을 쓴다(docs/steam/PLAN.md 1-1). JSON 형식은 클라우드 시절과 같다.
/// 쓰기는 임시 파일에 쓴 뒤 바꿔치기하고 직전 파일을 save.json.bak으로 남긴다. 본 파일이 깨지면 백업을 읽는다.
/// </summary>
public class PlayerDataManager : IDisposable, ISaveDataSaver, ILauncherLoader
{
    public const string SAVE_FILE_NAME = "save.json";

#if DEVELOPMENT_BUILD && !UNITY_EDITOR
    public static string SavePath => SteamDevSim.SavePath ?? Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);
#else
    public static string SavePath => Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);
#endif
    private static string BackupPath => SavePath + ".bak";
    private static string TempPath => SavePath + ".tmp";

    private JObject _allData;
    public JObject AllData
    {
        get{ return _allData; }
    }

    private float _progress = 0;
    public float Progress
    {
        get{ return _progress; }
    }
    private bool _isDone = false;
    public bool IsDone
    {
        get{ return _isDone; }
    }

    // 로컬 쓰기는 동기라 업로드 중인 상태가 없다. 기존 구독처를 위해 속성과 이벤트는 남긴다.
    public bool IsUploading
    {
        get{ return false; }
    }
    public Subject<Unit> OnComplete { get; } = new Subject<Unit>();
    public Subject<Unit> OnSaveSuccess { get; } = new Subject<Unit>();
    public Subject<Unit> OnSaveFailed { get; } = new Subject<Unit>();

    public Subject<Unit> OnLoadFailed { get; } = new Subject<Unit>();

    public Subject<Unit> OnSaveTimeoutStart { get; } = new Subject<Unit>();
    public Subject<Unit> OnSaveTimeoutEnd { get; } = new Subject<Unit>();

    public async Task<JObject> Load()
    {
        var data = await LoadAsync();

        _isDone = true;
        OnComplete.OnNext(Unit.Default);

        return data;
    }

    public async Task<JObject> LoadAsync()
    {
#if UNITY_EDITOR
        if (GoldenMasterFixture.TryLoad(out var fixtureData))
        {
            _allData = fixtureData;
            return _allData;
        }
#endif
        await UniTask.Yield();

        if (!File.Exists(SavePath) && !File.Exists(BackupPath))
        {
            Debug.Log("세이브 파일이 없어 새로 시작합니다: " + SavePath);
            _allData = new JObject();
            return _allData;
        }

        if (TryRead(SavePath, out var data) || TryRead(BackupPath, out data))
        {
            _allData = data;
            return _allData;
        }

        // 본 파일과 백업이 모두 깨졌다. 덮어쓰지 않도록 여기서 멈추고 에러 팝업을 띄운다(MenuLoginClient).
        Debug.LogError("세이브 파일을 읽지 못했습니다: " + SavePath);
        OnLoadFailed.OnNext(Unit.Default);
        await UniTask.WaitUntil(() => false);
        return null;
    }

    private static bool TryRead(string path, out JObject data)
    {
        data = null;
        if (!File.Exists(path)) return false;
        try
        {
            data = JObject.Parse(File.ReadAllText(path));
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"세이브 파일 파싱 실패 {path}: {e.Message}");
            return false;
        }
    }

    public void Save(JObject jObject)
    {
#if UNITY_EDITOR
        if (GoldenMasterFixture.BlocksServerWrites)
        {
            Debug.Log("[GoldenMaster] fixture 모드라 세이브 파일 쓰기를 막았습니다.");
            OnSaveSuccess.OnNext(Unit.Default);
            return;
        }
#endif
        try
        {
            _allData = new JObject();
            foreach (var (key, value) in jObject)
            {
                // 최상위 값이 객체가 아니어도(배열, 숫자 등) 저장 전체가 실패하지 않도록 JToken 그대로 넣는다.
                _allData.Add(key, value);
            }

            string jsonString = _allData.ToString(Newtonsoft.Json.Formatting.None);
            File.WriteAllText(TempPath, jsonString);
            if (File.Exists(SavePath)) File.Replace(TempPath, SavePath, BackupPath);
            else File.Move(TempPath, SavePath);

            OnSaveSuccess.OnNext(Unit.Default);
        }
        catch (Exception e)
        {
            Debug.LogError($"세이브 파일 쓰기 실패: {e}");
            OnSaveFailed.OnNext(Unit.Default);
        }
    }

    public void Delete()
    {
    }

    public void Dispose()
    {
    }
}
