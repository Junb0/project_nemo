using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;

public class ManaShopSelectButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI manaCostText;

    [SerializeField] private Button button;
    [SerializeField] private GameObject soldOutImage;

    private ManaShopInfoDatabase.ManaShopElemnt currentData;
    private int index = 0;
    public Subject<int> OnClickSubject = new Subject<int>();

    public void Init(ManaShopInfoDatabase.ManaShopElemnt data, int index)
    {
        currentData = data;
        nameText.text = data.name;
        descriptionText.text = data.description;
        manaCostText.text = data.manaCost.ToString();
        this.index = index;

        SetSoldOut(false);
    }

    public void OnClick()
    {
        OnClickSubject.OnNext(index);
    }    

    public void SetSoldOut(bool isSoldOut)
    {
        soldOutImage.SetActive(isSoldOut);
        button.interactable = !isSoldOut;
    }
}
