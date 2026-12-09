using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[DatabaseDependency(typeof(ArtifactInfoDB))]
public class ArtifactCollectionInfoDatabase : Database
{
    public class ArtifactLevelInfo
    {
        public int level;
        public int reqPiece; // req to next level;
        public float artifactPercent;
        public float outgameAttackandHP;
    }  

    public class ArtifactGradeInfo
    {
        public int grade;
        public int maxLevel;
    }  

    public class ArtifactGachaInfo
    {
        public int level;
        public float[] gradeRatio;
        public int nextLevelCount;
        public int levelUpBonus;
    }

    public ArtifactCollectionInfoDatabase()
    {
        LoadLevelInfo();
        LoadGradeInfo();
        LoadGachaInfo();
    }

    public Dictionary<int, ArtifactLevelInfo> artifactLevelInfo = new Dictionary<int, ArtifactLevelInfo>();
    public Dictionary<int, ArtifactGradeInfo> artifactGradeInfo = new Dictionary<int, ArtifactGradeInfo>();
    public Dictionary<int, ArtifactGachaInfo> artifactGachaInfo = new Dictionary<int, ArtifactGachaInfo>();

    public void LoadLevelInfo()
    {
        var table = ReadResource("Table/artifact_level");

        for (int i = 0; i < table.Count; i++)
        {
            var data = new ArtifactLevelInfo();
            data.level = GetInt(table[i], "level");
            data.reqPiece = GetInt(table[i], "cost");
            data.artifactPercent = GetFloat(table[i], "artifact_percent");
            data.outgameAttackandHP = GetFloat(table[i], "outgame_attackandHP");

            artifactLevelInfo.Add(data.level, data);
        }
    }

    public void LoadGradeInfo()
    {
        var table = ReadResource("Table/artifact_grade");

        for (int i = 0; i < table.Count; i++)
        {
            var data = new ArtifactGradeInfo();
            data.grade = GetInt(table[i], "grade");
            data.maxLevel = GetInt(table[i], "max_level");

            if(artifactGradeInfo.ContainsKey(data.grade) == false)
                artifactGradeInfo.Add(data.grade, data);
        }
    }

    public void LoadGachaInfo()
    {
        var table = ReadResource("Table/artifact_gacha");

        for (int i = 0; i < table.Count; i++)
        {
            var data = new ArtifactGachaInfo();
            data.level = GetInt(table[i], "gacha_level");
            int maxGrade = 3;
            data.gradeRatio = new float[maxGrade + 1];

            for (int j = 0; j <= maxGrade; j++)
            {
                data.gradeRatio[j] = GetFloat(table[i], "grade_" + j);
            }
            data.nextLevelCount = GetInt(table[i], "next_level_count");
            data.levelUpBonus = GetInt(table[i], "level_up_bonus");

            if(artifactGachaInfo.ContainsKey(data.level) == false)
                artifactGachaInfo.Add(data.level, data);
        }
    }

    public ArtifactLevelInfo GetArtifactLevelInfo(int level)
    {
        if (artifactLevelInfo.ContainsKey(level))
        {
            return artifactLevelInfo[level];
        }
        return null;
    }

    public ArtifactGradeInfo GetArtifactGradeInfoToId(int id)
    {
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        ArtifactInfoDB.Artifact artifact = artifactInfoDB.ArtifactDic[id];
        if (artifact == null)
        {
            return null;
        }

        return GetArtifactGradeInfo(artifact.grade);
    }

    public ArtifactGradeInfo GetArtifactGradeInfo(int grade)
    {
        if (artifactGradeInfo.ContainsKey(grade))
        {
            return artifactGradeInfo[grade];
        }
        return null;
    }

    public ArtifactGachaInfo GetArtifactGachaInfo(int level)
    {
        if (artifactGachaInfo.ContainsKey(level))
        {
            return artifactGachaInfo[level];
        }
        return null;
    }
    
    public int[] GetGachaResult(int level, int count)
    {
        var gachaInfo = GetArtifactGachaInfo(level);
        if (gachaInfo == null)
        {
            return null;
        }

        int[] result = new int[count];
        for (int i = 0; i < count; i++)
        {
            int grade = 0;
            float max = gachaInfo.gradeRatio.Sum();
            float rand = Random.Range(0f, max);
            float sum = 0;
            for (int j = 0; j < gachaInfo.gradeRatio.Length; j++)
            {
                sum += gachaInfo.gradeRatio[j];
                if (rand < sum)
                {
                    grade = j;
                    break;
                }
            }
            result[i] = grade;
        }


        for( int i = 0; i < count; ++i)
        {
            ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();

            ArtifactInfoDB.Artifact[] artifacts = artifactInfoDB.GetArtifactsToGrade(result[i]);

            if (artifacts.Length == 0)
            {
                result[i] = 501;
                continue;
            }

            result[i] = artifacts[Random.Range(0, artifacts.Length)].id;
        }

        return result;
    }
}
