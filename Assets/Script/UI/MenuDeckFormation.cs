using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UniRx;
using System;
using UnityEngine.UI;
using System.Linq;
using DG.Tweening;

public class MenuDeckFormation : MonoBehaviour
{
    [SerializeField]
    private DeckIcons deckIconsDisplay;

    [SerializeField]
    private TMP_InputField textDeckName;

    [SerializeField]
    private TMP_Text unitCount;
    [SerializeField]
    private DisplayDeckPower displayDeckPower;

    [SerializeField]
    private UnitListScroll unitListScroll;
    public UnitListScroll UnitListScroll
    {
        get { return unitListScroll; }
    }

    [SerializeField]
    private DeckPlacement deckPlacement;

    [SerializeField]
    private Button[] deckPresetButtons;

    [SerializeField] private NemoIconDetail[] selectedNemoDetails;
    public NemoIconDetail[] SelectedNemoDetails
    {
        get { return selectedNemoDetails; }
    }

    [SerializeField] private Button deckCloseButton;
    public Button DeckCloseButton
    {
        get { return deckCloseButton; }
    }

    public bool isPvpDeck = false;

    public static bool IS_OPENED_PVP_DECK = false;
    public static UserDeckDB.DeckType OPENED_DECK_TYPE = UserDeckDB.DeckType.Stage_1;

    private UserDeckDB.DeckType[] deckPresets = new UserDeckDB.DeckType[]
    {
        UserDeckDB.DeckType.Stage_1,
        UserDeckDB.DeckType.Stage_2,
        UserDeckDB.DeckType.Stage_3,
        UserDeckDB.DeckType.Stage_4,
        UserDeckDB.DeckType.Stage_5
    };
    private UserDeckDB.DeckType[] pvpDeckPresets = new UserDeckDB.DeckType[]
    {
        UserDeckDB.DeckType.Pvp_Offense,
        UserDeckDB.DeckType.Pvp_Defense
    };
    private UserDeckDB.DeckType currentDeckType;

    private void Awake()
    {
        unitListScroll.OnNemoIconClickSubject.Subscribe(OnClickUnitIcon);
        deckPlacement.OnNemoRelaseSubject.Subscribe(OnUnitReleased);

        for (int iter = 0; iter < deckPresetButtons.Length; ++iter)
        {
            int index = iter;
            deckPresetButtons[iter].onClick.AddListener(() => OnClickDeckPreset(index));
        }

        PresetDatabase presetDatabase = DatabaseCenter.Get<PresetDatabase>();
        presetDatabase.ApplyDeckCompletedSubject.Subscribe(_ =>
        {
            unitListScroll.SortModeChange();
        });

        for(int i = 0; i < selectedNemoDetails.Length; ++i)
        {
            int index = i;
            selectedNemoDetails[i].OnClickSubject.Subscribe(id =>
            {
                OnUnitReleased(id);
            }).AddTo(this);
        }

        for(int i = 0; i < selectedNemoDetails.Length; ++i)
        {
            int index = i;
            selectedNemoDetails[i].DetailButton.onClick.RemoveAllListeners();
            selectedNemoDetails[i].DetailButton.onClick.AddListener(() =>
            {
                unitListScroll.OnClickDisplayUnitIcon(selectedNemoDetails[index].Id);
            });
        }
    }

    private void OnEnable()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();

        if (!isPvpDeck)
        {
            if (userDeckDB.GetCurrentStageDeckType() == UserDeckDB.DeckType.Stage_1)
                OnClickDeckPreset(0);
            else if (userDeckDB.GetCurrentStageDeckType() == UserDeckDB.DeckType.Stage_2)
                OnClickDeckPreset(1);
            else if (userDeckDB.GetCurrentStageDeckType() == UserDeckDB.DeckType.Stage_3)
                OnClickDeckPreset(2);
            else if (userDeckDB.GetCurrentStageDeckType() == UserDeckDB.DeckType.Stage_4)
                OnClickDeckPreset(3);
            else if (userDeckDB.GetCurrentStageDeckType() == UserDeckDB.DeckType.Stage_5)
                OnClickDeckPreset(4);

            IS_OPENED_PVP_DECK = false;
        }
        else
        {
            OnClickDeckPreset(0);
            IS_OPENED_PVP_DECK = true;
        }
    }
    private void OnDisable()
    {
        if (isPvpDeck)
        {
            UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
            userDataDB.SaveDefenceDeck();
            Debug.Log("Defence Deck Saved");
        }
    }

    public void OnClickDeckPreset(int index)
    {
        if (isPvpDeck)
        {
            SetDeckType(pvpDeckPresets[index]);
        }
        else
        {
            SetDeckType(deckPresets[index]);
        }

        for (int iter = 0; iter < deckPresetButtons.Length; ++iter)
        {
            deckPresetButtons[iter].interactable = iter != index;
        }
    }

    public void SetDeckType(UserDeckDB.DeckType deckType)
    {
        // Fetch the name of the deck type
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        var deck = userDeckDB.GetDeckData(deckType);

        currentDeckType = deckType;
        deckPlacement.SetDeckType(deckType);
        deckIconsDisplay.SetDeckType(deckType);
        unitListScroll.DisplayUnits(UnitListFilterQuary);
        textDeckName.text = deckType.ToString();
        unitCount.text = deck.nemoPosition.Count + " / 5";
        displayDeckPower.SetDeckType(deckType);

        OPENED_DECK_TYPE = deckType;

        UpdateSelectNemoDetails();
    }

    public void UpdateSelectNemoDetails()
    {
        var deck = DatabaseCenter.Get<UserDeckDB>().GetDeckData(currentDeckType);
        int[] nemos = deck.nemoPosition.Keys.ToArray();
        for (int i = 0; i < selectedNemoDetails.Length; ++i)
        {
            if (i < nemos.Length)
            {
                if(!selectedNemoDetails[i].gameObject.activeSelf)
                {
                    selectedNemoDetails[i].gameObject.SetActive(true);
                    selectedNemoDetails[i].transform.DOKill();
                    selectedNemoDetails[i].transform.localScale = Vector3.zero;
                    selectedNemoDetails[i].transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
                }
                selectedNemoDetails[i].SetId(nemos[i]);
            }
            else
            {
                selectedNemoDetails[i].gameObject.SetActive(false);
            }
        }
    }
    

    public void OnClickUnitIcon(int id)
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        if (id != -1)
        {
            userDeckDB.AddNemo(currentDeckType, id);
        }
        var deck = userDeckDB.GetDeckData(currentDeckType);

        deckIconsDisplay.SetIcons();
        unitCount.text = deck.nemoPosition.Count + " / 5";
        displayDeckPower.SetDeckType(currentDeckType);
        unitListScroll.DisplayUnits(UnitListFilterQuary, true);
        UpdateSelectNemoDetails();

        if (deck.nemoPosition.Count >= 5)
        {
            EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.AllNemoInDeck, 1));
        }
    }

    public void OnUnitReleased(int id)
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        var deck = userDeckDB.GetDeckData(currentDeckType);

        if (userDeckDB.GetDeckData(currentDeckType).nemoPosition.Count <= 1)
        {
            return;
        }

        userDeckDB.RemoveNemo(currentDeckType, id);


        deckIconsDisplay.SetIcons();
        unitCount.text = deck.nemoPosition.Count + " / 5";
        displayDeckPower.SetDeckType(currentDeckType);
        unitListScroll.DisplayUnits(UnitListFilterQuary, true);
        UpdateSelectNemoDetails();
    }

    private bool UnitListFilterQuary(int id)
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        
        var deck = userDeckDB.GetDeckData(currentDeckType);
        int[] keys = deck.nemoPosition.Keys.ToArray();
        // return false if the unit is already in the deck
        // foreach (var deckIcon in deckIconsDisplay.NemoIcons)
        // {
        //     // if (deckIcon.Id == id) 
        //     //     return false;
        // }

        if(keys.Contains(id))
            return false;
        return true;
    }
}
