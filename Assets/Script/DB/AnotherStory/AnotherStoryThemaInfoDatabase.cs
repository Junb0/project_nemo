using UnityEngine;
using System.Collections.Generic;

public class AnotherStoryThemaInfoDatabase : Database
{
    [System.Serializable]
    public class AnotherStoryInfo
    {
        [CSVColumn] public int id;
        [CSVColumn] public string name;
        [CSVColumn] public int min_diff;
        [CSVColumn] public int max_diff;
        [CSVColumn] public string drop_table;
        [CSVColumn] public int max_stage;
        [CSVColumn] public string intro;
        [CSVColumn] public string chapter_special;

        public int[] GetDropItemIDs()
        {
            if (string.IsNullOrEmpty(drop_table))
                return new int[0];

            string[] parts = drop_table.Split('/');
            int[] itemIDs = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                int.TryParse(parts[i], out itemIDs[i]);
            }
            return itemIDs;
        }
    }


    private Dictionary<int, AnotherStoryInfo> anotherStoryInfoDict = new Dictionary<int, AnotherStoryInfo>();

    public AnotherStoryThemaInfoDatabase()
    {
        var data = TableManager.Get<AnotherStoryInfo>("Table/another_story_thema_info");

        foreach (var info in data)
        {
            anotherStoryInfoDict.Add(info.id, info);
        }
    }

    public AnotherStoryInfo GetAnotherStoryInfo(int id)
    {
        AnotherStoryInfo info;
        anotherStoryInfoDict.TryGetValue(id, out info);
        return info;
    }

    public List<AnotherStoryInfo> GetAllAnotherStoryThemaInfo()
    {
        return new List<AnotherStoryInfo>(anotherStoryInfoDict.Values);
    }
}
