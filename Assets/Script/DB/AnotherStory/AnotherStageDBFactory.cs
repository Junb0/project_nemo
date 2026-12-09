using System.Collections.Generic;
using UnityEngine;

[DatabaseDependency(typeof(AnotherStoryThemaInfoDatabase))]
public class AnotherStageDBFactory : Database
{
    private Dictionary<int, AnotherStoryStageDB> anotherStoryStageDBDict = new Dictionary<int, AnotherStoryStageDB>();

    public AnotherStageDBFactory()
    {
        anotherStoryStageDBDict.Clear();
        AnotherStoryThemaInfoDatabase themaInfoDB = DatabaseCenter.Get<AnotherStoryThemaInfoDatabase>();
        foreach (var themaInfo in themaInfoDB.GetAllAnotherStoryThemaInfo())
        {
            AnotherStoryStageDB stageDB = new AnotherStoryStageDB(
                string.Format("ASStageDB_{0}", themaInfo.id),
                "AnotherStage_" + themaInfo.id,
                string.Format("another_story_stage_clear_{0}", themaInfo.id)
            );
            anotherStoryStageDBDict.Add(themaInfo.id, stageDB);
        }
    }    

    public AnotherStoryStageDB GetAnotherStoryStageDB(int themaId)
    {
        AnotherStoryStageDB stageDB;
        anotherStoryStageDBDict.TryGetValue(themaId, out stageDB);
        return stageDB;
    }
}
