using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ArtifactCollectPopupTag : MonoBehaviour
{
    [SerializeField] private Button tagButton;
    public Button TagButton => tagButton;
    [SerializeField] private Image tagImage;
    [SerializeField] private RedDot redDot;

    public void SetKeyWorld(int keyword)
    {
        tagImage.sprite = AddressableLoader.GetSprite($"Keyword/{keyword}");
        redDot.SetPath(ArtifactCollectEventSystem.REDDOT_KEY + keyword);
    }

    public void SetSelected(bool isSelected)
    {
        if(isSelected)
        {
            tagImage.transform.DOScale(1.2f, 0.2f).SetEase(Ease.OutBack);
        }
        else
        {
            tagImage.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
        }
    }
}
