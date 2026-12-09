using TMPro;
using UnityEngine;
using UniRx;

public class AnotherStorySelectUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private ItemIconUI[] dropItemIcons;

    public AnotherStoryThemaInfoDatabase.AnotherStoryInfo storyInfo;

    public Subject<int> OnClickSelectButton = new Subject<int>();

    [SerializeField] private int id;

    public void Start()
    {
        AnotherStoryThemaInfoDatabase anotherStoryInfoDatabase = DatabaseCenter.Get<AnotherStoryThemaInfoDatabase>();
        SetStoryInfo(anotherStoryInfoDatabase.GetAnotherStoryInfo(id));
    }


    public void SetStoryInfo(AnotherStoryThemaInfoDatabase.AnotherStoryInfo info)
    {
        storyInfo = info;
        titleText.text = info.name;

        AnotherStageDBFactory anotherStageDBFactory = DatabaseCenter.Get<AnotherStageDBFactory>();
        AnotherStoryStageDB anotherStoryStageDB = anotherStageDBFactory.GetAnotherStoryStageDB(info.id);
        int clearedStages = anotherStoryStageDB.GetLastClearStageData().stage;
        progressText.text = $"진행도: {clearedStages}/{info.max_stage}";

        int[] dropItemIDs = info.GetDropItemIDs();
        for (int i = 0; i < dropItemIcons.Length; i++)
        {
            if (i < dropItemIDs.Length)
            {
                dropItemIcons[i].SetItem(dropItemIDs[i], 0);
                dropItemIcons[i].gameObject.SetActive(true);
            }
            else
            {
                dropItemIcons[i].gameObject.SetActive(false);
            }
        }
    }

    public void OnClickSelect()
    {
        OnClickSelectButton.OnNext(storyInfo.id);
    }
}
