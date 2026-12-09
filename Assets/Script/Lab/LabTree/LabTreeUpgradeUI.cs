using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;
using JetBrains.Annotations;
using System.Numerics;

public class LabTreeUpgradeUI : MonoBehaviour
{
    private int id;
    [SerializeField] private LabTreeNode labTreeNode;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private GameObject nowStatObject;
    [SerializeField] private GameObject afterStatObject;
    [SerializeField] private TextMeshProUGUI nowStatText;
    [SerializeField] private TextMeshProUGUI afterStatText;


    [SerializeField] private TextMeshProUGUI costText;

    [SerializeField] private Button upgradeButton;


    public void SetId(int id)
    {
        this.id = id;
    
        LabTreeInfoDatabase labTreeInfoDatabase = DatabaseCenter.Get<LabTreeInfoDatabase>();
        LabTreeDB labTreeDB = DatabaseCenter.Get<LabTreeDB>();

        LabTreeInfoDatabase.LabTreeInfo labTreeInfo = labTreeInfoDatabase.GetLabTreeInfo(id);
        int labTreeLevel = labTreeDB.GetLabTreeLevel(id);

        ItemsDB itemDb = DatabaseCenter.Get<ItemsDB>();
        BigInteger haveCost = SteamMode.Enabled ? DatabaseCenter.Get<SteamMetaDB>().Medals : itemDb.GetItem(51).value; // 스팀판: 원정 훈장

        labTreeNode.Init(id);
        nameText.text = labTreeInfo.name;
        LabTreeInfoDatabase.LabTreeLevelData labTreeLevelData = labTreeInfo.GetLabTreeLevelData(labTreeLevel);
        LabTreeInfoDatabase.LabTreeLevelData labTreeLevelDataNext = labTreeInfo.GetLabTreeLevelData(labTreeLevel + 1);
        OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();

        if(labTreeLevel == 0)
        {
            nowStatObject.SetActive(true);
            nowStatText.text = "미해금";
            afterStatText.text = outGameValueInfoDatabase.GetOutGameValueText(labTreeInfo.outGameValueType, labTreeLevelDataNext.labTreeStatValue);
            afterStatObject.SetActive(true);
        }
        else if(labTreeLevel == labTreeInfo.labTreeMaxLevel)
        {
            nowStatText.text = outGameValueInfoDatabase.GetOutGameValueText(labTreeInfo.outGameValueType, labTreeLevelData.labTreeStatValue);
            nowStatObject.SetActive(true);
            afterStatObject.SetActive(false);
        }
        else
        {
            nowStatObject.SetActive(true);
            afterStatObject.SetActive(true);

            nowStatText.text = outGameValueInfoDatabase.GetOutGameValueText(labTreeInfo.outGameValueType, labTreeLevelData.labTreeStatValue);
            afterStatText.text = outGameValueInfoDatabase.GetOutGameValueText(labTreeInfo.outGameValueType, labTreeLevelDataNext.labTreeStatValue);
        }

        costText.text = string.Format("({00}/{01})", haveCost, labTreeLevelDataNext.labTreeCost);

        bool condition2 = labTreeLevel >= labTreeInfo.labTreeMaxLevel;
        bool condition3 = false;
        bool condition4 = haveCost < labTreeLevelDataNext.labTreeCost;
        Dictionary<int, int> labTreePrerequisites = labTreeInfoDatabase.GetLabTreePrerequisites(id);
        foreach (var labTreePrerequisite in labTreePrerequisites)
        {
            if (labTreeDB.GetLabTreeLevel(labTreePrerequisite.Key) < labTreePrerequisite.Value)
            {
                condition3 = true;
                break;
            }
        }

        upgradeButton.interactable = !(condition2 || condition3 || condition4);
    }

    public void OnUpgrade()
    {
        LabTreeDB labTreeDB = DatabaseCenter.Get<LabTreeDB>();
        LabTreeInfoDatabase labTreeInfoDatabase = DatabaseCenter.Get<LabTreeInfoDatabase>();

        LabTreeInfoDatabase.LabTreeInfo labTreeInfo = labTreeInfoDatabase.GetLabTreeInfo(id);
        int labTreeLevel = labTreeDB.GetLabTreeLevel(id);

        if(labTreeLevel == labTreeInfo.labTreeMaxLevel)
        {
            return;
        }

        // DatabaseCenter.Get<LabTreePointDB>().Data.Add(-1);
        ItemsDB itemDb = DatabaseCenter.Get<ItemsDB>();
        int cost = labTreeInfo.GetLabTreeLevelData(labTreeLevel + 1).labTreeCost;
        if (SteamMode.Enabled) { if (!DatabaseCenter.Get<SteamMetaDB>().SpendMedals(cost)) return; }
        else itemDb.AddItem(51, -cost);
        // if(labTreeInfoDatabase.GetLabTreeCost(id) > DatabaseCenter.Get<GoldDB>().Data.value)
        // {
        //     return;
        // }

        if (!labTreeDB.AddLabTreeLevel(id))
        {
            return;
        }

        // DatabaseCenter.Get<GoldDB>().Data.Add(-labTreeInfoDatabase.GetLabTreeCost(id));
        SetId(id);
    }
}
