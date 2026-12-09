using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NemoRaceText : MonoBehaviour
{
    [SerializeField] private Sprite[] spriteText;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI raceText;

    public void SetRace(NemoTypeInfoDatabase.NemoRaceType raceType)
    {
        if (raceType == NemoTypeInfoDatabase.NemoRaceType.None)
        {
            icon.gameObject.SetActive(false);
            raceText.text = "없음";
            return;
        }

        icon.gameObject.SetActive(true);
        icon.sprite = spriteText[(int)raceType - 1];

        switch (raceType)
        {
            case NemoTypeInfoDatabase.NemoRaceType.Kingdom:
                raceText.text = "왕국";
                break;
            case NemoTypeInfoDatabase.NemoRaceType.Spirit:
                raceText.text = "정령";
                break;
            case NemoTypeInfoDatabase.NemoRaceType.Science:
                raceText.text = "과학";
                break;
            case NemoTypeInfoDatabase.NemoRaceType.Demon:
                raceText.text = "악마";
                break;
            case NemoTypeInfoDatabase.NemoRaceType.Heaven:
                raceText.text = "천계";
                break;
            case NemoTypeInfoDatabase.NemoRaceType.Dimension:
                raceText.text = "차원";
                break;
            case NemoTypeInfoDatabase.NemoRaceType.Magic:
                raceText.text = "마법";
                break;
            case NemoTypeInfoDatabase.NemoRaceType.Wild:
                raceText.text = "야생";
                break;
            case NemoTypeInfoDatabase.NemoRaceType.Mercenary:
                raceText.text = "용병";
                break;
            case NemoTypeInfoDatabase.NemoRaceType.Space:
                raceText.text = "우주";
                break;
            
        }
    }
}
