using UnityEngine;
using System.Collections.Generic;

[DatabaseDependency(typeof(AnotherStoryThemaInfoDatabase))]
public class AnotherStageInfoDatabaseFactory : Database
{
    private Dictionary<int, AnotherStoryStageInfoDatabase> anotherStoryStageInfoDBDict = new Dictionary<int, AnotherStoryStageInfoDatabase>();

    public AnotherStageInfoDatabaseFactory()
    {
        Debug.Log("AnotherStageInfoDatabaseFactory Init");
        anotherStoryStageInfoDBDict.Clear();
        AnotherStoryThemaInfoDatabase themaInfoDB = DatabaseCenter.Get<AnotherStoryThemaInfoDatabase>();
        foreach (var themaInfo in themaInfoDB.GetAllAnotherStoryThemaInfo())
        {
            AnotherStoryStageInfoDatabase stageInfoDB = new AnotherStoryStageInfoDatabase(
                string.Format("Table/another_story_stage_info_{0}", themaInfo.id)
            );
            anotherStoryStageInfoDBDict.Add(themaInfo.id, stageInfoDB);
            Debug.LogFormat("AnotherStageInfoDatabaseFactory Load ThemaID: {0}", themaInfo.id);
        }
    }    

    public AnotherStoryStageInfoDatabase GetAnotherStoryStageInfoDB(int themaId)
    {
        AnotherStoryStageInfoDatabase stageInfoDB;
        anotherStoryStageInfoDBDict.TryGetValue(themaId, out stageInfoDB);
        return stageInfoDB;
    }
}
