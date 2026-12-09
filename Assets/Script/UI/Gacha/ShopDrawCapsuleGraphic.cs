using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopDrawCapsuleGraphic : MonoBehaviour
{
    [Header("Nemo Capsule Graphics")]
    [SerializeField] private Sprite[] capsuleGraphics;
    [SerializeField] private Sprite[] capsuleBottomGraphics;

    [Header("Equipment Capsule Graphics")]
    [SerializeField] private Sprite[] equipCapsuleGraphics;

    [SerializeField] private Image capsuleImage;
    [SerializeField] private Image capsuleBottomImage;

    private void Start()
    {
    }
    
    public void SetEquipmentCapsule()
    {
        int randomIndex = Random.Range(0, equipCapsuleGraphics.Length);
        capsuleImage.sprite = equipCapsuleGraphics[randomIndex];
        if (capsuleBottomImage != null)
        {
            capsuleBottomImage.sprite = capsuleBottomGraphics[randomIndex];
        }
    }

    public void SetNemoCapsule()
    {
        int randomIndex = Random.Range(0, capsuleGraphics.Length);
        capsuleImage.sprite = capsuleGraphics[randomIndex];
        if (capsuleBottomImage != null)
        {
            capsuleBottomImage.sprite = capsuleBottomGraphics[randomIndex];
        }
    }
}
