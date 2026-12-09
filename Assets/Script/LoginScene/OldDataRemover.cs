using UnityEngine;
using Zenject;

public class OldDataRemover : IInitializable
{
    public void Initialize()
    {
        try
        {
            SaveDataManager.Instance.Delete("BatteryEvent/1");
            SaveDataManager.Instance.Delete("BatteryEvent/2");
            SaveDataManager.Instance.Delete("DragonNerf");
            SaveDataManager.Instance.Delete("BingoEventSystem_2");
            SaveDataManager.Instance.Delete("QuizDB");
            SaveDataManager.Instance.Delete("another_world_pass3");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"OldDataRemover Initialize Error: {e}");
        }
    }
}
