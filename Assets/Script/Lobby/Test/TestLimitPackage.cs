using UnityEngine;
using UniRx;
using BackEnd;
using Zenject;
public class TestLimitPackage : MonoBehaviour
{
    [Inject] LimitTimePackageSystem limitTimePackageSystem;

    [Inject]
    public void Construct()
    {
#if UNITY_IOS
        if (IsActiveIOSJOTButton())
        {
            foreach (var id in limitTimePackageSystem.LimitTimePackages.Keys)
            {
                limitTimePackageSystem.ActivePackage(id);
            }
            stageDB.SetLastClearStage(2, 1, false);
        }
    
       #endif

    }

    public bool IsActiveIOSJOTButton()
    {
#if UNITY_IOS
        BackendReturnObject bro = Backend.Notice.NoticeList(1);

        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        if (bro.IsSuccess())
        {
            if (bro.FlattenRows()[0]["title"].ToString() == "NINETAILISGOD")
            {
                return true;
            }
        }
        
       #endif

       return false;
    }
}