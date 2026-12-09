using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using System.Linq;
using UniRx;

[DatabaseDependency(typeof(ArtifactInfoDB), typeof(ArtifactCollectionInfoDatabase))]
public class ArtifactCollectionDB : Database, IDatabaseLoad
{
    [System.Serializable]
    public class ArtifactCollectionSaveData
    {
        public Dictionary<int, ArtifactCollectionData> artifactCollectionData = new Dictionary<int, ArtifactCollectionData>();
    }

    [System.Serializable]
    public class ArtifactGachaSaveData
    {
        public Dictionary<int, ArtifactGachaData> artifactGachaData = new Dictionary<int, ArtifactGachaData>();
    }

    [System.Serializable]
    public class ArtifactCollectionData
    {
        public int id;
        public int level;
        public int peiece;
    }

    public class ArtifactGachaData
    {
        public int id;
        public int spawnCount;
        public int claimedReward;
        public int GetLevel(out float progress, out int nextLevelCount)
        {
            nextLevelCount = 0;
            progress = 0;
            ArtifactCollectionInfoDatabase artifactCollectionInfoDatabase = DatabaseCenter.Get<ArtifactCollectionInfoDatabase>();
            
            int level = 1;

            int[] keys = artifactCollectionInfoDatabase.artifactGachaInfo.Keys.ToArray();
            for(int i = 0; i < keys.Length; i++)
            {
                if(artifactCollectionInfoDatabase.artifactGachaInfo.ContainsKey(level) == false)
                {
                    return level;
                }

                ArtifactCollectionInfoDatabase.ArtifactGachaInfo artifactGachaInfo = artifactCollectionInfoDatabase.artifactGachaInfo[level];
                if(spawnCount < artifactGachaInfo.nextLevelCount)
                {
                    progress = (float)spawnCount / (float)artifactGachaInfo.nextLevelCount;
                    nextLevelCount = artifactGachaInfo.nextLevelCount;
                    break;
                }
                else
                {
                    ++level;
                }
            }

            return level;
        }
    }

    private ArtifactCollectionSaveData artifactSaveData = new ArtifactCollectionSaveData();
    private ArtifactGachaSaveData gachaSaveData = new ArtifactGachaSaveData();

    public Subject<int[]> OnChangePeieces = new Subject<int[]>();
    public Subject<int> OnChangeLevel = new Subject<int>();
    public Subject<int> OnChangePeiece = new Subject<int>();
    public Subject<int> OnChangeGachaCount = new Subject<int>();

    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }
    
    public ArtifactCollectionDB()
    {
        artifactSaveData = SaveDataManager.Instance.Get<ArtifactCollectionSaveData>("ArtifactCollection");
        gachaSaveData = SaveDataManager.Instance.Get<ArtifactGachaSaveData>("ArtifactGacha"); 
    }

    public void AddProgress(float prog)
    {
        progress += prog;
        Debug.Log("PROG: " + progress);
        if(progress >= 1)
        {
            OnTaskDone.OnNext(Unit.Default);
        }
    }


    // public void SetDefaultValue()
    // {

    //     ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
    //     //기본지급
    //     int[] gradeCount = new int[6];
    //     foreach(var value in data)
    //     {
    //         if(artifactInfoDB.ArtifactDic.TryGetValue(value.Key, out ArtifactInfoDB.Artifact artifact))
    //         {
    //             gradeCount[artifact.grade]++;

    //             if(artifact.grade == 0)
    //             {
    //                 data[value.Key].level = 1;
    //             }
    //             else
    //             {
    //                 if(gradeCount[artifact.grade] <= 10 && data[value.Key].level == 0)
    //                     data[value.Key].level = 1;
    //             }
    //         }
    //     }
    // }

    public ArtifactCollectionData GetArtifactCollectionData(int id)
    {
        if (!artifactSaveData.artifactCollectionData.ContainsKey(id))
        {
            return null;
        }

        return artifactSaveData.artifactCollectionData[id];
    }

    public void AddArtifactCollectionData(ArtifactCollectionData artifactCollectionData)
    {
        if (artifactSaveData.artifactCollectionData.ContainsKey(artifactCollectionData.id))
        {
            artifactSaveData.artifactCollectionData[artifactCollectionData.id] = artifactCollectionData;
        }
        else
        {
            artifactSaveData.artifactCollectionData.Add(artifactCollectionData.id, artifactCollectionData);
        }
    }

    public void AddLevel(int id)
    {
        if (!artifactSaveData.artifactCollectionData.ContainsKey(id))
        {
            return;
        }

        artifactSaveData.artifactCollectionData[id].level++;
        OnChangeLevel.OnNext(id);
    }

    public void ClaimReward(int id)
    {
        if (!gachaSaveData.artifactGachaData.ContainsKey(id))
        {
            return;
        }

        gachaSaveData.artifactGachaData[id].claimedReward++;
    }

    public void AddLevel(KeyValuePair<int, int>[] levelData)
    {
        for (int i = 0; i < levelData.Length; i++)
        {
            if (!artifactSaveData.artifactCollectionData.ContainsKey(levelData[i].Key))
            {
                continue;
            }

            artifactSaveData.artifactCollectionData[levelData[i].Key].level += levelData[i].Value;
        }
    }

    public void SetLevel(KeyValuePair<int, int>[] levelData)
    {
        for (int i = 0; i < levelData.Length; i++)
        {
            if (!artifactSaveData.artifactCollectionData.ContainsKey(levelData[i].Key))
            {
                continue;
            }

            artifactSaveData.artifactCollectionData[levelData[i].Key].level = levelData[i].Value;
        }

        ArtifactCollectionData[] artifactCollectionDatas = artifactSaveData.artifactCollectionData.Where(x => levelData.Select(y => y.Key).Contains(x.Key)).Select(x => x.Value).ToArray();
    }

    public void SetPeiece(KeyValuePair<int, int>[] peieceData)
    {
        for (int i = 0; i < peieceData.Length; i++)
        {
            if (!artifactSaveData.artifactCollectionData.ContainsKey(peieceData[i].Key))
            {
                continue;
            }

            artifactSaveData.artifactCollectionData[peieceData[i].Key].peiece = peieceData[i].Value;
        }

        ArtifactCollectionData[] artifactCollectionDatas = artifactSaveData.artifactCollectionData.Where(x => peieceData.Select(y => y.Key).Contains(x.Key)).Select(x => x.Value).ToArray();
    }

    public void AddArtifacts(int[] ids)
    {
        Dictionary<int, int> savePeices = new Dictionary<int, int>();

        for(int i = 0;i < ids.Length; i++)
        {
            if (!artifactSaveData.artifactCollectionData.ContainsKey(ids[i]))
            {
                continue;
            }
            if(artifactSaveData.artifactCollectionData[ids[i]].level == 0)
            {
                artifactSaveData.artifactCollectionData[ids[i]].level = 1;
                OnChangeLevel.OnNext(ids[i]);
            }
            else
            {
                artifactSaveData.artifactCollectionData[ids[i]].peiece++;
                OnChangePeiece.OnNext(ids[i]);
            }

            if (savePeices.ContainsKey(ids[i]) == false)
            {
                savePeices.Add(ids[i], 0);
            }
            savePeices[ids[i]]++;
        }
    }

    public void AutoLevelUp()
    {
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        ArtifactCollectionInfoDatabase artifactCollectionInfoDatabase = DatabaseCenter.Get<ArtifactCollectionInfoDatabase>();
        List<int> ids = new List<int>();
        foreach (var artifactData in artifactSaveData.artifactCollectionData)
        {
            int level = artifactData.Value.level;
            int reqPiece = artifactCollectionInfoDatabase.GetArtifactLevelInfo(level).reqPiece;

            bool isLevelUp = false;

            while(artifactData.Value.peiece >= reqPiece)
            {
                AddLevel(artifactData.Key);
                artifactData.Value.peiece -= reqPiece;
                ids.Add(artifactData.Key);
                isLevelUp = true;
            }
            
            if(isLevelUp)
            {
                OnChangePeiece.OnNext(artifactData.Key);
            }
        }
    }

    public bool HasArtifact(int id)
    {
        if(!artifactSaveData.artifactCollectionData.ContainsKey(id))
        {
            return false;
        }

        return artifactSaveData.artifactCollectionData[id].level > 0;
    }

    public void AddGachaCount(int id, int count)
    {
        if (!gachaSaveData.artifactGachaData.ContainsKey(id))
        {
            return;
        }

        gachaSaveData.artifactGachaData[id].spawnCount += count;
        OnChangeGachaCount.OnNext(id);
    }

    public ArtifactGachaData GetArtifactGachaData(int id)
    {
        if (!gachaSaveData.artifactGachaData.ContainsKey(id))
        {
            return null;
        }
        
        return gachaSaveData.artifactGachaData[id];
    }
    public Dictionary<int, ArtifactCollectionData> GetData()
    {
        return artifactSaveData.artifactCollectionData;
    }
}
