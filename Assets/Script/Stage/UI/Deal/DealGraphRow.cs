using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DealGraphRow : MonoBehaviour
{
    [SerializeField] private NemoIcon nemoIcon;

    [SerializeField] private Image dealFillImage;
    [SerializeField] private TextMeshProUGUI dealText;
    [SerializeField] private Image rankImage;

    public void SetNemo(int id)
    {
        nemoIcon.SetId(id);
    }

    public void SetDeal(float deal, float maxDeal)
    {
        dealFillImage.fillAmount = deal / maxDeal;
        dealText.text = BigNumber.FloatUnit.FormatNumber(deal);
    }

    public void SetRank(int rank)
    {
        if(rank == 1)
        {
            rankImage.gameObject.SetActive(true);
            rankImage.sprite = AddressableLoader.Load<Sprite>("Rank/1st");
        }
        else if(rank == 2)
        {
            rankImage.gameObject.SetActive(true);
            rankImage.sprite = AddressableLoader.Load<Sprite>("Rank/2nd");
        }
        else if(rank == 3)
        {
            rankImage.gameObject.SetActive(true);
            rankImage.sprite = AddressableLoader.Load<Sprite>("Rank/3rd");
        }
        else
        {
            rankImage.gameObject.SetActive(false);
        }
    }
}
