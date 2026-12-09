using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using UniRx;
using UnityEngine.UI;
using TMPro;

public class AttenDancePopup : MonoBehaviour
{
    private Dictionary<int, AttenDancePopupIndex> popupIndexDict = new Dictionary<int, AttenDancePopupIndex>();
    private Dictionary<int, Button> popupButtonDict = new Dictionary<int, Button>();

    [Inject] private AttendanceSystem attendanceSystem;
    [Inject] private DiContainer diContainer;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private Button tagButtonPrefab;
    [SerializeField] private Transform buttonTransform;
    [SerializeField] private Transform indexTransform;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private Button allClaimButton;
    private List<Attendance> viewAttendances = new List<Attendance>();
    private Attendance currentAttendance;

    private bool isStart = false;
    public void Start()
    {
        viewAttendances = attendanceSystem.GetViewAttendances();

        for (int i = 0; i < viewAttendances.Count; ++i)
        {
            if (popupIndexDict.ContainsKey(viewAttendances[i].Id) == false)
            {
                AttenDancePopupIndex prefab = AddressableLoader.Load<GameObject>("AttendanceIndex/" + viewAttendances[i].Id).GetComponent<AttenDancePopupIndex>();
                AttenDancePopupIndex newIndex = diContainer.InstantiatePrefabForComponent<AttenDancePopupIndex>(prefab, indexTransform);
                newIndex.SetAttendance(viewAttendances[i]);
                popupIndexDict.Add(viewAttendances[i].Id, newIndex);

                int id = viewAttendances[i].Id;
                Button newButton = Instantiate(tagButtonPrefab, buttonTransform);
                newButton.onClick.AddListener(() =>
                {
                    SetViewId(id);
                });

                newButton.GetComponentInChildren<TextMeshProUGUI>().text = viewAttendances[i].Info.name;
                popupButtonDict.Add(viewAttendances[i].Id, newButton);
            }
        }

        SetViewId(viewAttendances[0].Id);
        isStart = true;
    }

    public void OnEnable()
    {
        if(isStart)
        {
            if(viewAttendances.Count > 0)
                SetViewId(viewAttendances[0].Id);
        }
    }

    public void SetViewId(int id)
    {
        int[] keys = popupIndexDict.Keys.ToArray();

        for (int i = 0; i < keys.Length; ++i)
        {
            if (keys[i] == id)
            {
                popupIndexDict[keys[i]].gameObject.SetActive(true);
            }
            else
            {
                popupIndexDict[keys[i]].gameObject.SetActive(false);
            }
        }

        int[] buttonKeys = popupButtonDict.Keys.ToArray();
        for (int i = 0; i < buttonKeys.Length; ++i)
        {
            if (buttonKeys[i] == id)
            {
                popupButtonDict[buttonKeys[i]].interactable = false;
            }
            else
            {
                popupButtonDict[buttonKeys[i]].interactable = true;
            }
        }


        currentAttendance = viewAttendances.FirstOrDefault(x => x.Id == id);
        popupIndexDict[id].SetAttendance(currentAttendance);
        titleText.text = currentAttendance.Info.name;

        progressText.text = string.Format("{0}/{1}일차", currentAttendance.GetCurrentDay(), currentAttendance.GetMaxDay());
        allClaimButton.interactable = (currentAttendance.IsOpenPopup());
    }

    public void OnClickAllClaimButton()
    {
        if (currentAttendance == null)
        {
            return;
        }

        if (currentAttendance.IsOpenPopup())
        {
            List<ItemArgs> items = currentAttendance.AllClaim();
            SetViewId(currentAttendance.Id);
            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(items);
        }
    }
}
