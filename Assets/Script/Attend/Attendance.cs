using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using LitJson;
using System;
using UniRx;
using Zenject;
using CodeStage.AntiCheat.ObscuredTypes;
using System.Linq;
public enum AttendanceState
{
    Normal,
    CanClaim,
    Claimed,
}

public class Attendance
{
    [System.Serializable]
    public class SaveData
    {
        public ObscuredInt attendanceCheck = 0;
        public ObscuredInt attendanceRewardCheck = 0;
        public bool isLock = false;
    }

    public class AttendanceData
    {
        [CSVColumn] public int day;
        [CSVColumn] public int item_id;
        [CSVColumn] public int item_amount;

        public ItemArgs GetItemArgs()
        {
            ItemArgs item = new ItemArgs(0, 0);
            item.id = item_id;
            item.value = item_amount;
            return item;
        }
    }

    public static Subject<int> dailyAttendanceCheckSubject = new Subject<int>();
    public static Subject<int> weeklyAttendanceCheckSubject = new Subject<int>();

    private SaveData saveData;

    private PeriodicResetHandler periodicResetHandler;

    private Dictionary<int, List<AttendanceData>> attendanceData = new Dictionary<int, List<AttendanceData>>();
    
    private AttendanceInfo attendanceInfo;
    public AttendanceInfo Info => attendanceInfo;
    public int Id => attendanceInfo.id;

    public Attendance(AttendanceInfo attendanceInfo, PeriodicResetHandler periodicResetHandler)
    {
        this.periodicResetHandler = periodicResetHandler;
        this.attendanceInfo = attendanceInfo;
        saveData = SaveDataManager.Instance.Get<SaveData>("Attendance/" + Id);
        List<AttendanceData> data = TableManager.Get<AttendanceData>("Table/Attendance/" + Id);
        for (int i = 0; i < data.Count; i++)
        {
            if(data[i].day != 0)
            {
                // attendanceData.Add(data[i].day, data[i]);

                if (!attendanceData.ContainsKey(data[i].day))
                {
                    attendanceData[data[i].day] = new List<AttendanceData>();
                }

                attendanceData[data[i].day].Add(data[i]);
            }
        }

        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "DailyAttendanceCheck" + Id, DailyAttendanceCheck);

        if(this.Id == 2)
        {
            Param param = new Param();
            param.Add("attendance_check", saveData.attendanceCheck);

            Backend.GameLog.InsertLogV2("attendance_"+this.Id, param);
        }


        CheckReset();

        try
        {
            DateTime userInDate;
            if(DateTime.TryParse(BackEnd.Backend.UserInDate.ToString().Split('T')[0], out userInDate))
            {
                TimeSpan timeSinceLastLogin = BackEndManager.Instance.GetCurrentServerTime() - userInDate;
                if(timeSinceLastLogin.TotalDays < saveData.attendanceCheck)
                {
                    Param np = new Param();
                    np.Add("attendance_check", saveData.attendanceCheck);
                    np.Add("Distance", saveData.attendanceCheck - timeSinceLastLogin.TotalDays);

                    Backend.GameLog.InsertLogV2("over_attendance", np);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Error parsing UserInDate: " + e.Message);
        }
    }

    public bool IsOpenPopup()
    {
        if(saveData.isLock)
        {
            return false;
        }

        if (saveData.attendanceCheck > saveData.attendanceRewardCheck)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public int GetMaxDay()
    {
        if (attendanceData.Count == 0)
        {
            Debug.LogError("Attendance data is empty for ID: " + Id);
            return 0;
        }

        return attendanceData.Keys.Max();
    }

    public int GetCurrentDay()
    {
        if (saveData.attendanceCheck == 0)
        {
            return 0;
        }

        if( saveData.attendanceCheck > GetMaxDay())
        {
            return GetMaxDay();
        }

        return saveData.attendanceCheck;
    }

    public AttendanceState GetAttendanceState(int day)
    {
        if(saveData.isLock)
        {
            return AttendanceState.Normal;
        }

        if (day > saveData.attendanceCheck)
        {
            return AttendanceState.Normal;
        }
        else
        {
            if(day > saveData.attendanceRewardCheck)
            {
                return AttendanceState.CanClaim;
            }
            else
            {
                return AttendanceState.Claimed;
            }
        }
    }

    public List<ItemArgs> GetAttendanceItem(int day)
    {
        if (attendanceData.ContainsKey(day))
        {
            List<ItemArgs> items = new List<ItemArgs>();
            foreach (var data in attendanceData[day])
            {
                items.Add(data.GetItemArgs());
            }
            return items;
        }
        else
        {
            Debug.LogError("Attendance data not found for day: " + day);
            return null;
        }
    }

    public void DailyAttendanceCheck()
    {
        saveData.attendanceCheck++;

        dailyAttendanceCheckSubject.OnNext(saveData.attendanceCheck);
    }

    public List<ItemArgs> AllClaim()
    {
        List<ItemArgs> items = new List<ItemArgs>();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        for (int i = 1; i <= saveData.attendanceCheck; i++)
        {
            if (GetAttendanceState(i) == AttendanceState.CanClaim)
            {
                List<ItemArgs> item = GetAttendanceItem(i);
                if(item == null)
                {
                    continue;
                }
                items.AddRange(item);
                saveData.attendanceRewardCheck++;
            }
        }

        itemsDB.AddItem(items);
        CheckReset();
        return items;
    }

    public void SetLock(bool isLock)
    {
        saveData.isLock = isLock;
    }

    public void CheckReset()
    {
        if(!this.attendanceInfo.is_repeat)
        {
            return;
        }

        int[] keys = attendanceData.Keys.ToArray();
        for (int i = 0; i < keys.Length; i++)
        {
            if(GetAttendanceState(keys[i]) == AttendanceState.Claimed)
            {
                
            }
            else
            {
                return;
            }
        }

        saveData.attendanceCheck = 0;
        saveData.attendanceRewardCheck = 0;

    }

    public bool IsDone()
    {
        if (saveData.attendanceRewardCheck >= attendanceData.Count)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}