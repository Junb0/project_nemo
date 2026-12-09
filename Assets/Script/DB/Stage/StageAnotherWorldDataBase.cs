using System.Linq;
using UnityEngine;
using System.Collections.Generic;


public class StageAnotherWorldDataBase : Database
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
    public StageAnotherWorldDataBase()
    {
        List<int> otherWorldData = new List<int>();
        var table = ReadResource("Stage/StageAnotherWorldDataBase");


        foreach(var t in table)
        {
            WorldDataAdd(t);
        }




        Debug.Log("StageAnotherWorldDataBase initialized");
        foreach (var world in worldData)
        {
            Debug.Log($"World {world.Key}:");
            Debug.Log($"  Stage Count: {world.Value.stageCount}");
            Debug.Log($"  Artifacts: {string.Join(", ", world.Value.artifacts)}");
            Debug.Log($"  Events: {string.Join(", ", world.Value.events)}");
            Debug.Log($"  Blessings: {string.Join(", ", world.Value.blessing)}");
        }
    }
    public void WorldDataAdd(Dictionary<string, object> table)
    {
            var wd = worldData;
            int id = GetInt(table, "id");
            wd.Add(id, new WorldData
            {
                stageCount = 0,
                artifacts = new List<int>(),
                events = new List<int>(),
                blessing = new List<int>()
            });
            string artifacts = GetString(table, "artifact");
            foreach (var artifact in artifacts.Split('/'))
            {
                wd[id].artifacts.Add(int.Parse(artifact));
            }
            string events = GetString(table, "event");
            foreach (var ev in events.Split('/'))
            {
                wd[id].events.Add(int.Parse(ev));
            }
            string blessings = GetString(table, "blessing");
            foreach (var bless in blessings.Split('/'))
            {
                wd[id].blessing.Add(int.Parse(bless));
            }
            
    }
    public int GetWorldStageCount(int world)
    {
        var worldData = this.worldData;
        if (worldData.TryGetValue(world, out var worldInfo))
        {
            return worldInfo.stageCount;
        }
        return 0;
    }
    public List<int> GetWorldArtifacts(int world)
    {
        var worldData = this.worldData;
        if (worldData.TryGetValue(world, out var worldInfo))
        {
            return worldInfo.artifacts;
        }
        return new List<int>();
    }
    public List<int> GetWorldEvents(int world)
    {
        var worldData = this.worldData;
        if (worldData.TryGetValue(world, out var worldInfo))
        {
            return worldInfo.events;
        }
        return new List<int>();
    }

    public List<int> GetWorldBlessings(int world)
    {
        var worldData = this.worldData;
        if (worldData.TryGetValue(world, out var worldInfo))
        {
            return worldInfo.blessing;
        }
        return new List<int>();
    }

    public (int world, int stage) GetOutOfBoundsStage(int world, int stage)
    {
        var worldData = this.worldData;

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