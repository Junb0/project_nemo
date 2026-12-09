using UnityEngine;
using Zenject;
using UniRx;
using UnityEngine.SceneManagement;

public class InfinitiePopup : MonoBehaviour
{
    [SerializeField] private InfiniteDifficultySelectPage difficultySelectPage;
    [SerializeField] private InfinitieMainPage mainPage;

    [Inject] private PopupAgent popupAgent;


    private SceneLoadingSystem sceneLoadingSystem;
    private InfinitieModeSystem infinitieModeSystem;
    [Inject]
    public void Inject(SceneLoadingSystem sceneLoadingSystem, InfinitieModeSystem infinitieModeSystem)
    {
        this.sceneLoadingSystem = sceneLoadingSystem;
        this.infinitieModeSystem = infinitieModeSystem;
        Init();
    }

    private void Init()
    {
        difficultySelectPage.Initialize(infinitieModeSystem);
        difficultySelectPage.OnDifficultySelected
            .Subscribe(OnSelectDifficulty)
            .AddTo(this);

        mainPage.Initialize(infinitieModeSystem, popupAgent, ShowDifficultyPage);

        if (infinitieModeSystem.HasSelectedDifficulty())
            ShowMainPage(infinitieModeSystem.GetSelectedWeeklyDifficulty());
        else
            ShowDifficultyPage();
    }

    private void ShowDifficultyPage()
    {
        difficultySelectPage.gameObject.SetActive(true);
        mainPage.gameObject.SetActive(false);
        difficultySelectPage.Refresh();
    }

    private void ShowMainPage(InfinitieModeSystem.InfiniteModeDifficulty difficulty)
    {
        difficultySelectPage.gameObject.SetActive(false);
        mainPage.gameObject.SetActive(true);
        mainPage.Show(difficulty);
    }

    private void OnSelectDifficulty(InfinitieModeSystem.InfiniteModeDifficulty difficulty)
    {
        infinitieModeSystem.SelectDifficulty(difficulty);
        ShowMainPage(difficulty);
    }

    public void OnClickBack()
    {
        if (mainPage.gameObject.activeSelf)
            ShowDifficultyPage();
        else
            popupAgent.ClosePopup();
    }

}

