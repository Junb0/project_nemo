using UnityEngine;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using System.Collections.Generic;
using TMPro;

public class DisplayUnitList : MonoBehaviour
{
    public enum SortType
    {
        Grade,
        Level,
    }

    [SerializeField]
    private Transform haveContent;
    [SerializeField]
    private Transform unhaveContent;

    [SerializeField] private TextMeshProUGUI sortText;
    [SerializeField] private TextMeshProUGUI haveCountText;

    [SerializeField]
    private DisplayUnitElement displayUnitElementPrefab;

    // [SerializeField]
    private NemoInfoUI displayUnitInformation;

    [SerializeField] private PopupAgent popupAgent;

    [SerializeField] private VerticalLayoutGroup allContentLayoutGroup;

    private SortType sortType = SortType.Grade;

    private int _hasUnitCount = 0;
    private List<DisplayUnitElement> spawnedDisplayUnitElements = new List<DisplayUnitElement>();
    public List<DisplayUnitElement> SpawnedDisplayUnitElements => spawnedDisplayUnitElements;


    public void OnEnable()
    {
        if (PlayerPrefs.HasKey("NemoSortType"))
        {
            sortType = (SortType)PlayerPrefs.GetInt("NemoSortType");
        }
        else
        {
            sortType = SortType.Grade;
        }
        // displayUnitInformation.gameObject.SetActive(false);
        Initialize();
        EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.ViewNemoCollection, 1));

        Observable.NextFrame().Take(1).Subscribe(_ =>
        {
            allContentLayoutGroup.enabled = false;
            allContentLayoutGroup.enabled = true;
        });
    }

    public void OnChangeSort()
    {
        if (sortType == SortType.Grade)
        {
            sortType = SortType.Level;
        }
        else
        {
            sortType = SortType.Grade;
        }
        PlayerPrefs.SetInt("NemoSortType", (int)sortType);
        ReSort();
        SetSortText();
    }

    public void SetSortText()
    {
        if (sortType == SortType.Grade)
        {
            sortText.text = "등급순";
        }
        else
        {
            sortText.text = "레벨순";
        }
    }   

    public void Initialize()
    {
        Clear();
        SetSortText();

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        int[] hasUnit = userNemoDB.GetHasNemoIds();

        int[] nemoIds = nemoInfoDB.NemoInfoDataDic.Keys.ToArray();

        haveCountText.text = string.Format("{0}/{1}", hasUnit.Length, nemoIds.Length);

        if(sortType == SortType.Grade)
        {
            nemoIds = nemoIds.OrderByDescending(id => userNemoDB.GetNemoResultGrade(id))
                .ThenByDescending(id => userNemoDB.GetLevel(id))
                .ToArray();
        }
        else
        {
            nemoIds = nemoIds.OrderByDescending(id => userNemoDB.GetLevel(id))
                .ThenByDescending(id => userNemoDB.GetNemoResultGrade(id))
                .ToArray();
        }

        for (int i = 0; i < nemoIds.Length; ++i)
        {
            DisplayUnitElement instance = Instantiate(displayUnitElementPrefab, haveContent);
            instance.gameObject.SetActive(true);
            spawnedDisplayUnitElements.Add(instance);

            Button button = instance.GetComponent<Button>();

            int id = nemoIds[i];
            button.onClick.AddListener(() => OnClickDisplayUnitIcon(id));
            instance.SetId(id);

            NemoInfoDatabase.NemoInfoData nemoInfo = nemoInfoDB.GetNemoInfo(id);

            if(hasUnit.Contains(nemoInfo.id))
            {
                instance.transform.parent = haveContent;
                // instance.transform.SetSiblingIndex(_hasUnitCount);
                instance.SetHasNemo(true);
                _hasUnitCount++;
            }
            else
            {
                instance.transform.parent = unhaveContent;
                // instance.transform.SetAsLastSibling();
                instance.SetHasNemo(false);
            }

        }
    }

    public void ReSort()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        int[] hasUnit = userNemoDB.GetHasNemoIds();
        _hasUnitCount = 0;

        if(sortType == SortType.Grade)
        {
            spawnedDisplayUnitElements = spawnedDisplayUnitElements.OrderByDescending(slot => userNemoDB.GetNemoResultGrade(slot.ID))
                .ThenByDescending(slot => userNemoDB.GetLevel(slot.ID)).ToList();
        }
        else
        {
            spawnedDisplayUnitElements = spawnedDisplayUnitElements.OrderByDescending(slot => userNemoDB.GetLevel(slot.ID))
                .ThenByDescending(slot => userNemoDB.GetNemoResultGrade(slot.ID)).ToList();
        }
        for(int i = 0; i < spawnedDisplayUnitElements.Count; ++i)
        {
            if(hasUnit.Contains(spawnedDisplayUnitElements[i].ID))
            {
                spawnedDisplayUnitElements[i].transform.parent = haveContent;
                spawnedDisplayUnitElements[i].transform.SetSiblingIndex(_hasUnitCount);
                spawnedDisplayUnitElements[i].SetHasNemo(true);
                _hasUnitCount++;
            }
            else
            {
                spawnedDisplayUnitElements[i].transform.parent = unhaveContent;
                spawnedDisplayUnitElements[i].transform.SetAsLastSibling();
                spawnedDisplayUnitElements[i].SetHasNemo(false);
            }

        }
    }

    public void OnClickDisplayUnitIcon(int id)
    {
        displayUnitInformation = popupAgent.PushPopup("Popup/UnitInfo").GetComponent<NemoInfoUI>();
      
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int specLevel = userNemoDB.GetLevel(id);
        int realLevel = userNemoDB.GetNemoData(id).level;

        // displayUnitInformation.gameObject.SetActive(true);
        displayUnitInformation.SetId(id, realLevel, specLevel);
    }

    public void Clear()
    {
        foreach (var element in spawnedDisplayUnitElements)
        {
            Destroy(element.gameObject);
        }
        spawnedDisplayUnitElements.Clear();
        _hasUnitCount = 0;
    }
}