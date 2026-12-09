using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;

public class PvpTierExplainElement : MonoBehaviour
{
    [SerializeField] private PvpTierUI tierUI;
    [SerializeField] private TMP_Text cutListText;
    [SerializeField] private TMP_Text cutScoreText;
    [SerializeField] private PlayerTitlePanel playerTitleObj;

    [SerializeField] private TMP_Text victoryCoinText;
    [SerializeField] private TMP_Text defeatCoinText;

    public void Init(PvpTierData rank)
    {
        tierUI.Initialize(rank);
        if(rank.requiredPersent == 0)
        {
            cutListText.text = "조건 없음";
        }
        else
        {
            cutListText.text = "상위 " + rank.requiredPersent + "% 이상 및";
        }
        cutScoreText.text = "레이팅 " + rank.requiredScore + "점 이상";
        victoryCoinText.text = rank.victory_coin.ToString();
        defeatCoinText.text = rank.defeat_coin.ToString();

        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();

    }
}
