using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DeckFieldPresetUI : MonoBehaviour
{
    [SerializeField] private Button[] presetButtons;
    [SerializeField] private DeckFieldUI deckFieldUI;
    [SerializeField] private TextMeshProUGUI deckNameText;

    public void Init()
    {
        deckNameText.text = deckFieldUI.TaretDeckType.ToString();
        int typeIndex = (int)deckFieldUI.TaretDeckType - 1;
        for(int i = 0; i < presetButtons.Length; ++i)
        {
            presetButtons[i].interactable = i != typeIndex;
        }
        
        for (int i = 0; i < presetButtons.Length; i++)
        {
            int index = i;
            presetButtons[i].onClick.AddListener(() => OnClickPresetButton(index));
        }
    }

    public void OnClickPresetButton(int index)
    {
        if(deckFieldUI.IsAutoSave)
        {
            deckFieldUI.OnSave();
        }
        for(int i = 0; i < presetButtons.Length; ++i)
        {
            presetButtons[i].interactable = i != index;
        }
        UserDeckDB.DeckType deckType = GetDeckTypeToButtonIndex(index);
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        userDeckDB.SetCurrentStageDeckType(deckType);
        
        SetDeckType(deckType);

    }

    public static UserDeckDB.DeckType GetDeckTypeToButtonIndex(int index)
    {
        int stageDeck1 = (int)UserDeckDB.DeckType.Stage_1;
        return (UserDeckDB.DeckType)(stageDeck1 + index);
    }

    public void SetDeckType(UserDeckDB.DeckType deckType)
    {
        deckFieldUI.LoadDeckData(deckType);

        deckNameText.text = deckType.ToString();
    }
}
