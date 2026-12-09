using System.Collections;
using System.Collections.Generic;
using BackEnd.Functions;
using UnityEngine;
using CodeStage.AntiCheat.ObscuredTypes;

public class OutGameEventSystem
{
    [System.Serializable]
    public class EventData
    {
        [CSVColumn] public int id;
        [CSVColumn] public string startTime;
        [CSVColumn] public string endTime;
        
        public ObscuredDateTime startTimeParsed;
        public ObscuredDateTime endTimeParsed;
    }

    private Dictionary<int, EventData> eventDataDictionary = new Dictionary<int, EventData>();

    public OutGameEventSystem()
    {
        var datas = TableManager.Get<EventData>("Table/OutGameEventData");
        foreach (var data in datas)
        {
            eventDataDictionary.Add(data.id, new EventData
            {
                id = data.id,
                startTimeParsed = System.DateTime.Parse(data.startTime, System.Globalization.CultureInfo.CreateSpecificCulture("KO-KR")),
                endTimeParsed = System.DateTime.Parse(data.endTime, System.Globalization.CultureInfo.CreateSpecificCulture("KO-KR"))
            });
        }
#if UNITY_EDITOR
        // 에디터 미리보기 모드(DevPreview): 출시 전 이벤트를 어제부터 3주로 연다(표는 그대로).
        // 검증용 fixture 모드(Golden Master·밸런스 도구)에서는 끈다.
        if (DevPreview.IsOn && !GoldenMasterFixture.IsActive)
        {
            System.DateTime start = System.DateTime.Now.Date.AddDays(-1);
            foreach (int id in DevPreview.PreviewEventIds)
            {
                if (!eventDataDictionary.TryGetValue(id, out var data)) continue;
                data.startTimeParsed = start;
                data.endTimeParsed = start.AddDays(21).AddSeconds(-1);
            }
        }
#endif
    }

    public System.DateTime GetEventStartTime(int id)
    {
        if (eventDataDictionary.TryGetValue(id, out EventData data))
        {
            return data.startTimeParsed;
        }
        Debug.LogError($"Event ID {id} not found.");
        return System.DateTime.MinValue;
    }

    public System.DateTime GetEventEndTime(int id)
    {
        if (eventDataDictionary.TryGetValue(id, out EventData data))
        {
            return data.endTimeParsed;
        }
        Debug.LogError($"Event ID {id} not found.");
        return System.DateTime.MaxValue;
    }

    public bool IsEventActive(int id)
    {
        if (eventDataDictionary.TryGetValue(id, out EventData data))
        {
            System.DateTime now = BackEndManager.Instance.GetCurrentServerTime();
            return now >= data.startTimeParsed && now <= data.endTimeParsed;
        }
        Debug.LogError($"Event ID {id} not found.");
        return false;
    }

    public System.TimeSpan GetLeftTime(int id)
    {
        if (eventDataDictionary.TryGetValue(id, out EventData data))
        {
            System.DateTime now = BackEndManager.Instance.GetCurrentServerTime();
            if (now < data.endTimeParsed)
            {
                return data.endTimeParsed - now;
            }
            else
            {
                return System.TimeSpan.Zero;
            }
        }
        return System.TimeSpan.Zero;
    }
}
