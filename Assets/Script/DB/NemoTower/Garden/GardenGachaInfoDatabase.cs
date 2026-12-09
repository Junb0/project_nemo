using UnityEngine;
using System.Collections.Generic;

public class GardenGachaInfoDatabase : Database
{
    [System.Serializable]
    public class GardenGachaInfo
    {
        [CSVColumn] public int ratio;
        [CSVColumn] public int item_id;
        [CSVColumn] public int item_amount;
    }

    private List<GardenGachaInfo> gardenGachaInfos = new List<GardenGachaInfo>();

    public GardenGachaInfoDatabase()
    {
        List<GardenGachaInfo> list = TableManager.Get<GardenGachaInfo>("Table/garden_shop_gacha");

        foreach (GardenGachaInfo info in list)
        {
            gardenGachaInfos.Add(info);
        }
    }

    public List<GardenGachaInfo> GetGardenGachaInfos()
    {
        return gardenGachaInfos;
    }
}
