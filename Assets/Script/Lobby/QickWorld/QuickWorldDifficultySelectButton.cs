using UnityEngine;
using UnityEngine.UI;
using Zenject;
using DG.Tweening;
using TMPro;

public class QuickWorldDifficultySelectButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI modeText;
    [SerializeField] private Image backgroundImage;
    // [SerializeField] private Sprite normalModeSprite;
    // [SerializeField] private Sprite hardModeSprite;
    [SerializeField] private Button button;
    public Button Button => button;

    [Inject] private ToastMessage toastMessage;

    private bool isLocked = false;    
    private bool isHardMode = false;

    private System.Action OnclickAction;

    public void SetClickAction(System.Action action)
    {
        OnclickAction = action;
    }

    public void SetLockedState(bool isLocked)
    {
        this.isLocked = isLocked;
    }

    public void SetDifficultyVisual(bool isHardMode)
    {
        this.isHardMode = isHardMode;
        transform.DOScaleY(0f, 0.06f).OnComplete(() =>
        {
            if (isHardMode)
            {
                SetHardModeVisual();
            }
            else
            {
                SetNormalModeVisual();
            }
            transform.DOScaleY(1f, 0.06f);
        });

        // if (isHardMode)
        // {
        //     SetHardModeVisual();
        // }
        // else
        // {
        //     SetNormalModeVisual();
        // }
    }

    public void SetNormalModeVisual()
    {
        // backgroundImage.sprite = normalModeSprite;
        modeText.text = "노멀";
        modeText.color = new Color32(108, 188, 255, 255);
    }

    public void SetHardModeVisual()
    {
        // backgroundImage.sprite = hardModeSprite;
        modeText.text = "하드";
        modeText.color = new Color32(255, 94, 69, 255);
    }

    public void OnClick()
    {
        if(isHardMode)
        {
            OnclickAction?.Invoke();
            return; 
        }
        if(isLocked)    
            toastMessage.DoMessage($"1-{StageDB.MAX_STAGE_PER_WORLD[0]} 클리어 시 하드모드가 해금됩니다");
        else
            OnclickAction?.Invoke();
    }
}
