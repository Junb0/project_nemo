using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using System;

public class ArtifactInfoDB : Database
{
    public enum productType
    {
        artifact,
        scroll
    }
    public enum WeaponStyle
    {
        Attack = 1,
        Deffense = 2,
    }
    public class ArtifactStat
    {
        public Dictionary<StatType, float> statDic = new Dictionary<StatType, float>();

        public ArtifactStat()
        {
            for (int i = 0; i < System.Enum.GetValues(typeof(StatType)).Length; i++)
            {
                statDic.Add((StatType)i, 0);
            }
        }
    }

    public class Artifact
    {
        public int id;
        public string name;
        public string desc;
        public int grade;
        public productType type;
        public Sprite sprite;
        public ArtifactStat stat;
        public string effectName;
        public string effectDesc;
        public WeaponStyle weaponStyle;
        public List<KeywordData> keywords = new List<KeywordData>();
    }
    public Dictionary<int, Artifact> ArtifactDic = new Dictionary<int, Artifact>();

    public void LoadArtifact()
    {
        var table = ReadResource("Artifact/stage_artifact");

        for (int i = 0; i < table.Count; i++)
        {
            if (table[i].Count == 0 || GetInt(table[i], "id") == 0)
                continue;

            Artifact artifact = new Artifact();
            artifact.id = GetInt(table[i], "id");
            artifact.name = GetString(table[i], "name");
            artifact.desc = GetString(table[i], "description").Replace("/", "\n");
            artifact.grade = GetInt(table[i], "grade");
            artifact.effectName = GetString(table[i], "effect_name");
            artifact.effectDesc = GetString(table[i], "effect_desc").Replace("/", "\n");

            artifact.type = (productType)GetInt(table[i], "product_type");

            artifact.stat = new ArtifactStat();

            artifact.weaponStyle = (WeaponStyle)GetInt(table[i], "type");
            artifact.stat.statDic[StatType.Damage] = GetInt(table[i], "attack");
            artifact.stat.statDic[StatType.FinalDamage] = 0;
            artifact.stat.statDic[StatType.Hp] = GetInt(table[i], "hp");
            artifact.stat.statDic[StatType.FinalHp] = 0;

            string keywordStr = GetString(table[i], "keyword");
            if (!string.IsNullOrEmpty(keywordStr))
            {
                string[] keywordArr = keywordStr.Split('/');
                foreach (var keyword in keywordArr)
                {
                    string[] keywordInfo = keyword.Split(':');
                    KeywordData keywordData = new KeywordData();
                    keywordData.keyword = int.Parse(keywordInfo[0]);
                    keywordData.level = int.Parse(keywordInfo[1]);
                    artifact.keywords.Add(keywordData);
                }
            }

            ArtifactDic.Add(artifact.id, artifact);
        }
    }

    public void SetArtifactStat(string str, ref ArtifactStat stat)
    {
        string[] stats = str.Split('/');
        for (int j = 0; j < stats.Length; j++)
        {
            string[] statInfo = stats[j].Split(':');
            if (statInfo[0] == "1")
                stat.statDic[StatType.Damage] = float.Parse(statInfo[1]);
            else if (statInfo[0] == "2")
                stat.statDic[StatType.FinalDamage] = float.Parse(statInfo[1]);
            else if (statInfo[0] == "3")
                stat.statDic[StatType.Hp] = float.Parse(statInfo[1]);
            else if (statInfo[0] == "4")
                stat.statDic[StatType.FinalHp] = float.Parse(statInfo[1]);
        }
    }
    public ArtifactInfoDB()
    {
        LoadArtifact();
    }

    public Artifact[] GetArtifactsToGrade(int grade, int world = 0)
    {
        if(grade<=1)grade=2;
        if (world == 0) world = NormalStageSystem.GetStageWorld();
        List<Artifact> artifacts = new List<Artifact>();
        List<int> worldArtifacts;
        if(NormalStageSystem.STAGE_TYPE == StageType.ANOTHER_STAGE)
        {
            StageAnotherWorldDataBase stageAnotherWorldDataBase = DatabaseCenter.Get<StageAnotherWorldDataBase>();
            worldArtifacts = stageAnotherWorldDataBase.GetWorldArtifacts(world);
        }
        else
        {
            StageWorldDataBase stageWorldDataBase = DatabaseCenter.Get<StageWorldDataBase>();
            worldArtifacts = stageWorldDataBase.GetWorldArtifacts(world, NormalStageSystem.stageInfo.isHardMode);
        }
        foreach (var artifact in ArtifactDic)
        {
            if (artifact.Value.grade == grade && worldArtifacts.Contains(artifact.Value.id))
                artifacts.Add(artifact.Value);
        }
        return artifacts.ToArray();
    }
    public Artifact[] GetArtifactsToGrade(int[] grades,int world = 0)
    {
        for (int i = 0; i < grades.Length; i++)
        {
            if (grades[i] <= 1) grades[i] = 2;
        }
        if (world == 0) world = NormalStageSystem.GetStageWorld();
        List<Artifact> artifacts = new List<Artifact>();
        List<int> worldArtifacts;
        if(NormalStageSystem.STAGE_TYPE == StageType.ANOTHER_STAGE)
        {
            StageAnotherWorldDataBase stageAnotherWorldDataBase = DatabaseCenter.Get<StageAnotherWorldDataBase>();
            worldArtifacts = stageAnotherWorldDataBase.GetWorldArtifacts(world);
        }
        else
        {
            StageWorldDataBase stageWorldDataBase = DatabaseCenter.Get<StageWorldDataBase>();
            worldArtifacts = stageWorldDataBase.GetWorldArtifacts(world , NormalStageSystem.stageInfo.isHardMode);
        }
        foreach (var artifact in ArtifactDic)
        {
            for (int i = 0; i < grades.Length; i++)
            {
                if (artifact.Value.grade == grades[i] && worldArtifacts.Contains(artifact.Value.id))
                    artifacts.Add(artifact.Value);
            }
        }
        return artifacts.ToArray();
    }
    public Artifact GetArtifact(int id)
    {
        if (ArtifactDic.ContainsKey(id))
            return ArtifactDic[id];
        return null;
    }
}

