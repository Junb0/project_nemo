using UnityEngine;
using System.Collections.Generic;

public class VillageNemoInfoDatabase : Database
{
    [System.Serializable]
    public class VillageNemoInfo
    {
        [CSVColumn] public int unit_id;
        [CSVColumn] public string script;
    }

    public Dictionary<int, List<VillageNemoInfo>> villageNemoInfoDic = new Dictionary<int, List<VillageNemoInfo>>();


    public VillageNemoInfoDatabase()
    {
        List<VillageNemoInfo> datas = TableManager.Get<VillageNemoInfo>("Table/village_nemo_text");

        for(int i = 0; i < datas.Count; i++)
        {
            if (!villageNemoInfoDic.ContainsKey(datas[i].unit_id))
            {
                villageNemoInfoDic.Add(datas[i].unit_id, new List<VillageNemoInfo>());
            }

            villageNemoInfoDic[datas[i].unit_id].Add(datas[i]);
        }
    }


    public Sprite GetSprite(int unitId)
    {
        return AddressableLoader.GetSprite("Village/" + unitId);
    }

    public string GetRandomText(int unitId)
    {
        if (!villageNemoInfoDic.ContainsKey(unitId))
        {
            return string.Empty;
        }

        List<VillageNemoInfo> infoList = villageNemoInfoDic[unitId];
        int randomIndex = Random.Range(0, infoList.Count);
        return infoList[randomIndex].script;
    }
}
