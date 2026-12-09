using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedPackageSystem
{
    public class SaveData
    {
        public bool isActiveSpeed = false;
    }
    private SaveData saveData;

    public SpeedPackageSystem()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("SpeedPackageSystem");
    }

    public bool IsActiveSpeed()
    {
        return saveData.isActiveSpeed;
    }

    public void SetActiveSpeed()
    {
        saveData.isActiveSpeed = true;
        SaveDataManager.Instance.Save();
    }
}
