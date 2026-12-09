using UnityEngine;
using UnityEngine.UI;
using UniRx;
using DG.Tweening;

public class LobbyWorldBackgroundGroup : MonoBehaviour
{
    [SerializeField] private Image skyImage;
    [SerializeField] private Sprite normalSkySprite;
    [SerializeField] private Sprite hardSkySprite;
    [SerializeField] private Image back1Image;
    [SerializeField] private Sprite[] back1Sprites;
    [SerializeField] private Image back2Image;
    [SerializeField] private Sprite[] back2Sprites;
    [SerializeField] private Image back3Image;
    [SerializeField] private Sprite[] back3Sprites;
    [SerializeField] private Image back4Image;
    [SerializeField] private Sprite[] back4Sprites;

    [SerializeField] private GameObject[] worldParticles;
    private GameObject currentParticles;

    [SerializeField] private Image earthImage;
    [SerializeField] private Sprite[] earthSprites;
    [SerializeField] private QuickWorldButton quickWorldButton;

    private void Start()
    {
        quickWorldButton.OnChangeTargetStage.Subscribe(worldStage =>
        {
            SetBackground(worldStage.world, quickWorldButton.IsHardMode);
        }).AddTo(this);

        quickWorldButton.OnChangeDifficulty.Subscribe(isHardMode =>
        {
            SetBackground(quickWorldButton.TargetWorld, isHardMode);
        }).AddTo(this);

        back1Image.transform.DOLocalMoveY(back1Image.transform.localPosition.y - 20f, 10f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        back2Image.transform.DOLocalMoveY(back2Image.transform.localPosition.y + 10f, 10f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    
        SetBackground(quickWorldButton.TargetWorld, quickWorldButton.IsHardMode);
    }
    public void SetBackground(int world, bool isHardMode)
    {
        skyImage.sprite = isHardMode ? hardSkySprite : normalSkySprite;

        back1Image.sprite = back1Sprites[world-1];
        back2Image.sprite = back2Sprites[world-1];
        back3Image.sprite = back3Sprites[world-1];
        back4Image.sprite = back4Sprites[world-1];
        back1Image.gameObject.SetActive(back1Image.sprite != null);
        back2Image.gameObject.SetActive(back2Image.sprite != null);
        back3Image.gameObject.SetActive(back3Image.sprite != null);
        back4Image.gameObject.SetActive(back4Image.sprite != null);

        back1Image.SetNativeSize();
        back2Image.SetNativeSize();
        back3Image.SetNativeSize();
        back4Image.SetNativeSize();
        
        earthImage.sprite = earthSprites[world-1];

        if (currentParticles != null)
        {
            Destroy(currentParticles);
        }
        if (worldParticles.Length >= world)
        {
            currentParticles = Instantiate(worldParticles[world-1], transform);
        }
    }
}
