using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class GachaRatioInfoDatabase : Database
{
    public enum Rarity
    {
        Normal = 1,
        Rare = 2,
        Epic = 3,
        Unique = 4,
        PickUp = 100
    }
    public class GachaRatioInfo
    {
        public float normal;
        public float rare;
        public float epic;
        public float unique;
        public int floorStar;
        public int pickupStar;
        public List<int> pickupList = new List<int>();
        public float pickupRatio = 0;
        public List<int> removeList = new List<int>();
        // CSV remove_id 원본. 로테이션과 무관하게 항상 제외되는 대상
        public List<int> baseRemoveList = new List<int>();
        // 기간(매월 1일 / 15일)마다 순환하는 픽업 후보. CSV pickup_rotation 컬럼
        public List<int> pickupRotationList = new List<int>();
        // 현재 기간의 픽업 ID. 0 이면 로테이션 미사용. 그룹이 여럿이면 첫 번째 픽업
        public int rotationPickupId = 0;
        // 현재 기간의 픽업 목록. 그룹 수만큼 들어간다
        public List<int> rotationPickupIds = new List<int>();
        // 전환 일자. CSV rotation_days (예 1&7&15&22)
        public int[] rotationDays;
        // 로테이션 기준일. CSV rotation_start
        public DateTime rotationStart = DateTime.MinValue;
        // 픽업 그룹 수. CSV rotation_group. 0 이면 로테이션 미사용
        public int rotationGroup = 0;
        // 자동 산출한 후보 캐시
        public List<int> rotationCandidateCache = null;
        public int appliedRotationStep = int.MinValue;
        
        public Rarity GetRandomRarity()
        {
            float realEpic = epic - (pickupStar == 3 ? pickupRatio : 0);
            float realUnique = unique - (pickupStar == 4 ? pickupRatio : 0);
            if(realEpic < 0)
            {
                realEpic = 0;
            }
            if(realUnique < 0)
            {
                realUnique = 0;
            }
            float maxRatio = normal + rare + realEpic + realUnique + pickupRatio;
            float randomValue = UnityEngine.Random.Range(0, maxRatio);

            Debug.Log($"Gacha Rarity Roll : {randomValue} / {maxRatio} (N:{normal}, R:{rare}, E:{realEpic}, U:{realUnique}, P:{pickupRatio})");

            if(randomValue < normal)
            {
                return Rarity.Normal;
            }
            else if(randomValue < normal + rare)
            {
                return Rarity.Rare;
            }
            else if(randomValue < normal + rare + realEpic)
            {
                return Rarity.Epic;
            }
            else if(randomValue < normal + rare + realEpic + realUnique)
            {
                return Rarity.Unique;
            }
            else
            {
                if(pickupRatio == 0)
                {
                    return Rarity.Epic;
                }
                return Rarity.PickUp;
            }
        }
    }

    private GachaRatioInfo testGachaInfo;
    public GachaRatioInfo TestGachaInfo => testGachaInfo;

    private Dictionary<int, GachaRatioInfo> gachaRatioInfoDic = new Dictionary<int, GachaRatioInfo>();

    public GachaRatioInfoDatabase()
    {
        LoadLocal();
    }

    public void LoadLocal()
    {
        var table = ReadResource("Table/gacha_info");
        
        foreach (var data in table)
        {
            GachaRatioInfo gachaRatioInfo = new GachaRatioInfo();
            gachaRatioInfo.normal = GetFloat(data, "normal");
            gachaRatioInfo.rare = GetFloat(data, "rare");
            gachaRatioInfo.epic = GetFloat(data, "epic");
            gachaRatioInfo.unique = GetFloat(data, "unique");
            gachaRatioInfo.floorStar = GetInt(data, "floor_star");
            gachaRatioInfo.pickupStar = GetInt(data, "pickup_star");
            int id = GetInt(data, "id");

            string pickupStr = GetString(data, "pickup");
            if(!string.IsNullOrEmpty(pickupStr))
            {
                string[] pickupArray = pickupStr.Split('&');
                foreach (var pickup in pickupArray)
                {
                    if(int.TryParse(pickup, out int pickupId))
                    {
                        gachaRatioInfo.pickupList.Add(pickupId);
                    }
                }
            }

            gachaRatioInfo.pickupRatio = GetFloat(data, "pickup_ratio");

            string remove = GetString(data, "remove_id");
            if(!string.IsNullOrEmpty(remove))
            {
                string[] removeArray = remove.Split('&');
                foreach (var removeId in removeArray)
                {
                    if(int.TryParse(removeId, out int removeInt))
                    {
                        gachaRatioInfo.baseRemoveList.Add(removeInt);
                        gachaRatioInfo.removeList.Add(removeInt);
                    }
                }
            }

            string rotation = GetString(data, "pickup_rotation");
            if(!string.IsNullOrEmpty(rotation))
            {
                string[] rotationArray = rotation.Split('&');
                foreach (var rotationId in rotationArray)
                {
                    if(int.TryParse(rotationId, out int rotationInt) && rotationInt > 0)
                    {
                        gachaRatioInfo.pickupRotationList.Add(rotationInt);
                    }
                }
            }

            string rotationDaysStr = GetString(data, "rotation_days");
            if(!string.IsNullOrEmpty(rotationDaysStr))
            {
                string[] dayArray = rotationDaysStr.Split('&');
                List<int> days = new List<int>();
                foreach (var day in dayArray)
                {
                    if(int.TryParse(day, out int dayInt) && dayInt >= 1 && dayInt <= 28)
                    {
                        days.Add(dayInt);
                    }
                }
                days.Sort();
                if(days.Count > 0)
                {
                    gachaRatioInfo.rotationDays = days.ToArray();
                }
            }

            string rotationStartStr = GetString(data, "rotation_start");
            if(!string.IsNullOrEmpty(rotationStartStr)
                && DateTime.TryParse(rotationStartStr, System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime rotationStartDate))
            {
                gachaRatioInfo.rotationStart = rotationStartDate;
            }

            gachaRatioInfo.rotationGroup = GetInt(data, "rotation_group");


            if(id > 0)
            {
                gachaRatioInfoDic.Add(id, gachaRatioInfo);
            }
        }
    }

    public GachaRatioInfo GetGachaRatioInfo(int id)
    {
        if(gachaRatioInfoDic.ContainsKey(id))
        {
            GachaRatioInfo gachaRatioInfo = gachaRatioInfoDic[id];
            ApplyPickupRotation(gachaRatioInfo);
            return gachaRatioInfo;
        }
        return null;
    }

    #region 픽업 로테이션

    // rotation_days 가 비어 있을 때 사용할 기본 전환 일자
    private static readonly int[] DEFAULT_ROTATION_DAYS = new int[] { 1, 15 };
    // rotation_start 가 비어 있을 때 사용할 기본 기준일
    private static readonly DateTime DEFAULT_ROTATION_START = new DateTime(2026, 8, 15);

    public static int[] GetRotationDays(GachaRatioInfo gachaRatioInfo)
    {
        if(gachaRatioInfo == null || gachaRatioInfo.rotationDays == null || gachaRatioInfo.rotationDays.Length == 0)
        {
            return DEFAULT_ROTATION_DAYS;
        }
        return gachaRatioInfo.rotationDays;
    }

    // 전환 일자 배열을 경계로 1씩 증가하는 기간 인덱스
    public static int GetPeriodIndex(DateTime date, int[] rotationDays)
    {
        if(rotationDays == null || rotationDays.Length == 0)
        {
            rotationDays = DEFAULT_ROTATION_DAYS;
        }

        int slot = 0;
        for(int i = 0; i < rotationDays.Length; ++i)
        {
            if(date.Day >= rotationDays[i])
            {
                slot = i;
            }
        }
        return (date.Year * 12 + date.Month - 1) * rotationDays.Length + slot;
    }

    public static int GetPeriodIndex(DateTime date)
    {
        return GetPeriodIndex(date, DEFAULT_ROTATION_DAYS);
    }

    public static DateTime GetRotationNow()
    {
        if(BackEndManager.Instance == null)
        {
            return DateTime.Now;
        }
        return BackEndManager.Instance.GetCurrentServerTime();
    }

    // 기준일로부터 몇 번째 기간인지. (음수 가능) 배경 등 다른 순환 연출에도 쓴다.
    public static int GetRotationStep(GachaRatioInfo gachaRatioInfo, DateTime now)
    {
        int[] days = GetRotationDays(gachaRatioInfo);
        DateTime start = DEFAULT_ROTATION_START;
        if(gachaRatioInfo != null && gachaRatioInfo.rotationStart != DateTime.MinValue)
        {
            start = gachaRatioInfo.rotationStart;
        }
        return GetPeriodIndex(now, days) - GetPeriodIndex(start, days);
    }

    // 길이 length 인 배열에 순환 적용할 인덱스. 배경 스프라이트 등에 쓴다.
    public static int GetRotationIndex(GachaRatioInfo gachaRatioInfo, DateTime now, int length)
    {
        if(length <= 0)
        {
            return -1;
        }
        int step = GetRotationStep(gachaRatioInfo, now);
        return ((step % length) + length) % length;
    }

    // 로테이션 후보. pickup_rotation 이 비어 있으면 pickup_star 등급 풀을 id 오름차순으로 사용한다.
    public List<int> GetRotationCandidates(GachaRatioInfo gachaRatioInfo)
    {
        if(gachaRatioInfo == null)
        {
            return null;
        }
        if(gachaRatioInfo.pickupRotationList.Count > 0)
        {
            return gachaRatioInfo.pickupRotationList;
        }
        if(gachaRatioInfo.rotationCandidateCache != null)
        {
            return gachaRatioInfo.rotationCandidateCache;
        }

        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        if(nemoInfoDatabase == null || gachaRatioInfo.pickupStar <= 0)
        {
            return null;
        }

        NemoInfoDatabase.NemoInfoData[] nemoInfoDatas = nemoInfoDatabase.GetNemoByRarity((Rarity)gachaRatioInfo.pickupStar);
        List<int> candidates = new List<int>();
        foreach (var nemoInfoData in nemoInfoDatas)
        {
            if(!gachaRatioInfo.baseRemoveList.Contains(nemoInfoData.id))
            {
                candidates.Add(nemoInfoData.id);
            }
        }
        candidates.Sort();

        gachaRatioInfo.rotationCandidateCache = candidates;
        return candidates;
    }

    // 현재 기간의 픽업을 계산한다.
    // pickup_ratio 가 0 이면 픽업이 아닌 후보를 뽑기 풀에서 제외하고(4성 방식),
    // 0 보다 크면 pickupList 를 갱신해 확률 가중으로 처리한다(3성 방식).
    public void ApplyPickupRotation(GachaRatioInfo gachaRatioInfo, DateTime? nowOverride = null)
    {
        if(gachaRatioInfo == null || gachaRatioInfo.rotationGroup <= 0)
        {
            return;
        }

        List<int> candidates = GetRotationCandidates(gachaRatioInfo);
        if(candidates == null || candidates.Count == 0)
        {
            return;
        }

        DateTime now = nowOverride ?? GetRotationNow();
        int step = GetRotationStep(gachaRatioInfo, now);
        if(gachaRatioInfo.appliedRotationStep == step && gachaRatioInfo.rotationPickupIds.Count > 0)
        {
            return;
        }

        int group = gachaRatioInfo.rotationGroup;
        if(group > candidates.Count)
        {
            group = candidates.Count;
        }

        // 후보를 그룹 수만큼 앞에서부터 나눠, 각 그룹에서 하나씩 순회 선택한다.
        List<int> picked = new List<int>();
        int size = candidates.Count / group;
        int offset = 0;
        for(int i = 0; i < group; ++i)
        {
            int length = (i == group - 1) ? candidates.Count - offset : size;
            if(length <= 0)
            {
                continue;
            }
            int index = ((step % length) + length) % length;
            picked.Add(candidates[offset + index]);
            offset += length;
        }

        if(picked.Count == 0)
        {
            return;
        }

        gachaRatioInfo.appliedRotationStep = step;
        gachaRatioInfo.rotationPickupIds = picked;
        gachaRatioInfo.rotationPickupId = picked[0];

        gachaRatioInfo.removeList.Clear();
        gachaRatioInfo.removeList.AddRange(gachaRatioInfo.baseRemoveList);

        if(gachaRatioInfo.pickupRatio > 0)
        {
            // 확률 가중 방식 : 픽업 목록만 교체하고 나머지 후보는 그대로 등장시킨다.
            gachaRatioInfo.pickupList.Clear();
            gachaRatioInfo.pickupList.AddRange(picked);
        }
        else
        {
            // 제외 방식 : 이번 기간의 픽업을 제외한 나머지 후보는 뽑기 풀에서 뺀다.
            foreach (var candidate in candidates)
            {
                if(!picked.Contains(candidate) && !gachaRatioInfo.removeList.Contains(candidate))
                {
                    gachaRatioInfo.removeList.Add(candidate);
                }
            }
        }

        Debug.Log("Gacha Pickup Rotation Applied : pickup=[" + string.Join(",", picked) + "], step=" + step + ", now=" + now.ToString("yyyy-MM-dd HH:mm"));
    }

    // 현재 기간의 첫 번째 픽업 ID. 로테이션이 설정되지 않은 뽑기는 0 을 반환한다.
    public int GetRotationPickupId(int gachaId)
    {
        GachaRatioInfo gachaRatioInfo = GetGachaRatioInfo(gachaId);
        if(gachaRatioInfo == null)
        {
            return 0;
        }
        return gachaRatioInfo.rotationPickupId;
    }

    // 현재 기간의 픽업 목록
    public List<int> GetRotationPickupIds(int gachaId)
    {
        GachaRatioInfo gachaRatioInfo = GetGachaRatioInfo(gachaId);
        if(gachaRatioInfo == null)
        {
            return null;
        }
        return gachaRatioInfo.rotationPickupIds;
    }

    // 현재 픽업 기간이 끝나는 시각 (다음 전환일 00:00)
    public static DateTime GetRotationEndTime(DateTime now, int[] rotationDays)
    {
        if(rotationDays == null || rotationDays.Length == 0)
        {
            rotationDays = DEFAULT_ROTATION_DAYS;
        }

        for(int i = 0; i < rotationDays.Length; ++i)
        {
            if(now.Day < rotationDays[i])
            {
                return new DateTime(now.Year, now.Month, rotationDays[i]);
            }
        }
        return new DateTime(now.Year, now.Month, 1).AddMonths(1);
    }

    public static DateTime GetRotationEndTime(DateTime now)
    {
        return GetRotationEndTime(now, DEFAULT_ROTATION_DAYS);
    }

    #endregion
    // 등급 풀이 비어 있을 때의 재추첨 상한. 무한 루프 방지용
    private const int MAX_DRAW_RETRY = 20;

    public int[] GetGachaResult(GachaRatioInfo gachaRatioInfo, int count, int floorLeft = 0, int floorReward = 0, System.Action floorLogAction = null)
    {
        int[] result = new int[count];

        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();

        // floorReward 가 지정된 경우에만 천장이 동작한다.
        bool useFloor = floorReward > 0;

        for(int i = 0; i < count; ++i)
        {
            if(useFloor)
            {
                floorLeft--;
                // 카운트가 이미 천장을 넘긴 경우(floorLeft <= 0)에도 확실히 지급되도록 한다.
                if(floorLeft <= 0)
                {
                    result[i] = floorReward;
                    floorLogAction?.Invoke();
                    useFloor = false;
                    continue;
                }
            }

            int drawId = 0;

            // 등급 풀이 비어 있으면 재추첨한다. 재추첨은 천장 카운트를 소모하지 않는다.
            for(int retry = 0; retry < MAX_DRAW_RETRY; ++retry)
            {
                Rarity rarity = gachaRatioInfo.GetRandomRarity();

                if(rarity == Rarity.PickUp && gachaRatioInfo.pickupList.Count > 0)
                {
                    int pickupIndex = UnityEngine.Random.Range(0, gachaRatioInfo.pickupList.Count);
                    drawId = gachaRatioInfo.pickupList[pickupIndex];
                    break;
                }

                NemoInfoDatabase.NemoInfoData[] nemoInfoDatas = nemoInfoDatabase.GetNemoByRarity(rarity);
                List<NemoInfoDatabase.NemoInfoData> filteredNemoInfoDatas = new List<NemoInfoDatabase.NemoInfoData>();
                foreach (var nemoInfoData in nemoInfoDatas)
                {
                    if(!gachaRatioInfo.removeList.Contains(nemoInfoData.id))
                    {
                        filteredNemoInfoDatas.Add(nemoInfoData);
                    }
                }

                if(filteredNemoInfoDatas.Count == 0)
                {
                    continue;
                }

                int randomIndex = UnityEngine.Random.Range(0, filteredNemoInfoDatas.Count);
                drawId = filteredNemoInfoDatas[randomIndex].id;
                break;
            }

            if(drawId == 0)
            {
                Debug.LogError("GetGachaResult : 추첨 실패. 모든 등급 풀이 비어있는지 확인 필요.");
            }

            result[i] = drawId;
        }

        return result;
    }

    public int GetTargetFloorStar(int gachaId)
    {
        GachaRatioInfo gachaRatioInfo = GetGachaRatioInfo(gachaId);
        if(gachaRatioInfo != null)
        {
            return gachaRatioInfo.floorStar;
        }
        return 3;
    }
}
