using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class DisplayDeckPower : MonoBehaviour
{
    [SerializeField]
    private TMP_Text deckPowerText;
    public void SetDeckType(UserDeckDB.DeckType targetDeckType)
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(targetDeckType);
        

        int power = 0;
        foreach (var nemo in deckData.nemoPosition)
        {
            power += NemoStatGetter.GetTotalPower(nemo.Key);
        }
        deckPowerText.text = power.ToString("N0");
    }
}
