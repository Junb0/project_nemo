using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UniRx;
using CodeStage.AntiCheat.ObscuredTypes.Converters;

public class SaveDataManager
{
    private static JsonSerializer _jsonSerializer = new();
    private static SaveDataManager _instance = null;
    public static SaveDataManager Instance
    {
        get{ return _instance;}
    }

    private bool isLock = false;
    private bool isPause = false;

    public static void AddJsonConverter(JsonConverter jsonConverter)
    {
        _jsonSerializer.Converters.Add(jsonConverter);
    }

    [RuntimeInitializeOnLoadMethod]
    public static void RuntimeInitializeOnLoad()
    {
    if (_jsonSerializer == null)
        _jsonSerializer = new();
    }
    
    private readonly Dictionary<string, object> _saveDatas = new ();
    private ISaveDataSaver _remoteSaveDataSaver;
    public ISaveDataSaver RemoteSaveDataSaver
    {
        get { return _remoteSaveDataSaver; }
    }
    private JObject _remoteSaveDataJObject;

    private static System.Action DELEATE_ALL_ACTION;

    private System.IDisposable _saveCall;

    public Subject<Unit> OnSaveFailed = new Subject<Unit>();
    public Subject<Unit> OnSaveSuccess = new Subject<Unit>();
    
    public SaveDataManager(ISaveDataSaver remoteSaveDataSave)
    {
        _jsonSerializer.Converters.Add(new ObscuredTypesNewtonsoftConverter());

        _remoteSaveDataSaver = remoteSaveDataSave;
        DELEATE_ALL_ACTION = DeleteAll;

        if(_remoteSaveDataSaver is PlayerDataManager playerDataManager)
        {
            playerDataManager.OnComplete.Subscribe(_ =>
            {
                _remoteSaveDataJObject = playerDataManager.AllData;
                SaveSchemaMigration.Migrate(_remoteSaveDataJObject);
            });
        }

        _remoteSaveDataSaver.OnSaveFailed.Subscribe(_ =>
        {
            OnSaveFailed.OnNext(Unit.Default);
        });

        _remoteSaveDataSaver.OnSaveSuccess.Subscribe(_ =>
        {
            OnSaveSuccess.OnNext(Unit.Default);
        });

        _instance = this;
    }

    public void SetLock(bool isLock)
    {
        this.isLock = isLock;
    }

    public void SetPause(bool isPause)
    {
        this.isPause = isPause;
    }

    public void Save()
    {
        if(isLock) return;
        if(isPause) return;

        if(_saveCall != null)
        {
            _saveCall.Dispose();
            _saveCall = null;
        }

        _saveCall = Observable.Timer(TimeSpan.FromSeconds(3f)).Subscribe(_ =>
        {
            SaveRemote();
            _saveCall.Dispose();
        });
    }

    public PlayerDataManager GetPlayerDataManager()
    {
        return _remoteSaveDataSaver as PlayerDataManager;
    }

    public void SaveImmediately()
    {
        if(isLock) return;

        if(_saveCall != null)
        {
            _saveCall.Dispose();
            _saveCall = null;
        }

        _saveCall = Observable.Timer(TimeSpan.FromSeconds(0.05f)).Subscribe(_ =>
        {
            SaveRemote();
            _saveCall.Dispose();
        });
    }

    /// <summary>
    /// 타이머를 기다리지 않고 바로 업로드를 시작한다. 앱이 백그라운드로 갈 때처럼
    /// 타이머가 멈출 상황에서 쓴다(decisions.md 16).
    /// </summary>
    public void SaveNow()
    {
        if(isLock) return;
        if(isPause) return;
        if(_remoteSaveDataJObject == null) return;

        if(_saveCall != null)
        {
            _saveCall.Dispose();
            _saveCall = null;
        }
        SaveRemote();
    }

    private void SaveRemote()
    {
        foreach (var saveData in _saveDatas)
        {
            _remoteSaveDataJObject[saveData.Key] = JToken.FromObject(saveData.Value, _jsonSerializer);
        }
        SaveSchemaMigration.EnsureVersion(_remoteSaveDataJObject);

        _remoteSaveDataSaver.Save(_remoteSaveDataJObject);
    }
    
    public T Get<T>(string key)
    {
        if (_saveDatas.TryGetValue(key, out var data)) return (T)data;

        if(_remoteSaveDataJObject.TryGetValue(key, out var valueRemote))
        {
            _saveDatas[key] = valueRemote.ToObject<T>(_jsonSerializer);
            return (T)_saveDatas[key];
        }

        _saveDatas[key] = Activator.CreateInstance<T>();
        return (T)_saveDatas[key];   
    }

    public void Delete(string key)
    {
        if(_saveDatas.ContainsKey(key)) _saveDatas.Remove(key);
        if(_remoteSaveDataJObject.ContainsKey(key)) _remoteSaveDataJObject.Remove(key);
        Save();
    }

    public void DeleteAll()
    {
        _saveDatas.Clear();
        _remoteSaveDataJObject = new JObject();
        Save();
    }
    
    public void Reset()
    {
        _saveDatas.Clear();
        
        _remoteSaveDataJObject = new JObject();
        _remoteSaveDataSaver.Delete();
    }

    public static void ClearLocalData()
    {
        (new FileSaveDataSaver()).Delete();

        DELEATE_ALL_ACTION?.Invoke();
    }

}