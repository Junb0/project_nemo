using System.Linq;
using UnityEngine;
using System.Collections.Generic;



public class StageWorldDataBase : Database
{
    public Dictionary<string, List<int>> worldStageList = new Dictionary<string, List<int>>();
    public class WorldData
    {
        public int stageCount;
        public List<int> artifacts;
        public List<int> events;
        public List<int> blessing;
    }
    public Dictionary<int, WorldData> worldData = new Dictionary<int, WorldData>();
    public Dictionary<int, WorldData> worldDataHard = new Dictionary<int, WorldData>();
    public StageWorldDataBase()
    {
        List<int> otherWorldData = new List<int>();
        otherWorldData.Add(1000);
        var table = ReadResource("Stage/StageWorldDataBase");
        var tableHard = ReadResource("Stage/StageWorldDataBase/Hard");

        int worldCount = 4;
        for (int i = 1; i <= worldCount; i++)
        {
            WorldDataAdd(i, table, false);
            WorldDataAdd(i, tableHard, true);
        }
        foreach(var id in otherWorldData)
        {
            WorldDataAdd(id, table, false);
        }




        Debug.Log("StageWorldDataBase initialized");
        foreach (var world in worldData)
        {
            Debug.Log($"World {world.Key}:");
            Debug.Log($"  Stage Count: {world.Value.stageCount}");
            Debug.Log($"  Artifacts: {string.Join(", ", world.Value.artifacts)}");
            Debug.Log($"  Events: {string.Join(", ", world.Value.events)}");
            Debug.Log($"  Blessings: {string.Join(", ", world.Value.blessing)}");
        }
    }
    public void WorldDataAdd(int i, List<Dictionary<string, object>> table, bool isHard)
    {
            int eventCount = GetInt(table[0], $"world{i}_event_amount");
            int artifactCount = GetInt(table[0], $"world{i}_artifact_amount");
            int blessingCount = GetInt(table[0], $"world{i}_blessing_amount");

            var wd = isHard ? worldDataHard : worldData;
            wd.Add(i, new WorldData
            {
                stageCount = 0,
                artifacts = new List<int>(),
                events = new List<int>(),
                blessing = new List<int>()
            });

            for (int j = 0; j < eventCount; j++)
            {
                wd[i].events.Add(GetInt(table[j], $"world{i}_events"));
            }
            for (int j = 0; j < artifactCount; j++)
            {
                wd[i].artifacts.Add(GetInt(table[j], $"world{i}_artifacts"));
            }
            for (int j = 0; j < blessingCount; j++)
            {
                wd[i].blessing.Add(GetInt(table[j], $"world{i}_blessings"));
            }
            wd[i].stageCount = GetInt(table[0], $"world{i}_stage_max");
    }
    public int GetWorldStageCount(int world, bool isHard)
    {
        var worldData = isHard ? worldDataHard : this.worldData;
        if (worldData.TryGetValue(world, out var worldInfo))
        {
            return worldInfo.stageCount;
        }
        return 0;
    }
    public List<int> GetWorldArtifacts(int world, bool isHard)
    {
        var worldData = isHard ? worldDataHard : this.worldData;
        if (worldData.TryGetValue(world, out var worldInfo))
        {
            return worldInfo.artifacts;
        }
        return new List<int>();
    }
    public List<int> GetWorldEvents(int world, bool isHard)
    {
        var worldData = isHard ? worldDataHard : this.worldData;
        if (worldData.TryGetValue(world, out var worldInfo))
        {
            return worldInfo.events;
        }
        return new List<int>();
    }

    public List<int> GetWorldBlessings(int world, bool isHard)
    {
        var worldData = isHard ? worldDataHard : this.worldData;
        if (worldData.TryGetValue(world, out var worldInfo))
        {
            return worldInfo.blessing;
        }
        return new List<int>();
    }

    public (int world, int stage) GetOutOfBoundsStage(int world, int stage, bool isHard)
    {
        var worldData = isHard ? worldDataHard : this.worldData;

        if (worldData.TryGetValue(world, out var worldInfo))
        {
            if (stage > 0 && stage <= worldInfo.stageCount)
            {
                return (world, stage);
            }
            else if (stage > worldInfo.stageCount)
            {
                if (worldData.TryGetValue(world + 1, out var nextWorldInfo))
                {
                    return (world + 1, 1);
                }
                else
                {
                    return (world, worldInfo.stageCount);
                }
            }
            else if (stage <= 0)
            {
                if (world > 1 && worldData.TryGetValue(world - 1, out var prevWorldInfo))
                {
                    return (world - 1, prevWorldInfo.stageCount);
                }
                else
                {
                    return (1, 1);
                }
            }
        }
        return (1, 1);
    }
}