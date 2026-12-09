using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using BackEnd;
using TMPro;
using UniRx;
using Zenject;
using Cysharp.Threading.Tasks;
using LitJson;

public class MenuLoginClient : MonoBehaviour
{
    public enum LoginType
    {
        GPGS,
        Guest,
        Google,
        Apple
    }

    [SerializeField]
    private GameObject loginButton;

    [SerializeField]
    private GameObject loadingImage;

    [SerializeField]
    private GameObject loginPanel;

    [SerializeField]
    private GameObject nicknameCreationPanel;

    [SerializeField]
    private TextMeshProUGUI textVersion;

    [SerializeField]
    private TextMeshProUGUI uuidText;

    [SerializeField]
    private string playStoreURL;
    [SerializeField] private string appstoreURL;

    [SerializeField]
    private string communityCenterURL;

    [SerializeField] private GameObject questionButton;

    [Space]

    [SerializeField]
    private string gpgsTokenLoadFailMessage;
    [SerializeField]
    private string failedVersionMessage;
    [SerializeField]
    private string nullVersionMessage;
    [SerializeField]
    private string expiredVersionMessage;

    private string targetScene = "System";

    [Inject] private DatabaseLoader databaseLoader;
    [Inject] private PlayerDataManager playerDataManager;
    #if UNITY_IOS
    [Inject] private AppleLogin appleLogin;
    #endif
    [SerializeField] private BackEndTimer backEndTimer;
    [SerializeField] private BGMManager bgmManager;
    [SerializeField] private SFXManager sfxManager;

    [SerializeField] private TextMeshProUGUI loadingText;

    [SerializeField] private GameObject[] destoryOnLogin;

    [Inject] private PopupAgent popupAgent;

    private bool _isLogin = false;

    private void Start()
    {
        textVersion.text = "version: " + Application.version;

        Application.targetFrameRate = 60;

        loadingText.text = "초기화 중";

        loginButton.gameObject.SetActive(false);
        questionButton.SetActive(false);
        loadingText.text = "네모왕국에 오신걸 환영합니다.";

        // 스팀판은 오프라인: 버전·서버 확인, 로그인, 닉네임 생성 없이 로컬 세이브로 바로 시작한다(docs/steam/PLAN.md 1-2).
        // 아래 뒤끝 로그인 경로는 SDK를 지울 때(1-6) 같이 정리한다.
        StartOffline();
    }

    private void StartOffline()
    {
        _isLogin = true;
        uuidText.text = "";
        loadingImage.SetActive(true);
        loadingText.text = "고대병기가 주변의 정보를 수집하는중...";

        playerDataManager.OnLoadFailed.Take(1).Subscribe(_ =>
        {
            ShowErrorMessage("세이브 파일을 읽지 못했습니다.\n" + PlayerDataManager.SavePath, () =>
            {
                Application.Quit();
            });
        });

        LoadData().Forget();
    }

    private void StartOnlineLogin()
    {
        if(BackEndManager.Instance.IsInit)
        {
            loadingText.text = "반달곰이 과수인의 농작물을 서리하는중....";
            if (!CheckVersion())
                return;

            if(!CheckServerState())
            {
                return;
            }

            if(AutoLogin())
            {

            }
            else
            {
                loginButton.SetActive(true);
            }
        }
        else
        {
            BackEndManager.Instance.OnInit.Take(1).Subscribe(_ =>
            {
                loadingText.text = "반달곰이 과수인의 농작물을 서리하는중....";

                if (!CheckVersion())
                    return;
                
                if(!CheckServerState())
                {
                    return;
                }

                if (AutoLogin())
                {

                }
                else
                {
                    loginButton.SetActive(true);
                }
            });
        }
    }

    public void OpenUpdatePage(int forceUpdate)
    {
        if(forceUpdate == 1) //선택
        {
            AutoLogin();
        }
        else if(forceUpdate == 2) //강제
        {
#if UNITY_IOS
            popupAgent.ShowYesOrNo("업데이트가 필요합니다.\n스토어로 이동합니다.", 
                () => Application.OpenURL(appstoreURL), 
                () => Application.Quit());
#else
            popupAgent.ShowYesOrNo("업데이트가 필요합니다.\n스토어로 이동합니다.", 
                () => Application.OpenURL(playStoreURL), 
                () => Application.Quit());
#endif
        }
    }

    public bool AutoLogin()
    {
        BackendReturnObject bro = Backend.BMember.LoginWithTheBackendToken();

        if (bro.IsSuccess())
        {
            OnLoginBackEnd(bro);
            loginButton.SetActive(false);
            loadingImage.SetActive(true);

            return true;
        }
        else
        {
            return false;
        }
    }

    public void LoginBackEndWithGPGS()
    {
#if UNITY_EDITOR
        LoginBackEnd(LoginType.Guest);
#else
        LoginBackEnd(LoginType.GPGS);
#endif
    }

    public void LoginBackEndWithGuest()
    {
        LoginBackEnd(LoginType.Guest);
    }

    public void LoginBackEndWithGoogle()
    {
        LoginBackEnd(LoginType.Google);
    }

    public void LoginBackEndWithApple()
    {
        LoginBackEnd(LoginType.Apple);
    }

    public void LoginWithTargetScene(int sceneIndex)
    {
        // targetScene = sceneIndex;
        LoginBackEndWithGuest();
    }

    public void LoginBackEnd(LoginType loginType)
    {
        loginButton.SetActive(false);
        loadingImage.SetActive(true);
        

        loadingText.text = "차원검사가 차원을 유영하는중..";

        try {
            switch (loginType) 
            {
                case LoginType.Guest:
                    BackEndManager.Instance.LoginWithGuest(OnLoginBackEnd);
                    break;
                case LoginType.Google:
                    BackEndManager.Instance.LoginWithGoogle(OnLoginBackEnd);
                    break;
                case LoginType.Apple:
    #if UNITY_IOS
                    appleLogin.Login((bool isSuccess, string token) =>
                    {
                        if (isSuccess)
                            BackEndManager.Instance.LoginWithApple(OnLoginBackEnd, token);
                        else
                        {
                            ShowErrorMessage("애플 로그인에 실패하였습니다.");
                        }
                    });
                    #endif
                    break;
            }
        }
        catch (BackEndManager.GPGSTokenLoadException) {
            ShowErrorMessage(gpgsTokenLoadFailMessage);
        }
        catch (Exception exception) {
            ShowErrorMessage(exception);
        }
    }

    private bool CheckServerState()
    {
        BackendReturnObject obj = Backend.Utils.GetServerStatus();

        if (!obj.IsSuccess())
        {
            ShowErrorMessage("서버가 응답하지 않습니다 잠시 후 다시 접속해주세요.", () => Application.Quit());
            return false;
        }

        int serverState = int.Parse(obj.GetReturnValuetoJSON()["serverStatus"].ToString());
        if (serverState == 0)
        {
            return true;
        }
        else
        {
            string tempNotice = Backend.Notice.GetTempNotice();
            
            JsonData data = JsonMapper.ToObject(tempNotice);
            if(bool.Parse(data["isUse"].ToString())) 
            {
                string content = data["contents"].ToString();
                
                ShowErrorMessage(content, () => Application.Quit());
            }
        }

        return false;
    }

    private bool CheckVersion()
    {
        Version client = new Version(Application.version);
        Debug.Log("Current version: " + client);

        #if !UNITY_EDITOR
        BackendReturnObject obj = Backend.Utils.GetLatestVersion();

        if (!obj.IsSuccess())
        {
            ShowErrorMessage(failedVersionMessage);
            
            return false;
        }

        Version server = new Version(obj.GetReturnValuetoJSON()["version"].ToString());

        if (client == null)
        {
            ShowErrorMessage(nullVersionMessage);
            return false;
        }

        if (server.CompareTo(client) > 0)
        {
            int updateType = int.Parse(obj.GetReturnValuetoJSON()["type"].ToString());
            if(updateType == 1)
            {
                return true;
            }
            else
            {
                ShowErrorMessage(expiredVersionMessage, () => Application.OpenURL(playStoreURL));
                return false;
            }
        }

        #endif

        return true;
    }

    private void OnLoginBackEnd(BackendReturnObject result)
    {
        if (result.GetStatusCode() == "200" || result.GetStatusCode() == "201")
        {
            UnityAction OnLoginSuccess = () => 
            {
                if(_isLogin)
                {
                    return;
                }
                _isLogin = true;

                uuidText.text = Backend.BMember.GetUserInfo().GetReturnValuetoJSON()["row"]["gamerId"].ToString();

                loadingText.text = "고대병기가 주변의 정보를 수집하는중...";

                playerDataManager.OnLoadFailed.Take(1).Subscribe(_ =>
                {
                    ShowErrorMessage("데이터를 불러오는데 실패하였습니다. 잠시 후 다시 시도해주세요.", () => 
                    {
                        Application.Quit();
                    });
                });

                LoadData();

                questionButton.SetActive(true);
            };

            loadingText.text = "체킹";
            var userInfo = Backend.BMember.GetUserInfo();
            loadingText.text = "유저 정보";

            bool isNull = userInfo.GetReturnValuetoJSON()["row"]["nickname"] == null;
            string nickname = "";       
            if(isNull)
            {

            }
            else
            {
                nickname = userInfo.GetReturnValuetoJSON()["row"]["nickname"].ToString();
            }

            if (string.IsNullOrEmpty(nickname)||isNull)
            {
                loadingText.text = "닉네임 생성중";
                // nicknameCreationPanel.SetActive(true);
                // nicknameCreationPanel.GetComponent<PopupNicknameCreation>().Initialize(OnLoginSuccess);

                long UID = long.Parse(Backend.UID);
                UID += 1323212;
                string indate = "nemo"+ UID.ToString();
                loadingText.text = "파싱완료";

                BackendReturnObject obj = Backend.BMember.CreateNickname(indate);
                Debug.Log(obj.GetMessage());

                switch (obj.GetStatusCode())
                {
                    case "204":
                        // gameObject.SetActive(false);
            loadingText.text = "완료 success call";
                        OnLoginSuccess();
                        break;

                    // case "409":
                    //     // errorText.text = "중복 된 닉네임입니다.";
                    //     break;

                    // case "400":
                    //     // errorText.text = obj.GetMessage();
                    //     break;

                    default:
            loadingText.text = "실패 eerr";
                        // errorText.text = "ERROR: " + obj.GetErrorCode();
                        break;
                }
                        // OnLoginSuccess();
            }
            else
            {
                
                loadingText.text = "A1";
                OnLoginSuccess();
            }
        }
        else if (result.GetStatusCode() == "401")
        {
            ShowErrorMessage("로그인에 실패하였습니다. 잠시 후 다시 시도해주세요");
             //Backend.BMember.DeleteGuestInfo();
        }
        else
            ShowErrorMessage(result.GetMessage());
    }

    public async UniTaskVoid LoadData()
    {
        await UniTask.Yield();

        await playerDataManager.Load();

        
        databaseLoader.OnTaskDone.Take(1).Subscribe(_ =>
        {
            bgmManager.Initialize();
            sfxManager.Initialize();

            loadingText.text = "마법사가 궁수와 대련하는중...";
            backEndTimer.StartRunning();
            loadingText.text = "파이터의 왕국 입성!";
            var asyncOperation = SceneManager.LoadSceneAsync(targetScene, LoadSceneMode.Additive);

            asyncOperation.completed += (operation) =>
            {
                for(int i = 0; i < destoryOnLogin.Length; i++)
                {
                    Destroy(destoryOnLogin[i]);
                }
            };

        });
        databaseLoader.StartTask();
    }

    private void ShowErrorMessage(string message, UnityAction onQuit = null)
    {
        YesOrNoPopup popup = popupAgent.ShowYesOrNo(message, onQuit, null);
        popup.SetNoButtonActive(false);
        // ShowErrorMessage(new Exception(message), onQuit);
    }

    private void ShowErrorMessage(Exception exception, UnityAction onQuit = null)
    {
        Debug.LogException(exception);
        Debug.LogError(exception.StackTrace);
        
        loginButton.SetActive(true);
        loadingImage.SetActive(false);
        loginPanel.SetActive(true);

        TextMeshProUGUI text = loginPanel.GetComponentInChildren<TextMeshProUGUI>();
        text.text = "Error " + exception.Message;

        Button button = loginPanel.GetComponentInChildren<Button>();
        button.onClick.RemoveAllListeners();
        if (onQuit != null)
            button.onClick.AddListener(onQuit);
    }

    public void LoadCommunityCenter()
    {
        Application.OpenURL(communityCenterURL);
    }

    public void OnPasteUUID()
    {
        GUIUtility.systemCopyBuffer = uuidText.text;
    }
}