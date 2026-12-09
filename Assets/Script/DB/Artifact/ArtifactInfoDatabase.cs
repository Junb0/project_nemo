using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ArtifactInfoDatabase : Database
{
    public class ArtifactInfoData
    {
        public int id;
        public string name;
        public string description;
        public int grade;
    }    

    private Dictionary<int, ArtifactInfoData> data = new Dictionary<int, ArtifactInfoData>();

    public ArtifactInfoDatabase()
    {
    }

    public ArtifactInfoData[] GetArtifactInfoDataToGrade(int grade)
    {
        return data.Values.Where(x => x.grade == grade).ToArray();
    }

    public int GetRandomGrade()
    {
        int[] gradeRatio = new int[5];
        gradeRatio[0] = 10;
        gradeRatio[1] = 5;
        // gradeRatio[2] = 3;
        // gradeRatio[3] = 1;

        int total = 0;

        for (int i = 0; i < gradeRatio.Length; i++)
        {
            total += gradeRatio[i];
        }

        int random = Random.Range(0, total);

        for (int i = 0; i < gradeRatio.Length; i++)
        {
            random -= gradeRatio[i];
            if (random < 0)
            {
                return i;
            }
        }

        return 0;
    }

    public ArtifactInfoData GetArtifactInfo(int id)
    {
        if (!data.ContainsKey(id))
        {
            return null;
        }
        return data[id];
    }

    public ArtifactInfoData[] GetAllArtifactInfo()
    {
        return new List<ArtifactInfoData>(data.Values).ToArray();
    }
}
