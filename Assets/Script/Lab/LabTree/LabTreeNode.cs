using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using System.Linq;
using UnityEngine.UI;

public class LabTreeNode : MonoBehaviour
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite disableSprite;
    [SerializeField] private Sprite canLevelUpSprite;
    [SerializeField] private Sprite maxLevelSprite;

    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private SlicedFilledImage levelBar;
    [SerializeField] private Image iconImage;

    [SerializeField] private int id;
    public int Id
    {
        get{ return id; }
    }
    public readonly ReactiveProperty<bool> isCanLevelUp = new ReactiveProperty<bool>(false);
    public readonly ReactiveProperty<bool> isCanReach = new ReactiveProperty<bool>(false);

    private bool isMaxLevel = false;
    public bool IsMaxLevel
    {
        get { return isMaxLevel; }
    }
    public readonly Subject<GameObject> OnLabTreeNodeClick = new Subject<GameObject>();

    private CompositeDisposable disposables = new CompositeDisposable();

    public void Start()
    {
        Init(id);
        LabTreeDB labTreeDB = DatabaseCenter.Get<LabTreeDB>();

        labTreeDB.OnLabTreeLevelUp
            .Where(labTreeId => labTreeId == id)
            .Subscribe(labTreeId => Init(labTreeId))
            .AddTo(this.gameObject);
    }

    public void SetBackgroundImage()
    {
        if (isMaxLevel)
        {
            backgroundImage.sprite = maxLevelSprite;
        }
        else if (isCanLevelUp.Value && isCanReach.Value)
        {
            backgroundImage.sprite = canLevelUpSprite;
        }
        else
        {
            backgroundImage.sprite = disableSprite;
        }
    }

    public void Init(int id)
    {
        if(id == 0)
        {
            return;
        }
        this.id = id;

        disposables.Clear();

        LabTreeDB labTreeDB = DatabaseCenter.Get<LabTreeDB>();
        LabTreeInfoDatabase labTreeInfoDatabase = DatabaseCenter.Get<LabTreeInfoDatabase>();

        LabTreeInfoDatabase.LabTreeInfo labTreeInfo = labTreeInfoDatabase.GetLabTreeInfo(id);
        int labTreeLevel = labTreeDB.GetLabTreeLevel(id);

        levelText.text = labTreeLevel.ToString() + " / " + labTreeInfo.labTreeMaxLevel.ToString();
        levelBar.fillAmount = (float)labTreeLevel / (float)labTreeInfo.labTreeMaxLevel;
        iconImage.sprite = AddressableLoader.GetSprite("Image/LabTree/" + labTreeInfo.outGameValueType.ToString());

        if(labTreeLevel == labTreeInfo.labTreeMaxLevel)
        {
            levelText.text = "MAX";
        }

        isCanLevelUp.Value = IsCanLevelUp();
        isCanReach.Value = IsCanReach();

        SetBackgroundImage();

        disposables.Add(labTreeDB.OnLabTreeLevelUp
            .Where(labTreeId => labTreeId == id)
            .Subscribe(labTreeId => ReLoad())
            .AddTo(this.gameObject));

        int[] prerequisites = labTreeInfoDatabase.GetLabTreePrerequisites(id).Keys.ToArray();
        for(int i = 0; i < prerequisites.Length; ++i)
        {
            int preId = prerequisites[i];

            disposables.Add(labTreeDB.OnLabTreeLevelUp
                .Where(labTreeId => labTreeId == preId)
                .Subscribe(labTreeId => ReLoad())
                .AddTo(this.gameObject));
        }
    }

    private void ReLoad()
    {
        Init(id);
    }

    private bool IsCanLevelUp()
    {
        LabTreeInfoDatabase labTreeInfoDatabase = DatabaseCenter.Get<LabTreeInfoDatabase>();
        LabTreeDB labTreeDB = DatabaseCenter.Get<LabTreeDB>();

        LabTreeInfoDatabase.LabTreeInfo labTreeInfo = labTreeInfoDatabase.GetLabTreeInfo(id);
        int labTreeLevel = labTreeDB.GetLabTreeLevel(id);

        if(labTreeLevel >= labTreeInfo.labTreeMaxLevel)
        {
            isMaxLevel = true;
            return false;
        }
        
        isMaxLevel = false;
        return true;
    }

    private bool IsCanReach()
    {
        LabTreeInfoDatabase labTreeInfoDatabase = DatabaseCenter.Get<LabTreeInfoDatabase>();
        LabTreeDB labTreeDB = DatabaseCenter.Get<LabTreeDB>();

        Dictionary<int, int> labTreePrerequisites = labTreeInfoDatabase.GetLabTreePrerequisites(id);

        foreach (var labTreePrerequisite in labTreePrerequisites)
        {
            if (labTreeDB.GetLabTreeLevel(labTreePrerequisite.Key) < labTreePrerequisite.Value)
            {
                return false;
            }
        }

        return true;
    }

    public void OnClick()
    {
        OnLabTreeNodeClick.OnNext(this.gameObject);
    }
}
