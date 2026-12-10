using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using TMPro;
using System.Linq;

public class LabTree : MonoBehaviour
{
    [SerializeField] private LabTreeNode[] labTreeNodes;
    // [SerializeField] private LabTreeUpgradeUI labTreeUpgradeUILeft;
    // [SerializeField] private LabTreeUpgradeUI labTreeUpgradeUIRight;
    [SerializeField] private LabTreeUpgradeUI labTreeUpgradeUI;
    [SerializeField] private RectTransform labTreeUpgradeUIAnchor;
    [SerializeField] private LabTreeNodeLine labTreeNodeLinePrefab;
    [SerializeField] private Transform content;
    [SerializeField] private TextMeshProUGUI pointText;

    [SerializeField] private float yDistance = 100f;
    [SerializeField] private float xDistance = 50f;
    public void Awake()
    {
        if (SteamMode.Enabled)
        {
            // 스팀판: 표에 없는 노드는 숨기고, 남은 노드를 행 번호(id/10) 순서대로 빈 행 없이 다시 놓는다.
            var info = DatabaseCenter.Get<LabTreeInfoDatabase>();
            var ids = new HashSet<int>(info.GetLapTreeIds());
            foreach (var node in labTreeNodes) node.gameObject.SetActive(ids.Contains(node.Id));
            labTreeNodes = labTreeNodes.Where(node => ids.Contains(node.Id)).ToArray();
            float xd = Mathf.Max(xDistance, 220f), yd = Mathf.Max(yDistance, 170f);
            int[] rowsY = labTreeNodes.Select(node => node.Id / 10).Distinct().OrderBy(y => y).ToArray();
            for (int r = 0; r < rowsY.Length; ++r)
            {
                LabTreeNode[] row = labTreeNodes.Where(node => node.Id / 10 == rowsY[r]).ToArray();
                float x0 = -xd * (row.Length - 1) / 2f;
                for (int j = 0; j < row.Length; ++j)
                    row[j].GetComponent<RectTransform>().anchoredPosition = new Vector2(x0 + xd * j, (r + 1) * yd + 100);
            }
            RectTransform steamContent = content.GetComponent<RectTransform>();
            steamContent.sizeDelta = new Vector2(steamContent.sizeDelta.x, yd * (rowsY.Length + 1) + 200);
            SubscribeNodeClick();
            return;
        }
        int maxId = labTreeNodes.Max(labTreeNode => labTreeNode.Id);
        for(int i = 10; i <= maxId; i += 10)
        {
            float y = i / 10;
            LabTreeNode[] rows = labTreeNodes.Where(labTreeNode => y == labTreeNode.Id / 10).ToArray();

            float startX = -xDistance * (rows.Length - 1) / 2f;
            for(int j = 0; j < rows.Length; ++j)
            {
                rows[j].GetComponent<RectTransform>().anchoredPosition = new Vector2(startX + xDistance * j, y * yDistance + 100);
            }
        }

        RectTransform contentRectTransform = content.GetComponent<RectTransform>();
        contentRectTransform.sizeDelta = new Vector2(contentRectTransform.sizeDelta.x, yDistance * (maxId / 10 + 1) + 200);
        SubscribeNodeClick();
    }

    private void SubscribeNodeClick()
    {

        labTreeNodes.Select(labTreeNode => labTreeNode.OnLabTreeNodeClick)
            .Merge()
            .Subscribe(delegate (GameObject obj)
            {
                // labTreeUpgradeUILeft.gameObject.SetActive(false);
                // labTreeUpgradeUIRight.gameObject.SetActive(false);

                RectTransform rectTransform = obj.GetComponent<RectTransform>();
                // LabTreeUpgradeUI labTreeUpgradeUI = rectTransform.anchoredPosition.x > 0f ? labTreeUpgradeUILeft : labTreeUpgradeUIRight;

                labTreeUpgradeUI.SetId(obj.GetComponent<LabTreeNode>().Id);
                // labTreeUpgradeUI.gameObject.SetActive(true);

                // var animation = labTreeUpgradeUI.GetComponent<Animation>();
                // animation.Stop();
                // animation.Play();

                // labTreeUpgradeUIAnchor.anchoredPosition = obj.GetComponent<RectTransform>().anchoredPosition;
            })
            .AddTo(this.gameObject);
    }

    public void Start()
    {
        Init();
        LabTreeDB labTreeDB = DatabaseCenter.Get<LabTreeDB>();

        labTreeDB.OnLabTreeLevelUp
            .Subscribe(labTreeID => Init())
            .AddTo(this.gameObject);

        SetLabTreeModeLine();
    }

    public void OnEnable()
    {
        Observable.NextFrame()
            .Subscribe(_ => SelectNow())
            .AddTo(this.gameObject);
    }

    public void SelectNow()
    {
        for(int i = 0; i < labTreeNodes.Length; ++i)
        {
            if(!labTreeNodes[i].IsMaxLevel)
            {
                labTreeUpgradeUI.SetId(labTreeNodes[i].Id);
                break;
            }
        }
    }

    public void Init()
    {
        if (SteamMode.Enabled) { pointText.text = $"원정 훈장 {DatabaseCenter.Get<SteamMetaDB>().Medals}"; return; }
        int points = DatabaseCenter.Get<LabTreePointDB>().Data.value;
        pointText.text = string.Format("{00} pts", points);
    }

    public void SpawnLabTreeNodeLine(LabTreeNode startNode, LabTreeNode endNode)
    {
        LabTreeNodeLine labTreeNodeLine = Instantiate(labTreeNodeLinePrefab, content);
        labTreeNodeLine.transform.SetAsFirstSibling();
        labTreeNodeLine.SetLine(startNode, endNode);
    }

    public void SetLabTreeModeLine()
    {
        LabTreeDB labTreeDB = DatabaseCenter.Get<LabTreeDB>();
        LabTreeInfoDatabase labTreeInfoDatabase = DatabaseCenter.Get<LabTreeInfoDatabase>();

        foreach(LabTreeNode labTreeNode in labTreeNodes)
        {
            labTreeNode.Init(labTreeNode.Id);
        }

        foreach(LabTreeNode labTreeNode in labTreeNodes)
        {
            LabTreeInfoDatabase.LabTreeInfo labTreeInfo = labTreeInfoDatabase.GetLabTreeInfo(labTreeNode.Id);
            int labTreeLevel = labTreeDB.GetLabTreeLevel(labTreeNode.Id);

            foreach(int labTreeChildId in labTreeInfo.labTreePrerequisites.Keys)
            {
                LabTreeNode childLabTreeNode = labTreeNodes.Where(labTreeNode => labTreeNode.Id == labTreeChildId).FirstOrDefault();

                if(childLabTreeNode == null)
                {
                    continue;
                }

                SpawnLabTreeNodeLine(labTreeNode, childLabTreeNode);
            }
        }
    }
}
