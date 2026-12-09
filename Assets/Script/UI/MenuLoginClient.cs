using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UniRx;
using Zenject;
using Cysharp.Threading.Tasks;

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

    // 예전 로그인 화면 버튼(씬 onClick)이 부르던 이름. 스팀판은 로그인이 없어 아무것도 하지 않는다.
    public void OpenUpdatePage(int forceUpdate) { }
    public void LoginBackEndWithGPGS() { }
    public void LoginBackEndWithGuest() { }
    public void LoginBackEndWithGoogle() { }
    public void LoginBackEndWithApple() { }
    public void LoginWithTargetScene(int sceneIndex) { }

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