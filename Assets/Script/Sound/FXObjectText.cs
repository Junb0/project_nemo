using DG.Tweening;
using TMPro;
using UnityEngine;

public class FXObjectText : FXObject
{
    [SerializeField] private TextMeshPro tmPro;
    
    public void SetText(string text)
    {
        tmPro.text = text;
    }
    
    public override void Play()
    {
        tmPro.transform.localPosition = Vector3.zero;
        // tmPro.color = tmPro.color.WithAlpha(1);

        tmPro.transform.DOLocalMoveY(.7f, 1f).SetEase(Ease.OutQuad);
        tmPro.DOFade(0, .5f).SetEase(Ease.OutQuad)
            .SetDelay(.5f)
            .OnComplete(() =>
            {
                ObjectPool.Recycle(this);
            });
    }
}
