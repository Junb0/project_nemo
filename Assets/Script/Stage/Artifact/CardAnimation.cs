using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CardAnimation : MonoBehaviour
{
    [SerializeField] private Canvas[] card;
    public void ChangeSort(int dir)
    {
        if(dir ==0)
        {
            card[0].sortingOrder = 10;
            card[1].sortingOrder = 11;
            card[2].sortingOrder = 12;
            card[3].sortingOrder = 11;
            card[4].sortingOrder = 10;
        }
        else if (dir == 1)
        {
            card[0].sortingOrder = 11;
            card[1].sortingOrder = 12;
            card[2].sortingOrder = 11;
            card[3].sortingOrder = 10;
            card[4].sortingOrder = 10;
        }
        else
        {
            card[0].sortingOrder = 10;
            card[1].sortingOrder = 10;
            card[2].sortingOrder = 11;
            card[3].sortingOrder = 12;
            card[4].sortingOrder = 11;
        }
    }
}
