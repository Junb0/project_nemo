using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Numerics;
using System.Linq;
using Zenject;
public class DiaAttendanceEventSystem
{
    [System.Serializable]
    public class AttendanceData
    {
        [CSVColumn] public int id;
        [CSVColumn] public string date;
        [CSVColumn] public int reward_id;
        [CSVColumn] public int reward_amount;

        public DateTime GetDateTime()
        {
            return System.DateTime.Parse(date, System.Globalization.CultureInfo.CreateSpecificCulture("KO-KR"));
        }

        public ItemArgs GetReward()
        {
            return new ItemArgs(reward_id, reward_amount);
        }
    }
    
    [System.Serializable]
    public class SaveData
    {
        public int lastReceiveId = -1;
        public int attendanceCount = 0;
    }
    
    
    private Dictionary<int, AttendanceData> attendanceDataDictionary = new Dictionary<int, AttendanceData>();
    private SaveData saveData;

    public static ItemArgs FILL_STACK_COST = new ItemArgs(12, 500);

    [Inject] private PeriodicResetHandler periodicResetHandler;
    private int id;

    public static string REDDOT_PATH = "DiaAtten";
    public DiaAttendanceEventSystem(int id, PeriodicResetHandler periodicResetHandler)
    {
        this.periodicResetHandler = periodicResetHandler;
        this.id = id;
        var datas = TableManager.Get<AttendanceData>("Table/DiaAttendanceEventData_"+id);
        foreach (var data in datas)
        {
            attendanceDataDictionary.Add(data.id, data);
        }

        saveData = SaveDataManager.Instance.Get<SaveData>("DiaAttendance_" + id);
        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "DiaAtten"+id, () =>
        {
            AddAttendanceCount();
        });

        CheckAttendanceRedDot();
    }
    public void AddAttendanceCount()
    {
        if(IsEventStartOver())
            saveData.attendanceCount++;

        
        CheckAttendanceRedDot();
    }

    public void CheckAttendanceRedDot()
    {
        int[] ids = attendanceDataDictionary.Keys.ToArray();

        for (int i = 0; i < ids.Length; i++)
        {
            if (IsCanClaim(ids[i]))
            {
                RedDotController.ActiveRedDot(REDDOT_PATH);
                return;
            }
            else
            {
            }
        }

        RedDotController.DisableRedDot(REDDOT_PATH);
    }

    public List<AttendanceData> GetAllData()
    {
        return attendanceDataDictionary.Values.ToList();
    }
    
    public List<ItemArgs> ClaimAll()
    {
        List<ItemArgs> rewards = new List<ItemArgs>();
        int[] keys = attendanceDataDictionary.Keys.ToArray();
        for (int i = 0; i < keys.Length; i++)
        {
            if (IsCanClaim(keys[i]))
            {
                if(saveData.lastReceiveId < keys[i])
                    saveData.lastReceiveId = keys[i];
                ItemArgs reward = attendanceDataDictionary[keys[i]].GetReward();
                rewards.Add(reward);
            }
        }
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(rewards);
        return rewards;
    }

    public bool IsInTime(DateTime now)
    {
        int[] keys = attendanceDataDictionary.Keys.ToArray();
        DateTime minTime = attendanceDataDictionary[keys[0]].GetDateTime();
        DateTime maxTime = attendanceDataDictionary[keys[keys.Length - 1]].GetDateTime();

        return now >= minTime && now <= maxTime;
    }

    public bool IsEventStartOver()
    {
        DateTime now = BackEndManager.Instance.GetCurrentServerTime();
        int[] keys = attendanceDataDictionary.Keys.ToArray();
        DateTime minTime = attendanceDataDictionary[keys[0]].GetDateTime();

        return now > minTime;
    }

    public bool IsReceived(int id)
    {
        return saveData.lastReceiveId >= id;
    }

    public bool IsActive(int id)
    {
        if(IsLapsedId(id))
            return true;
        if(IsTodayId(id))
            return true;
        return false;
    }

    public bool IsCanClaim(int id)
    {
        if(id > saveData.attendanceCount)
            return false;

        if (!attendanceDataDictionary.ContainsKey(id))
            return false;

        if (!IsActive(id))
            return false;

        if (IsReceived(id))
            return false;

        return true;
    }


    public bool IsLapsedId(int id)
    {
        if (!attendanceDataDictionary.ContainsKey(id))
            return false;

        DateTime dateTime = attendanceDataDictionary[id].GetDateTime();
        DateTime now = BackEndManager.Instance.GetCurrentServerTime();

        return now.Year > dateTime.Year || (now.Year == dateTime.Year && now.Month > dateTime.Month) || (now.Year == dateTime.Year && now.Month == dateTime.Month && now.Day > dateTime.Day);
    }

    public bool IsTodayId(int id)
    {
        if (!attendanceDataDictionary.ContainsKey(id))
            return false;

        DateTime dateTime = attendanceDataDictionary[id].GetDateTime();
        DateTime now = BackEndManager.Instance.GetCurrentServerTime();

        return now.Year == dateTime.Year && now.Month == dateTime.Month && now.Day == dateTime.Day;
    }

    public int GetTodayId(DateTime now)
    {
        int[] keys = attendanceDataDictionary.Keys.ToArray();
        for (int i = 0; i < keys.Length; i++)
        {
            DateTime dateTime = attendanceDataDictionary[keys[i]].GetDateTime();
            if (now.Year == dateTime.Year && now.Month == dateTime.Month && now.Day == dateTime.Day)
            {
                return keys[i];
            }
        }

        return -1;
    }

    public bool IsCanAllClaim()
    {
        int[] ids = attendanceDataDictionary.Keys.ToArray();

        for (int i = 0; i < ids.Length; i++)
        {
            if (IsCanClaim(ids[i]))
            {
                return true;
            }
        }

        return false;
    }

    public bool IsCanAddStack()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger haveAmount = itemsDB.GetItem(FILL_STACK_COST.id).value;
        if (haveAmount < FILL_STACK_COST.value) return false;


        int[] ids = attendanceDataDictionary.Keys.ToArray();

        for (int i = 0; i < ids.Length; i++)
        {
            if (IsActive(ids[i]) && saveData.attendanceCount < ids[i] && !IsReceived(ids[i]))
                return true;
        }

        return false;
    }

    public void AddStack()
    {
        if (!IsCanAddStack()) return;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(FILL_STACK_COST.id, -FILL_STACK_COST.value);

        saveData.attendanceCount++;
    }

    public int GetAttendanceCount()
    {
        return saveData.attendanceCount;
    }

    public int GetCount()
    {
        return attendanceDataDictionary.Count;
    }
}
