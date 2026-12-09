using UniRx;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class RedDot : MonoBehaviour
{
    [SerializeField] private Image redDotImage;
    [SerializeField] private string path;
    private Vector3 originScale;

    private string[] _depth;
    [SerializeField] private bool isTween = true;
    public void Awake()
    {
        _depth = path.Split('/');
        redDotImage.enabled = RedDotController.IsActivePath(path);
        originScale = this.transform.localScale;

        RedDotController.onChangeRedDot.Subscribe((paths)=>
        {
            redDotImage.enabled = RedDotController.IsActivePath(path);
        }).AddTo(this);

        if(isTween)
        {
            this.transform.DOScale(originScale * 1.2f, 0.25f).OnComplete(() =>
            {
                this.transform.DOScale(originScale, 0.25f);
            }).SetLoops(-1, LoopType.Yoyo);
        }
    }

    public void SetPath(string newPath)
    {
        path = newPath;
        _depth = newPath.Split('/');
        redDotImage.enabled = RedDotController.IsActivePath(newPath);
    }
}
