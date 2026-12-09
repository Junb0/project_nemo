using System.Collections;
using System.Collections.Generic;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class AnotherWorldTraitIconGroup : MonoBehaviour
{
    [SerializeField] private AnotherWorldTraitIcon[] icons;
    [SerializeField] private TextMeshProUGUI stageText;
    [SerializeField] private GameObject hasTraitObject;
    [SerializeField] private Image progressImage;
    [SerializeField] private Sprite lockSprite;
    [SerializeField] private Sprite unlockSprite;
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private float normalHeight;
    [SerializeField] private float hasIconHeight;
    public Subject<AnotherWorldTraitSystem.TraitData> OnClickIcon = new Subject<AnotherWorldTraitSystem.TraitData>();

    private int openStage = 0;
    private int nowStage = 0;

    public void Start()
    {
        foreach (var icon in icons)
        {
            icon.OnClickIcon.Subscribe(traitData => OnClickIcon.OnNext(traitData)).AddTo(this);
        }
    }
    
    public void SetTrait(List<AnotherWorldTraitSystem.TraitData> traits, int openStage)
    {
        this.openStage = openStage;
        // SetNowStage(nowStage);

        hasTraitObject.SetActive(traits != null);

        stageText.text = $"{openStage}";
        if(traits == null)
        {
            rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, normalHeight);
            for (int i = 0; i < icons.Length; i++)
            {
                icons[i].gameObject.SetActive(false);
            }
            return;
        }

        rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, hasIconHeight);
        
        for (int i = 0; i < icons.Length; i++)
        {
            if (i < traits.Count)
            {
                icons[i].gameObject.SetActive(true);
                icons[i].SetTraitData(traits[i]);
            }
            else
            {
                icons[i].gameObject.SetActive(false);
            }
        }
    }

    public void SetTraitSelect(int choiceIndex)
    {
        for(int i = 0; i < icons.Length; i++)
        {
            bool isCheck = (i + 1 == choiceIndex);
            icons[i].SetCheck(isCheck);
        }
    }

    public void SetNowStage(int nowStage)
    {
        this.nowStage = nowStage;
        for (int i = 0; i < icons.Length; i++)
        {
            bool isLock = nowStage < openStage;
            icons[i].SetLock(isLock);
            progressImage.sprite = isLock ? lockSprite : unlockSprite;
        }
    }
}
