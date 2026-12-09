using UnityEngine;
using System.Collections.Generic;

public class VillageBuildingStatPopup : MonoBehaviour
{
    [SerializeField] private VillageStatusTextRow statusTextRowPrefab;
    [SerializeField] private Transform statusTextRowParent;

    public void SetInfo(int id)
    {
        ClearStatusTextRows();

        VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();
        List<VillageBuildLevelInfoData> levelInfoList = villageInfoDatabase.GetVillageBuildLevelInfoDataList(id);
        for (int i = 0; i < levelInfoList.Count; i++)
        {
            VillageBuildLevelInfoData levelInfo = levelInfoList[i];
            VillageStatusTextRow statusTextRow = Instantiate(statusTextRowPrefab, statusTextRowParent);
            statusTextRow.SetInfo(id, levelInfo.level);
        }
    }

    private void ClearStatusTextRows()
    {
        for (int i = 0; i < statusTextRowParent.childCount; i++)
        {
            Destroy(statusTextRowParent.GetChild(i).gameObject);
        }
    }
}
