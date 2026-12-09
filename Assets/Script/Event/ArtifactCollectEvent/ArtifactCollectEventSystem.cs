using UnityEngine;
using System.Collections.Generic;
using UniRx;
using System;
using System.Linq;

public class ArtifactCollectEventSystem : IDisposable
{
    [System.Serializable]
    public class SaveData
    {
        public List<int> collectedArtifacts = new List<int>();
        public List<int> applyArtifact = new List<int>();
    }

    public enum ArtifactType
    {
        None,
        Collect,
        Apply
    }

    private SaveData saveData = new SaveData();

    private CompositeDisposable disposables = new CompositeDisposable();

    public Subject<int> OnArtifactCollected = new Subject<int>();
    public Subject<int> OnArtifactApplied = new Subject<int>();

    public static string REDDOT_KEY = "NobleEvent/ArtifactCollect/";

    public static int POINT_PER_ARTIFACT = 30;
    public static int[] TARGET_ARTIFACT_KEYWORDS 
        = new int[] { 1101, 1106, 1108, 1104, 1105, 1109 };

    public ArtifactCollectEventSystem()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("ArtiCollect");
        disposables.Add(EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Artifact_collect)
            .Subscribe((mission) => 
            {
                if (mission.var > 0)
                {
                    CollectArtifact(mission.var);
                    RestoreRedDot();
                }
            }));

        RestoreRedDot();
    }

    private bool IsTargetArtifact(int artifactId)
    {
        ArtifactInfoDB artifactInfoDatabase = DatabaseCenter.Get<ArtifactInfoDB>();

        if(artifactInfoDatabase.ArtifactDic.ContainsKey(artifactId))
        {
            ArtifactInfoDB.Artifact artifact = artifactInfoDatabase.ArtifactDic[artifactId];

            for(int i = 0; i < artifact.keywords.Count; ++i)
            {
                if(TARGET_ARTIFACT_KEYWORDS.Contains(artifact.keywords[i].keyword))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public int GetKeyWordByArtifactId(int artifactId)
    {
        ArtifactInfoDB artifactInfoDatabase = DatabaseCenter.Get<ArtifactInfoDB>();

        if(artifactInfoDatabase.ArtifactDic.ContainsKey(artifactId))
        {
            ArtifactInfoDB.Artifact artifact = artifactInfoDatabase.ArtifactDic[artifactId];

            for(int i = 0; i < artifact.keywords.Count; ++i)
            {
                if(TARGET_ARTIFACT_KEYWORDS.Contains(artifact.keywords[i].keyword))
                {
                    return artifact.keywords[i].keyword;
                }
            }
        }

        return -1;
    }

    public void RestoreRedDot()
    {
        ArtifactInfoDB artifactInfoDatabase = DatabaseCenter.Get<ArtifactInfoDB>();
        List<int> collectedArtifacts = saveData.collectedArtifacts;

        foreach (int artifactId in collectedArtifacts)
        {
            if(!IsTargetArtifact(artifactId))
            {
                continue;
            }
            int keyWord = GetKeyWordByArtifactId(artifactId);
            if(!saveData.applyArtifact.Contains(artifactId))
            {

                RedDotController.ActiveRedDot(REDDOT_KEY + keyWord + "/" + artifactId);
                
            }
            else
            {
                RedDotController.DisableRedDot(REDDOT_KEY + keyWord + "/" + artifactId);
            }
        }
    }

    public void Dispose()
    {
        disposables.Dispose();
    }

    public void CollectArtifact(int artifactId)
    {
        if (!saveData.collectedArtifacts.Contains(artifactId))
        {
            saveData.collectedArtifacts.Add(artifactId);
            OnArtifactCollected.OnNext(artifactId);
        }
    }

    public void ApplyArtifact(int artifactId)
    {
        if(saveData.collectedArtifacts.Contains(artifactId) && !saveData.applyArtifact.Contains(artifactId))
        {
            saveData.applyArtifact.Add(artifactId);
            OnArtifactApplied.OnNext(artifactId);

            RestoreRedDot();
        }
    }

    public int GetCollectPoint()
    {
        int applyCount = saveData.applyArtifact.Count;
        return (applyCount) * POINT_PER_ARTIFACT;
    }

    public ArtifactType GetArtifactStateType(int artifactId)
    {
        if (saveData.applyArtifact.Contains(artifactId))
        {
            return ArtifactType.Apply;
        }
        else if (saveData.collectedArtifacts.Contains(artifactId))
        {
            return ArtifactType.Collect;
        }
        else
        {
            return ArtifactType.None;
        }
    }
}
