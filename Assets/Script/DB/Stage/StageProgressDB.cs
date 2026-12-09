using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
using LitJson;
using BackEnd;
using System;
using CodeStage.AntiCheat.ObscuredTypes;
using System.Numerics;
using CodeStage.AntiCheat.Storage;

public class StageProgressDB : Database
{
    [System.Serializable]
    public class SaveData
    {
        public StageProgressData stageProgressData;
        
        public SaveData()
        {
            stageProgressData = new StageProgressData
            {
                stageWorldId = 0,
                stageId = 0,
                progress = 0,
                nemoIds = new int[0],
                initSeed = 0,
                artifactData = new ProgressArtifactData[0],
                statData = new ProgressStatData[0],
                randomCount = 0,
                blessingIds = new int[0],
                traitIds = new Dictionary<int, int>(),
                specialStat = null,
                isRevive = false,
                isHardMode = false,
            };
        }
    }

    private SaveData saveData = new SaveData();
    public StageProgressData stageProgressData;
    public StageProgressDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("StagePrograssDB");
        //Reset();
        Load();
    }
    public void Save()
    {
        saveData.stageProgressData = stageProgressData;
    }
    public void Load()
    {
        /*
        stageProgressData.stageWorldId = ObscuredPrefs.Get<int>("StageWorldId", 0);
        stageProgressData.stageId = ObscuredPrefs.Get("StageId", 0);
        stageProgressData.progress = ObscuredPrefs.Get("StageProgress", 0);
        if (!ObscuredPrefs.HasKey("NemoIds"))
        {
            stageProgressData.nemoIds = new int[0];
        }
        else
        {
            stageProgressData.nemoIds = JsonMapper.ToObject<int[]>(ObscuredPrefs.Get<string>("NemoIds", "[]"));
        }
        if (!ObscuredPrefs.HasKey("ArtifactData"))
        {
            stageProgressData.artifactData = new ProgressArtifactData[0];
        }
        else
        {
            stageProgressData.artifactData = JsonMapper.ToObject<ProgressArtifactData[]>(ObscuredPrefs.Get("ArtifactData", "[]"));
        }
        if (!ObscuredPrefs.HasKey("StatData"))
        {
            stageProgressData.statData = new ProgressStatData[0];
        }
        else
        {
            stageProgressData.statData = JsonMapper.ToObject<ProgressStatData[]>(ObscuredPrefs.Get("StatData", "[]"));
        }
        stageProgressData.randomSeed = ObscuredPrefs.Get("RandomSeed", 0);
        if (!ObscuredPrefs.HasKey("BlessingIds"))
        {
            stageProgressData.blessingIds = new int[0];
        }
        else
        {
            stageProgressData.blessingIds = JsonMapper.ToObject<int[]>(ObscuredPrefs.Get("BlessingIds", "[]"));
        }
        if (!ObscuredPrefs.HasKey("TraitIds"))
        {
            stageProgressData.traitIds = new Dictionary<int, int>();
        }
        else
        {
            var rawDict = JsonMapper.ToObject<Dictionary<string, int>>(ObscuredPrefs.Get<string>("TraitIds"));
            stageProgressData.traitIds = rawDict.ToDictionary(
                kv => int.Parse(kv.Key),
                kv => kv.Value
            );
        }
        stageProgressData.specialStat = ObscuredPrefs.Get<string>("SpecialStat", null);*/

        stageProgressData = saveData.stageProgressData;
        
        

    }
    public void Reset()
    {
        stageProgressData = new StageProgressData
        {
            stageWorldId = 0,
            stageId = 0,
            progress = 0,
            nemoIds = new int[0],
            initSeed = 0,
            artifactData = new ProgressArtifactData[0],
            statData = new ProgressStatData[0],
            randomCount = 0,
            blessingIds = new int[0],
            traitIds = new Dictionary<int, int>(),
            specialStat = null,
            isRevive = false,
            isHardMode = false,
        };
        Save();
        SaveDataManager.Instance.SaveImmediately();
    }
}

[System.Serializable]
public class StageProgressData
{
    public int stageWorldId;
    public int stageId;
    public int progress;
    public int[] nemoIds;
    public ProgressArtifactData[] artifactData;
    public ProgressStatData[] statData;
    public int randomCount;
    public int initSeed;
    public int[] blessingIds;
    public Dictionary<int, int> traitIds;
    public string specialStat;
    public bool isRevive;
    public bool isHardMode;
}
[System.Serializable]
public class ProgressArtifactData
{
    public int[] artifactId;
    public ProgressArtifactData() { }
    public ProgressArtifactData(int[] artifactId)
    {
        this.artifactId = artifactId;
    }
}
[System.Serializable]
public class ProgressStatData
{
    public int hp;//체력
    public int life;//생명력
    public int attack;//공격력
    public int power;//근력

    public ProgressStatData() { }
    public ProgressStatData(int hp, int life, int attack, int power)
    {
        this.hp = hp;
        this.life = life;
        this.attack = attack;
        this.power = power;
    }
}
