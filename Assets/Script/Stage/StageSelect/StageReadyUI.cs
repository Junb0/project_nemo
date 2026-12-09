using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UniRx;

public class StageReadyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI stageText;

    [Header("My Deck")]
    [SerializeField] private DeckFieldPresetUI deckFieldPresetUI;
    [SerializeField] private DeckFieldUI deckFieldUI;

    private System.IDisposable closeSubject;

    private int world;
    private int stage;

    public void Open(int world, int stage)
    {
        this.world = world;
        this.stage = stage;
        gameObject.SetActive(true);
        stageText.text = world + "-" + stage;
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();

        deckFieldUI.Init();
        deckFieldUI.LoadDeckData(userDeckDB.GetCurrentStageDeckType());
        deckFieldPresetUI.Init();
    }

    public void OnOpenDeckUI()
    {
        NemoQuickPopup.Instance.OnDeckEdit(UserDeckDB.DeckType.Stage_1);
        // nemoDeckUI.gameObject.SetActive(true);
        // closeSubject = nemoDeckUI.OnCloseSubject.Subscribe(_ => 
        // {
        //     UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        //     deckFieldUI.LoadDeckData(userDeckDB.GetCurrentStageDeckType());
        //     closeSubject?.Dispose();
        // }
        // ).AddTo(this.gameObject);
    }


    public void OnPlay()
    {
        StageFlowController.SetStageKey(string.Format("{0}-{1}", world, stage), world, stage, string.Format("{0}-{1}", world, stage),
            new StageFlowData()
            {
                stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
                targetStageDB = DatabaseCenter.Get<StageDB>()
            });
        SceneManager.LoadSceneAsync("StageTest");
    }
}
