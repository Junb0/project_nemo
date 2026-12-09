using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;


enum StageRewardID
{
    RewardBlessing = 1,
    RewardBlessingHigh,
    RewardLowArtifact,
    RewardHighArtifact,
    RewardTrait,
    RewardSuperHighArtifact = 101,
}
public class StageRewardList
{
    //use factory pattern
    public static StageRewardEvent CreateEvent(StageEventData data)
    {
        StageRewardID stageEventID = (StageRewardID)data.id;
        
        switch (stageEventID)
        {
            case StageRewardID.RewardLowArtifact:
                return new RewardLowArtifactObj(data);
            case StageRewardID.RewardTrait:
                return new RewardTraitObj(data);
            case StageRewardID.RewardBlessing:
                return new RewardBlessingObj(data);
            case StageRewardID.RewardHighArtifact:
                return new RewardHighArtifactObj(data);
            case StageRewardID.RewardBlessingHigh:
                return new RewardBlessingHighObj(data);
            case StageRewardID.RewardSuperHighArtifact:
                return new RewardSuperHighArtifactObj(data);
            default:
                return null;
        }

    }
}

public class RewardLowArtifactObj : StageRewardEvent
{
    public RewardLowArtifactObj(StageEventData data) : base(data) { }
    private int minTier = 0;
    public override void Init()
    {
        minTier = 0;
        Reload();
    }
    public override void Reload()
    {
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        ArtifactInfoDB.Artifact[] artifactList;
        
        int randomNum = StageSeedSystem.RandomInt(0, 100);
        if (randomNum < 1)
        {
            minTier = System.Math.Max(4, minTier);
        }
        else if (randomNum < 5)
        {
            minTier = System.Math.Max(3, minTier);
        }
        else if (randomNum < 20)
        {
            minTier = System.Math.Max(2, minTier);
        }
        else if (randomNum < 45)
        {
            minTier = System.Math.Max(2, minTier);
        }
        else
        {
            minTier = System.Math.Max(2, minTier);
        }
        artifactList = artifactInfoDB.GetArtifactsToGrade(minTier);
        //artifactList 셔플
        for (int i = 0; i < artifactList.Length; i++)
        {
            int randomIndex = StageSeedSystem.RandomInt(i, artifactList.Length);
            ArtifactInfoDB.Artifact temp = artifactList[i];
            artifactList[i] = artifactList[randomIndex];
            artifactList[randomIndex] = temp;
        }
        stageReward.Init(new int[3] { artifactList[0].id, artifactList[1].id, artifactList[2].id });
        stageReward.OnEndActSubject.Take(1).Subscribe(_ =>
        {
            onEndActSubject.OnNext(_);
        });
    }
}
public class RewardHighArtifactObj : StageRewardEvent
{
    public RewardHighArtifactObj(StageEventData data) : base(data) { }
    private int minTier = 0;
    public override void Init()
    {
        minTier = 0;
        Reload();
    }
    public override void Reload()
    {
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        ArtifactInfoDB.Artifact[] artifactList;
        int randomNum = StageSeedSystem.RandomInt(0, 100);

        if(randomNum < 5)
        {
            minTier = System.Math.Max(4, minTier);
        }
        else 
        {
            minTier = System.Math.Max(3, minTier);
        }
        artifactList = artifactInfoDB.GetArtifactsToGrade(minTier);

        //artifactList 셔플
        for (int i = 0; i < artifactList.Length; i++)
        {
            int randomIndex = StageSeedSystem.RandomInt(i, artifactList.Length);
            ArtifactInfoDB.Artifact temp = artifactList[i];
            artifactList[i] = artifactList[randomIndex];
            artifactList[randomIndex] = temp;
        }
        stageReward.Init(new int[3] { artifactList[0].id, artifactList[1].id, artifactList[2].id });
        stageReward.OnEndActSubject.Take(1).Subscribe(_ =>
        {
            onEndActSubject.OnNext(_);
        });
    }
}
public class RewardSuperHighArtifactObj : StageRewardEvent
{
    public RewardSuperHighArtifactObj(StageEventData data) : base(data) { }
    public override void Init()
    {
        Reload();
    }
    public override void Reload()
    {
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        ArtifactInfoDB.Artifact[] artifactList;
        int randomNum = StageSeedSystem.RandomInt(0, 100);

        artifactList = artifactInfoDB.GetArtifactsToGrade(4);

        //artifactList 셔플
        for (int i = 0; i < artifactList.Length; i++)
        {
            int randomIndex = StageSeedSystem.RandomInt(i, artifactList.Length);
            ArtifactInfoDB.Artifact temp = artifactList[i];
            artifactList[i] = artifactList[randomIndex];
            artifactList[randomIndex] = temp;
        }
        stageReward.Init(new int[3] { artifactList[0].id, artifactList[1].id, artifactList[2].id });
        stageReward.OnEndActSubject.Take(1).Subscribe(_ =>
        {
            onEndActSubject.OnNext(_);
        });
    }
}
public class RewardTraitObj : StageRewardEvent
{
    public RewardTraitObj(StageEventData data) : base(data) { }
    
    public override void Init()
    {
        Reload();
    }
    public override void Reload()
    {
        int[] list = StageBinder.normalStageSystem.GetTraitList().ToArray(); 
        // a를 셔플

        
        List<int> a = new List<int>();
        for(int i=list.Length-1; i>=0; i--)
        {
            if (StageBinder.stageTraitController.GetLevel(list[i])< StageBinder.stageTraitController.GetMaxLevel(list[i]))
            {
                a.Add(list[i]);
            }
        }


        for (int i = 0; i < a.Count; i++)
        {
            int randomIndex = StageSeedSystem.RandomInt(i, a.Count);
            int temp = a[i];
            a[i] = a[randomIndex];
            a[randomIndex] = temp;
        }
        int count = Mathf.Min(3, a.Count);
        stageReward.Init(a.Take(count).ToArray());

        stageReward.OnEndActSubject.Take(1).Subscribe(_ =>
        {
            onEndActSubject.OnNext(_);
        });
    }


}

public class RewardBlessingObj : StageRewardEvent
{
    private int minTier = 0;
    public RewardBlessingObj(StageEventData data) : base(data) { }
    public override void Init()
    {
        minTier = 0;
        Reload();
    }
    public override void Reload()
    {
        StageBlessingController stageBlessingController = StageBinder.stageBlessingController;
        StageBlessing[] blessingList;
        int randomNum = StageSeedSystem.RandomInt(0, 100);
        if (randomNum < 10)
        {
            minTier = System.Math.Max(3, minTier);
        }
        else if (randomNum < 40)
        {
            minTier = System.Math.Max(2, minTier);
        }
        else
        {
            minTier = System.Math.Max(1, minTier);
        }
        blessingList = stageBlessingController.GetBlessingsToRarity((BlessingRarity)minTier);
        //blessingList 셔플
        for (int i = 0; i < blessingList.Length; i++)
        {
            int randomIndex = StageSeedSystem.RandomInt(i, blessingList.Length);
            StageBlessing temp = blessingList[i];
            blessingList[i] = blessingList[randomIndex];
            blessingList[randomIndex] = temp;
        }
        //stageReward.Init(new int[3] { 101 + StageSeedSystem.RandomInt(0, 32), 101 + StageSeedSystem.RandomInt(0, 32), 101 + StageSeedSystem.RandomInt(0, 32) });
        stageReward.Init(new int[3] { blessingList[0].Id, blessingList[1].Id, blessingList[2].Id });
        stageReward.OnEndActSubject.Take(1).Subscribe(_ =>
        {
            onEndActSubject.OnNext(_);
        });
    }


}

public class RewardBlessingHighObj : StageRewardEvent
{
    public RewardBlessingHighObj(StageEventData data) : base(data) { }
    public override void Init()
    {

        Reload();
    }
    public override void Reload()
    {
        StageBlessingController stageBlessingController = StageBinder.stageBlessingController;
        StageBlessing[] blessingList;
        int randomNum = StageSeedSystem.RandomInt(0, 100);

        blessingList = stageBlessingController.GetBlessingsToRarity(BlessingRarity.Legendary);

        //blessingList 셔플
        for (int i = 0; i < blessingList.Length; i++)
        {
            int randomIndex = StageSeedSystem.RandomInt(i, blessingList.Length);
            StageBlessing temp = blessingList[i];
            blessingList[i] = blessingList[randomIndex];
            blessingList[randomIndex] = temp;
        }
        //stageReward.Init(new int[3] { 101 + StageSeedSystem.RandomInt(0, 32), 101 + StageSeedSystem.RandomInt(0, 32), 101 + StageSeedSystem.RandomInt(0, 32) });
        stageReward.Init(new int[3] { blessingList[0].Id, blessingList[1].Id, blessingList[2].Id });
        stageReward.OnEndActSubject.Take(1).Subscribe(_ =>
        {
            onEndActSubject.OnNext(_);
        });


    }
}
