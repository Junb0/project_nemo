using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArtifactGachaButton : GachaButton
{
    public override void DoGacha(int gachaCount)
    {
        ArtifactCollectionInfoDatabase artifactCollectionInfoDatabase = DatabaseCenter.Get<ArtifactCollectionInfoDatabase>();
        ArtifactCollectionDB artifactCollectionDB = DatabaseCenter.Get<ArtifactCollectionDB>();

        ArtifactCollectionDB.ArtifactGachaData artifactGachaData = artifactCollectionDB.GetArtifactGachaData(gahcaId);
        int level = artifactGachaData.GetLevel(out float progress, out int leftCount);

        ArtifactCollectionInfoDatabase.ArtifactGachaInfo artifactGachaInfo = artifactCollectionInfoDatabase.GetArtifactGachaInfo(level);

        int[] result = artifactCollectionInfoDatabase.GetGachaResult(1, gachaCount);

        popupAgent.PushPopup("Popup/ArtifactGacha", false).GetComponent<ArtifactCollectionGachaResult>().Show(result);
        artifactCollectionDB.AddArtifacts(result);
        artifactCollectionDB.AddGachaCount(gahcaId, gachaCount);
        EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.AnyGacha, gachaCount));
    }
}
