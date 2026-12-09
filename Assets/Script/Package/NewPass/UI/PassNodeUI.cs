using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using UniRx;

public class PassNodeUI : MonoBehaviour
{
    private PassNode _passNode;
    public PassNode PassNode => _passNode;

    [Header("Progress")]
    [SerializeField] private Image levelIconImage;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private Image progressImage;

    [Space(10)]
    [SerializeField] private Sprite disableLevelIconSprite;
    [SerializeField] private Sprite disableProgressImageSprite;
    [SerializeField] private Color disableProgressTextColor;

    [Space(10)]
    [SerializeField] private Sprite enableLevelIconSprite;
    [SerializeField] private Sprite enableProgressImageSprite;
    [SerializeField] private Color enableProgressTextColor;

    [Header("Rewards")]
    [SerializeField] private PassRewardIcon freeRewardIcon;
    [SerializeField] private PassRewardIcon premiumRewardIcon;

    public Subject<Unit> OnClaimClicked = new Subject<Unit>();
    
    public void SetPassNode(Pass pass, PassNode passNode, PassNode nextPassNode, PopupAgent popupAgent)
    {
        _passNode = passNode;
        
        freeRewardIcon.SetReward(passNode.FreeReward, pass, passNode, true, popupAgent);
        premiumRewardIcon.SetReward(passNode.AdvancedReward, pass, passNode, false, popupAgent);

        freeRewardIcon.SetState(passNode.FreeRewardState);
        premiumRewardIcon.SetState(passNode.AdvancedRewardState);
        
        progressText.text = $"{_passNode.VisualLevel}";
        
        if(nextPassNode != null)
        {
            SetProgressImage(nextPassNode.PassLevel <= pass.CurrentLevel);
        }
        SetActiveProgressBar(pass.Nodes.Last() != passNode);
        SetActiveLevelIcon(passNode.PassLevel <= pass.CurrentLevel);

        pass.OnPassUpdated.Subscribe(_ =>
        {
            UpdateUI();
        }).AddTo(this);
    }

    public void UpdateUI()
    {
        freeRewardIcon.SetState(_passNode.FreeRewardState);
        premiumRewardIcon.SetState(_passNode.AdvancedRewardState);
    }

    public void SetActiveProgressBar(bool isActive)
    {
        progressImage.gameObject.SetActive(isActive);
    }

    public void SetActiveLevelIcon(bool isActive)
    {
        levelIconImage.sprite = isActive ? enableLevelIconSprite : disableLevelIconSprite;
    }

    public void SetProgressImage(bool isEnable)
    {
        progressImage.sprite = isEnable ? enableProgressImageSprite : disableProgressImageSprite;
        progressText.color = isEnable ? enableProgressTextColor : disableProgressTextColor;
    }
}
