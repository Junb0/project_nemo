using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using TMPro;

public class ChristmasPopup : MonoBehaviour
{
    [SerializeField] private Button boxOpenTabButton;
    [SerializeField] private Button packageTapButton;
    [SerializeField] private GameObject boxOpenTabObject;
    [SerializeField] private GameObject packageTabObject;
    [SerializeField] private Button nextButton;

    [SerializeField] private ChristmasBox[] christmasBoxes;

    [SerializeField] private TextMeshProUGUI rewardedText;

    [Inject] private ChiristmasSystem chiristmasSystem;
    [Inject] private PopupAgent popupAgent;

    public void Start()
    {
        christmasBoxes.Select(box => box.OnClick).Merge().Subscribe(element =>
        {
            OpenMessagePopup(element);
        }).AddTo(this);

        SetBoxes();

        chiristmasSystem.onDayChanged.Subscribe(day =>
        {
            SetBoxes();
        }).AddTo(this);

        chiristmasSystem.onRewardClaimed.Subscribe(id =>
        {
            SetBoxes();
        }).AddTo(this);


        boxOpenTabButton.onClick.AddListener(() =>
        {
            OnBoxTap();
        });
        OnBoxTap();

        packageTapButton.onClick.AddListener(() =>
        {
            boxOpenTabObject.SetActive(false);
            packageTabObject.SetActive(true);
            packageTapButton.interactable = false;
            boxOpenTabButton.interactable = true;
        });

        nextButton.onClick.AddListener(() =>
        {
            chiristmasSystem.AddDay();
        });
    }

    public void OnBoxTap()
    {
        SetBoxes();
        boxOpenTabObject.SetActive(true);
        packageTabObject.SetActive(false);
        boxOpenTabButton.interactable = false;
        packageTapButton.interactable = true;
    }

    public void SetBoxes()
    {
        List<ChiristmasSystem.ChiristmasElement> todayElements = chiristmasSystem.GetTodayElements();
        for(int i = 0; i < christmasBoxes.Length; i++)
        {
            if(i < todayElements.Count)
            {
                bool isClaimed = chiristmasSystem.IsClaimed(todayElements[i].id);
                christmasBoxes[i].gameObject.SetActive(true);
                christmasBoxes[i].SetId(todayElements[i]);

                christmasBoxes[i].SetOpened(isClaimed);
            }
            else
            {
                christmasBoxes[i].gameObject.SetActive(false);
            }
        }

        rewardedText.text = string.Format("받은 선물 {0}/{1}", chiristmasSystem.GetRewardedCount(), chiristmasSystem.TotalRewardCount());
    }

    public void OpenMessagePopup(ChiristmasSystem.ChiristmasElement element)
    {
        popupAgent.PushPopup("Popup/ChristmasMessagePopup").GetComponent<ChristmasMessagePopup>().SetElement(element);
    }
}
