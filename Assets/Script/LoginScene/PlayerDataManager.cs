using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UniRx;
using UnityEngine;
using Object = System.Object;
using BackEnd;
using BackEnd.Functions;
using BackEnd.BackndLitJson;
using BackEnd.BackndNewtonsoft.Json;
using Zenject;

public class PlayerDataManager : IDisposable, ISaveDataSaver, ILauncherLoader
{
    private IDisposable _disposable;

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

    private bool _isUploading = false;
    // 업로드 중에 들어온 저장 요청의 데이터. 업로드가 끝나면 이걸로 한 번 더 올린다(decisions.md 15).
    private JObject _pendingUpload;
    public bool IsUploading
    {
        get{ return _isUploading; }
    }
    public Subject<Unit> OnComplete { get; } = new Subject<Unit>();
    private BackEndManager _backendManager;
    public Subject<Unit> OnSaveSuccess { get; } = new Subject<Unit>();
    public Subject<Unit> OnSaveFailed { get; } = new Subject<Unit>();

    public Subject<Unit> OnLoadFailed { get; } = new Subject<Unit>();

    public Subject<Unit> OnSaveTimeoutStart { get; } = new Subject<Unit>();
    public Subject<Unit> OnSaveTimeoutEnd { get; } = new Subject<Unit>();
    private System.IDisposable saveTimeoutDisposable;

    public PlayerDataManager(BackEndManager backEndManager)
    {
        _backendManager = backEndManager;
        // _backendManager.OnInit.Subscribe(_ =>
        // {
        //     Load();
        // });
    }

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
        bool isLoad = false;

        CloudSave.GetInstance.Download("Player", (bro) =>
        {
            if(bro.IsSuccess())
            {
                Debug.Log("Download Success");
                var data = JObject.Parse(bro.ReturnValue);
                _allData = data;

                isLoad = true;
            }
            else if(bro.StatusCode == 404 && !IsRegistRank())
            {
                Debug.Log("Download Fail : " + bro.GetMessage());
                _allData = new JObject();
                isLoad = true;
            }
            else
            {
                Debug.Log("Download Fail: " + bro.GetMessage());
                OnLoadFailed.OnNext(Unit.Default);
            }
        });

        await UniTask.WaitUntil(() => isLoad);

        return _allData;
    }  
    private bool IsRegistRank()
    {
        BackEnd.Leaderboard.BackendUserLeaderboardReturnObject bro = null;
        // 자기 자신의 랭킹만 조회
        bro = Backend.Leaderboard.User.GetMyLeaderboard(RankDB.STAGERANK_UUID);

        if (bro.IsSuccess())
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void Save(JObject jObject)
    {
        RequestUpload(jObject).Forget();
    }

    private async UniTaskVoid RequestUpload(JObject jObject)
    {
#if UNITY_EDITOR
        if (GoldenMasterFixture.BlocksServerWrites)
        {
            Debug.Log("[GoldenMaster] fixture 모드라 클라우드 업로드를 막았습니다.");
            OnSaveSuccess.OnNext(Unit.Default);
            return;
        }
#endif
        if(_isUploading)
        {
            // 버리지 않고 가장 최근 요청만 기억했다가 지금 업로드가 끝나면 올린다.
            _pendingUpload = jObject;
            return;
        }

        var saveData = new Dictionary<string, Object>();
        foreach (var (key, value) in jObject)
        {
            saveData.Add(key, value);
        }
        
        try
        {
            saveTimeoutDisposable = Observable.Timer(TimeSpan.FromSeconds(5)).Subscribe(_ =>
            {
                if(_isUploading)
                {
                    OnSaveTimeoutStart.OnNext(Unit.Default);
                }
            });

            _isUploading = true;
            _allData = new JObject();
            foreach (var o in saveData)
            {
                // 최상위 값이 객체가 아니어도(배열, 숫자 등) 저장 전체가 실패하지 않도록 JToken 그대로 넣는다.
                _allData.Add(o.Key, (JToken)o.Value);
            }

            string jsonString = _allData.ToString(Newtonsoft.Json.Formatting.None);

            CloudSave.GetInstance.Upload("Player", jsonString, (bro) =>
            {
                if(bro.IsSuccess())
                {
                    OnSaveSuccess.OnNext(Unit.Default);
                    Debug.Log("Upload Success");
                }
                else
                {
                    OnSaveFailed.OnNext(Unit.Default);
                    Debug.LogError("Upload Fail " + bro.GetMessage());
                    Debug.LogError(jsonString);
                }
                _isUploading = false;

                saveTimeoutDisposable?.Dispose();
                OnSaveTimeoutEnd.OnNext(Unit.Default);
                UploadPendingIfAny();
            });
        }
        catch (Exception e)
        {
            Debug.LogError($"Exception when calling Api: {e}");
            Debug.LogError(e.StackTrace);
            _isUploading = false;
            OnSaveFailed.OnNext(Unit.Default);
            UploadPendingIfAny();
        }
    }

    private void UploadPendingIfAny()
    {
        if (_pendingUpload == null) return;
        JObject pending = _pendingUpload;
        _pendingUpload = null;
        RequestUpload(pending).Forget();
    }

    public void Delete()
    {
        // var req = new UpdatePlayerReqDto(gameData: new Dictionary<string, Object>());
        // RequestHandler.Request(_playerApi.EditPlayersWithHttpInfoAsync(req), r => r.Data).Forget();
    }

    public void Dispose()
    {
        _disposable?.Dispose();
    }
}