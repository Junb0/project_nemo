using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class LobbyBackProbElement : MonoBehaviour
{
    private Vector3 startTransform;
    private Vector3 peekTransform;
    private Vector3 endTransform;

    [SerializeField] private Image image;
    [SerializeField] private Sprite[] world1Sprites;
    [SerializeField] private Sprite[] world2Sprites;
    [SerializeField] private Sprite[] world3Sprites;
    [SerializeField] private Sprite[] world4Sprites;
    private int currentWorld = 1;

    public Sprite[] GetSprites()
    {
        return currentWorld switch
        {
            1 => world1Sprites,
            2 => world2Sprites,
            3 => world3Sprites,
            4 => world4Sprites,
            _ => world1Sprites
        };
    }

    public void SetWorld(int world)
    {
        currentWorld = world;
    }

    public void DoMove(Vector3[] positions, float startProgress, Transform firstParent, Transform lastParent)
    {

        var sprites = GetSprites();
        image.sprite = sprites[Random.Range(0, sprites.Length)];
        image.SetNativeSize();
        startTransform = positions[0];
        peekTransform = positions[1];
        endTransform = positions[2];

        transform.SetParent(firstParent);
        transform.SetAsFirstSibling();
        transform.localScale = Vector3.one * 0.7f;
        

        transform.DOScale(1f, 17f).SetEase(Ease.Linear).Goto(startProgress * 17f, true);

        transform.localPosition = startTransform;
        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOLocalMove(peekTransform, 6f).SetEase(Ease.Linear).OnComplete((() =>
        {
            transform.SetParent(lastParent);
            transform.SetAsFirstSibling();
        })));
        sequence.Append(transform.DOLocalMove(endTransform, 9f).SetEase(Ease.Linear));

        sequence.Goto(startProgress * 15f, true);
        sequence.OnComplete(() =>
        {
            ObjectPool.Recycle(this);
        });

        sequence.Play();
    }
}
