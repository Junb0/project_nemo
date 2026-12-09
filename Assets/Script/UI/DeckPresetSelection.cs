using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeckPresetSelection : MonoBehaviour
{
    [SerializeField]
    private DeckIcons deckIcons;

    [SerializeField]
    private TMP_Text selectText;

    private void Awake()
    {
    }

    private void OnEnable()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        
        OnSelect((int)userDeckDB.GetCurrentStageDeckType()-1);
    }

    private void OnSelect(int index)
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        /*for (int i = 0; i < selectButtons.Length; ++i)
        {
            selectButtons[i].interactable = i != index;
        }*/
        UserDeckDB.DeckType deckType = DeckFieldPresetUI.GetDeckTypeToButtonIndex(index);
        userDeckDB.SetCurrentStageDeckType(deckType);
        selectText.text = string.Format("Deck {0}", index + 1);

        deckIcons.SetDeckType(deckType);
        
    }
    public void NextSelect()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        int index = (int)userDeckDB.GetCurrentStageDeckType();
        index = ((index) % 5);
        OnSelect(index);
    }
    public void PrevSelect()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        int index = (int)userDeckDB.GetCurrentStageDeckType();
        index -=2;
        if(index <= -1)  index += 5;
        OnSelect(index);
    }
}
