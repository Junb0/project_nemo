using System.Collections;
using System.Collections.Generic;
using FlowDot.Events;
using UnityEngine;

public class NemoQuickPopup : MonoBehaviour
{
    private static NemoQuickPopup instance;
    public static NemoQuickPopup Instance
    {
        get{ return instance; }
    }

    [SerializeField] private NemoGachaPopup nemoGachaPopup;
    [SerializeField] private NemoDeckUI nemoDeckUI;
    public NemoDeckUI NemoDeckUI
    {
        get{ return nemoDeckUI; }
    }

    [SerializeField] private GameObject iapPuchasingCanvas;
    [SerializeField] private GameObject saveFailingCanvas;
    [SerializeField] private GameObject saveWaitingCanvas;
    [SerializeField] private GameObject pauseLoadingCanvas;
    [SerializeField] private GameObject internetFailingCanvas;
    [SerializeField] private YesOrNoPopup yesOrNoPopup;

    public void Awake()
    {
        DontDestroyOnLoad(gameObject);
        instance = this;
    }

    public void SetActiveSaveFailingCanvas(bool isActive)
    {
        if (saveFailingCanvas != null)
        {
            saveFailingCanvas.SetActive(isActive);
        }
    }

    public void SetActiveInternetFailingCanvas(bool isActive)
    {
        if (internetFailingCanvas != null)
        {
            internetFailingCanvas.SetActive(isActive);
        }
    }

    public void SetActiveSaveWaitingCanvas(bool isActive)
    {
        if (saveWaitingCanvas != null)
        {
            saveWaitingCanvas.SetActive(isActive);
        }
    }

    public YesOrNoPopup SetActiveYesOrNoPopup(string message, UnityEngine.Events.UnityAction yes = null, UnityEngine.Events.UnityAction no = null)
    {
        if (yesOrNoPopup != null)
        {
            yesOrNoPopup.gameObject.SetActive(true);
            yesOrNoPopup.Init(yes, no, message);
            return yesOrNoPopup;
        }
        return null;
    }

    public void SetActiveIapPuchasingCanvas(bool isActive)
    {
        if (iapPuchasingCanvas != null)
        {
            iapPuchasingCanvas.SetActive(isActive);
        }
    }

    public void SetActivePauseLoadingCanvas(bool isActive)
    {
        if (pauseLoadingCanvas != null)
        {
            pauseLoadingCanvas.SetActive(isActive);
        }
    }
    
    public void OnGacha(int id)
    {
        nemoGachaPopup.gameObject.SetActive(true);
        GachaRatioInfoDatabase gachaRatioInfoDatabase = DatabaseCenter.Get<GachaRatioInfoDatabase>();
        
        nemoGachaPopup.StartGacha(gachaRatioInfoDatabase.TestGachaInfo);
    }

    public void OnGacha(int[] result)
    {
        nemoGachaPopup.gameObject.SetActive(true);
    }

    public void OnDeckEdit(UserDeckDB.DeckType deckType)
    {
        nemoDeckUI.gameObject.SetActive(true);
        nemoDeckUI.Init();
        nemoDeckUI.SetDeckType(deckType);
    }
}
