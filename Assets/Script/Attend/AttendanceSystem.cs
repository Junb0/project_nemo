using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;

public enum ActiveType
{
    Daily,
    Any_IAP,
}
public class AttendanceInfo
{
    //id,name,active_type,is_repeat
    [CSVColumn] public int id;
    [CSVColumn] public string name;
    [CSVColumn] public ActiveType active_type;
    [CSVColumn] public bool is_repeat;
}

public class AttendanceSystem
{
    [System.Serializable]
    public class SaveData
    {
        public List<int> activedAttendances = new List<int>();
        public bool isBuyAnyIAP = false;
        public bool isShwon = false;
    }

    private static AttendanceSystem instance;
    public static AttendanceSystem Instance
    {
        get
        {
            return instance;
        }
    }

    private List<Attendance> attendances = new List<Attendance>();
    private Dictionary<int, AttendanceInfo> attendanceInfos = new Dictionary<int, AttendanceInfo>();
    private SaveData saveData;

    private IAPManager iAPManager;
    private PeriodicResetHandler periodicResetHandler;

    public AttendanceSystem(IAPManager iAPManager, PeriodicResetHandler periodicResetHandler)
    {
        this.iAPManager = iAPManager;
        this.periodicResetHandler = periodicResetHandler;
        saveData = SaveDataManager.Instance.Get<SaveData>("Attendance/All");

        List<AttendanceInfo> infos = TableManager.Get<AttendanceInfo>("Table/AttendanceInfo");
        for (int i = 0; i < infos.Count; ++i)
        {
            attendanceInfos.Add(infos[i].id, infos[i]);
            attendances.Add(new Attendance(infos[i], periodicResetHandler));
        }

        iAPManager.OnPurchaseSuccess.Subscribe(iap =>
        {
            saveData.isBuyAnyIAP = true;
            CheckAttendanceLock();
        });
        CheckAttendanceLock();

        instance = this;

        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "AttenShown", ResetAttendanceShown);
    }

    private void ResetAttendanceShown()
    {
        saveData.isShwon = false;
    }

    public void ActiveShown()
    {
        saveData.isShwon = true;
    }

    public void CheckAttendanceLock()
    {
        for(int i = 0; i < attendances.Count; ++i)
        {
            if (attendanceInfos[attendances[i].Id].active_type == ActiveType.Daily)
            {
                attendances[i].SetLock(false);
            }
            else if (attendanceInfos[attendances[i].Id].active_type == ActiveType.Any_IAP)
            {
                if (saveData.isBuyAnyIAP)
                {
                    attendances[i].SetLock(false);
                }
                else
                {
                    attendances[i].SetLock(true);
                }
            }
        }
    }

    public List<Attendance> GetViewAttendances()
    {
        List<Attendance> viewAttendances = new List<Attendance>();
        for (int i = 0; i < attendances.Count; ++i)
        {
            if (!attendances[i].IsDone())
            {
                viewAttendances.Add(attendances[i]);
            }
        }
        return viewAttendances;
    }

    public bool IsOpenPopup()
    {
        if (saveData.isShwon)
        {
            return false;
        }

        for (int i = 0; i < attendances.Count; ++i)
        {
            if (attendances[i].IsOpenPopup() && !attendances[i].IsDone())
            {
                return true;
            }
        }
        return false;
    }
}
