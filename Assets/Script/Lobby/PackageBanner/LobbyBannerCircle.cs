using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LobbyBannerCircle : MonoBehaviour
{
    [SerializeField] private Image circleImage;
    [SerializeField] private Color selectedColor;
    [SerializeField] private Color unselectedColor;

    public void SetSelected(bool isSelected)
    {
        if (isSelected)
        {
            circleImage.color = selectedColor;
        }
        else
        {
            circleImage.color = unselectedColor;
        }
    }
}
