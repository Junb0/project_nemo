using UnityEngine;
using UnityEngine.UI;
using UniRx;
using DG.Tweening;

public class PicnicFoodElement : MonoBehaviour
{
    public enum FoodSelectType
    {
        None,
        Normal,
        Special
    }
    [SerializeField] private Button button;
    public Button Button => button;
    [SerializeField] private ItemIconUI rewardIcon;
    // [SerializeField] private ItemIconUI resultIcon;

    [SerializeField] private GameObject selectedObj;

    [SerializeField] private Button normalRewardButton;
    [SerializeField] private Button specialRewardButton;

    [SerializeField] private CanvasGroup successEffect;
    [SerializeField] private CanvasGroup failEffect;

    private PicnicFoodSystem.PicnicData picnicData;
    public PicnicFoodSystem.PicnicData PicnicData => picnicData;
    private FoodSelectType selectType = FoodSelectType.None;
    public FoodSelectType SelectType => selectType;

    public bool IsSelected => selectType != FoodSelectType.None;

    private bool isCanSelect = true;

    public Subject<PicnicFoodElement> OnChange = new Subject<PicnicFoodElement>();

    public void Start()
    {
        normalRewardButton.onClick.AddListener(OnClickNormal);
        specialRewardButton.onClick.AddListener(OnClickSpecial);
    }

    public void SetCanSelect(bool canSelect)
    {
        isCanSelect = canSelect;
        // normalRewardButton.interactable = canSelect;
        // specialRewardButton.interactable = canSelect;
    }

    public void SetData(PicnicFoodSystem.PicnicData data)
    {
        picnicData = data;
        ItemArgs item = data.GetNormalRewards()[0].reward;
        rewardIcon.SetItem(item);
    }

    public void DoResultEffect(bool isSuccess)
    {
        Debug.Log($"DoResultEffect {isSuccess}");
        CanvasGroup effect = isSuccess ? successEffect : failEffect;
        effect.gameObject.SetActive(true);
        effect.alpha = 1;
        effect.DOFade(0, 2f);
        effect.transform.localPosition = Vector3.zero;
        effect.transform.DOLocalMoveY(50, 1f).OnComplete(() =>
        {
            effect.gameObject.SetActive(false);
        });
    }

    public void SetPicnicRewardData(PicnicFoodSystem.PicnicRewardReward rewardData)
    {
        if (rewardData != null)
        {
            // resultIcon.gameObject.SetActive(true);
            // resultIcon.SetItem(rewardData.reward);
        }
    }

    public void SetRewardIcon(ItemArgs item)
    {
        rewardIcon.SetItem(item);
        rewardIcon.SetActiveCountText(false);
    }


    public void OnClickNormal()
    {
        if (!isCanSelect && selectType == FoodSelectType.None) return;

        if (selectType == FoodSelectType.Normal)
        {
            selectType = FoodSelectType.None;
            selectedObj.gameObject.SetActive(false);
        }
        else
        {
            selectType = FoodSelectType.Normal;
            selectedObj.gameObject.SetActive(true);
            selectedObj.transform.parent = normalRewardButton.transform;
            selectedObj.transform.localPosition = Vector3.zero;
        }

        OnChange.OnNext(this);
    }

    public void OnClickSpecial()
    {
        if (!isCanSelect && selectType == FoodSelectType.None) return;

        if (selectType == FoodSelectType.Special)
        {
            selectType = FoodSelectType.None;
            selectedObj.gameObject.SetActive(false);
        }
        else
        {
            selectType = FoodSelectType.Special;
            selectedObj.gameObject.SetActive(true);
            selectedObj.transform.parent = specialRewardButton.transform;
            selectedObj.transform.localPosition = Vector3.zero;
        }

        OnChange.OnNext(this);
    }

    public void SetCheckImage(bool isNormal, bool isCheck)
    {
        selectedObj.gameObject.SetActive(isCheck);
        if (isNormal)
        {
            selectedObj.transform.parent = normalRewardButton.transform;
            selectedObj.transform.localPosition = Vector3.zero;
        }
        else
        {
            selectedObj.transform.parent = specialRewardButton.transform;
            selectedObj.transform.localPosition = Vector3.zero;
        }
    }

    public void SetReset()
    {
        selectType = FoodSelectType.None;
        selectedObj.gameObject.SetActive(false);
    }
}
