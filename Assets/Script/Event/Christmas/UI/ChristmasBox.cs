using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UniRx;

public class ChristmasBox : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image iconImage;
    [SerializeField] private Sprite[] normalSprite;
    [SerializeField] private GameObject haloObject;
    [SerializeField] private RedDot redDot;

    public Subject<ChiristmasSystem.ChiristmasElement> OnClick { get; } = new Subject<ChiristmasSystem.ChiristmasElement>();

    private ChiristmasSystem.ChiristmasElement element;

    public void SetId(ChiristmasSystem.ChiristmasElement element)
    {
        this.element = element;

        iconImage.sprite = normalSprite[element.id % normalSprite.Length];

        redDot.SetPath(ChiristmasSystem.REDDOT_KEY + element.id);
    }

    public void SetOpened(bool isOpened)
    {
        if(isOpened)
        {
            iconImage.color = Color.gray;
        }
        else
        {
            iconImage.color = Color.white;
        }

        haloObject.SetActive(!isOpened);
    }

    public void OnRewardButton()
    {
        OnClick.OnNext(element);
    }
}
