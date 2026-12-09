using UnityEngine;
using Zenject;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class DragonNerfPopup : MonoBehaviour
{
    [SerializeField] private ItemIconUI[] rewardTicketIcons;
    [SerializeField] private ItemIconUI[] dawnGradeIcons;

    [SerializeField] private NemoIcon nemoIcon;

    [SerializeField] private TextMeshProUGUI levelResetText;
    [SerializeField] private TextMeshProUGUI gradeDawnText;

    [SerializeField] private Button levelResetButton;
    [SerializeField] private TextMeshProUGUI levelResetButtonText;
    [SerializeField] private Button gradeDawnButton;
    [SerializeField] private TextMeshProUGUI gradeDawnButtonText;

    [Inject] private DragonNerfSystem dragonNerfSystem;
    [Inject] private PopupAgent popupAgent;

    public void Start()
    {
        nemoIcon.SetId(1026);
        SetTicketUI();
        SetDawnGradeUI();

        levelResetButton.onClick.AddListener(OnLevelResetButton);
        gradeDawnButton.onClick.AddListener(OnGradeDawnButton);
    }

    public void SetTicketUI()
    {
        List<ItemArgs> rewards = dragonNerfSystem.GetLevelRewards();
        for (int i = 0; i < rewardTicketIcons.Length; i++)
        {
            if (i < rewards.Count)
            {
                rewardTicketIcons[i].gameObject.SetActive(true);
                rewardTicketIcons[i].SetItem(rewards[i]);
            }
            else
            {
                rewardTicketIcons[i].gameObject.SetActive(false);
            }
        }
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int level = userNemoDB.GetLevel(1026);

        bool hasDragon = userNemoDB.HasNemo(1026);

        if(!hasDragon)
        {
            levelResetText.text = $"용을 보유하고 있지 않습니다.";
            levelResetButton.interactable = false;
            levelResetButtonText.text = "레벨 초기화";
            return;
        }

        levelResetText.text = $"{level}레벨 -> 1레벨";

        if(dragonNerfSystem.IsCanLevelUp())
        {
            levelResetButton.interactable = true;
            levelResetButtonText.text = "레벨 초기화";
        }
        else
        {
            levelResetButton.interactable = false;
            levelResetButtonText.text = "사용 완료";
            for (int i = 0; i < rewardTicketIcons.Length; i++)
            {
                rewardTicketIcons[i].gameObject.SetActive(false);
            }
        }
    }

    public void OnLevelResetButton()
    {
        List<ItemArgs> rewards = dragonNerfSystem.ResetLevel();
        SetTicketUI();
        nemoIcon.SetId(1026);

        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(rewards);
    }

    public void SetDawnGradeUI()
    {
        List<ItemArgs> dawnGrades = dragonNerfSystem.GetDawnGardeRewards();
        for (int i = 0; i < dawnGradeIcons.Length; i++)
        {
            if (i < dawnGrades.Count)
            {
                dawnGradeIcons[i].gameObject.SetActive(true);
                dawnGradeIcons[i].SetItem(dawnGrades[i]);
            }
            else
            {
                dawnGradeIcons[i].gameObject.SetActive(false);
            }
        }
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int grade = userNemoDB.GetNemoGrade(1026);

        bool hasDragon = userNemoDB.HasNemo(1026);
        if(!hasDragon)
        {
            gradeDawnText.text = $"용을 보유하고 있지 않습니다.";
            gradeDawnButton.interactable = false;
            gradeDawnButtonText.text = "등급 초기화";
            return;
        }


        gradeDawnText.text = $"{grade}성 -> {3}성";

        if(dragonNerfSystem.IsCanGradeDown())
        {
            gradeDawnButton.interactable = true;
            gradeDawnButtonText.text = "등급 초기화";
        }
        else
        {
            gradeDawnButton.interactable = false;
            gradeDawnButtonText.text = "사용 완료";

            for (int i = 0; i < dawnGradeIcons.Length; i++)
            {
                dawnGradeIcons[i].gameObject.SetActive(false);
            }
        }
    }

    public void OnGradeDawnButton()
    {
        List<ItemArgs> rewards = dragonNerfSystem.DownGrade();
        SetDawnGradeUI();
        nemoIcon.SetId(1026);
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(rewards);
    }
}
