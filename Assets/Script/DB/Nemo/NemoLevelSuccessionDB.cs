using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Numerics;
using System;
using UniRx;

public class NemoLevelSuccessionDB : WritableDatabase
{
    [System.Serializable]
    public class SuccessionSlot
    {
        public bool isUnlocked = false;
        public System.DateTime slotStartTime = System.DateTime.MinValue;
        public int targetNemo = 0;

        public bool IsCanRegistSlot()
        {
            System.DateTime unlockTime = slotStartTime.AddHours(NemoLevelSuccessionDB.REGIST_COOLDOWN_HOURS);
            return BackEndManager.Instance.GetCurrentServerTime() >= unlockTime;
        }

        public System.DateTime GetOpenTime()
        {
            return slotStartTime.AddHours(NemoLevelSuccessionDB.REGIST_COOLDOWN_HOURS);
        }
    }

    [System.Serializable]
    public class SuccessionData
    {
        public List<SuccessionSlot> slots = new List<SuccessionSlot>();
        public List<SuccessionSlot> vipSlot = new List<SuccessionSlot>();
    }

    public static int MAX_SLOT_COUNT = 10;
    public static int REGIST_COOLDOWN_HOURS = 24; // 슬롯 재등록 쿨타임 (시간 단위)
    private SuccessionData successionData;

    public Subject<SuccessionSlot> OnSlotUpdated = new Subject<SuccessionSlot>();

    public NemoLevelSuccessionDB()
    {
        successionData = SaveDataManager.Instance.Get<SuccessionData>("SuccecsionData");    

        if (successionData == null)
        {
            successionData = new SuccessionData();
            successionData.slots = new List<SuccessionSlot>();
            for (int i = 0; i < MAX_SLOT_COUNT; i++)
            {
                successionData.slots.Add(new SuccessionSlot());
            }
        }

        if(successionData.slots == null)
        {
            successionData.slots = new List<SuccessionSlot>();
        }
        
        
        if(successionData.slots.Count < MAX_SLOT_COUNT)
        {
            for (int i = successionData.slots.Count; i < MAX_SLOT_COUNT; i++)
            {
                successionData.slots.Add(new SuccessionSlot());
            }
        }

        if(successionData.slots[0].isUnlocked == false)
        {
            successionData.slots[0].isUnlocked = true; // 첫 번째 슬롯은 기본적으로 잠금 해제
        }

        for(int i = 0; i < 2; ++i)
        {
            SuccessionSlot vipSlot = new SuccessionSlot();
            vipSlot.isUnlocked = true; // VIP 슬롯은 기본적으로 잠금 해제

            successionData.vipSlot.Add(vipSlot); // VIP 슬롯 2개 추가
        }

        int count = 0;
        while (successionData.vipSlot.Count > 2)
        {
            successionData.vipSlot.RemoveAt(successionData.vipSlot.Count - 1); // VIP 슬롯이 2개를 초과하면 제거

            count++;
            if (count > 100) // 무한 루프 방지
            {
                break;
            }
        }
    }

    public void ResetVIPNemo()
    {
        for(int i = 0; i < successionData.vipSlot.Count; i++)
        {
            SuccessionSlot vipSlot = successionData.vipSlot[i];
            vipSlot.targetNemo = 0; // VIP 슬롯의 네모를 초기화
        }
    }

    public void UnlockSlot(SuccessionSlot successionSlot)
    {
        if (successionSlot.isUnlocked)
        {
            return; // 이미 잠금 해제된 슬롯은 다시 잠금 해제할 수 없음
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs unlockCost = GetUnlockCost(successionData.slots.IndexOf(successionSlot));

        BigInteger nowDia = itemsDB.GetItem(12).value;
        if (nowDia < unlockCost.value)
        {
            return; // 다이아가 부족하면 잠금 해제 불가
        }

        itemsDB.AddItem(12, -unlockCost.value); // 다이아 차감

        successionSlot.isUnlocked = true;

        OnSlotUpdated.OnNext(successionSlot); // 슬롯 업데이트 알림
    }

    public ItemArgs GetUnlockCost(int slotIndex)
    {
        BigInteger cost = 1500 * slotIndex;
        return new ItemArgs(12, cost);
    }

    public int GetIndex(SuccessionSlot successionSlot)
    {
        return successionData.slots.IndexOf(successionSlot);
    }

    public void SetNemo(SuccessionSlot successionSlot, int nemoId)
    {
        if(!successionSlot.isUnlocked)
        {
            return;
        }

        successionSlot.targetNemo = nemoId;
        successionSlot.slotStartTime = BackEndManager.Instance.GetCurrentServerTime();
    }

    public int[] GetHighestNemoList(int count)
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        
        int[] hasNemos = userNemoDB.GetHasNemoIds();
        hasNemos = hasNemos.Where(nemoId => userNemoDB.GetNemoData(nemoId).level > 0).ToArray(); // 레벨이 0 이상인 네모만 필터링
        hasNemos = hasNemos.Where(nemoId => !HasSuccessionNemo(nemoId)).ToArray(); // 승계 슬롯에 없는 네모만 필터링
        hasNemos = hasNemos.OrderByDescending(nemoId => userNemoDB.GetNemoData(nemoId).level).ToArray();

        int[] returnNemos = new int[count];
        for (int i = 0; i < count; i++)
        {
            if (i < hasNemos.Length)
            {
                returnNemos[i] = hasNemos[i];
            }
            else
            {
                returnNemos[i] = 0; // 0 means no nemo
            }
        }
        return returnNemos;
    }

    public int GetSuccessionLevel()
    {
        int[] highestNemos = GetHighestNemoList(5);

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int level = userNemoDB.GetNemoData(highestNemos[4]).level;
        return level;
    }

    public SuccessionSlot GetSuccessionSlot(int index)
    {
        if (index < 0 || index >= MAX_SLOT_COUNT)
        {
            return null; // 유효하지 않은 인덱스
        }
        return successionData.slots[index];
    }

    public SuccessionSlot GetSuccessionSlotVIP(int index)
    {
        if (index < 0 || index >= successionData.vipSlot.Count)
        {
            return null; // 유효하지 않은 인덱스
        }
        return successionData.vipSlot[index];
    }

    public bool HasSuccessionNemo(int nemoId)
    {
        foreach (var slot in successionData.slots)
        {
            if (slot.isUnlocked && slot.targetNemo == nemoId)
            {
                return true; // 해당 네모가 승계 슬롯에 존재함
            }
        }

        foreach (var slot in successionData.vipSlot)
        {
            if (slot.isUnlocked && slot.targetNemo == nemoId)
            {
                return true; // VIP 슬롯에서도 해당 네모가 존재함
            }
        }

        return false; // 해당 네모가 승계 슬롯에 없음
    }

    public int[] GetSelectableNemos()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int[] hasNemos = userNemoDB.GetHasNemoIds();
        int[] highestNemos = GetHighestNemoList(5);
        
        var selectableNemos = hasNemos.Where(nemoId => !HasSuccessionNemo(nemoId) && !highestNemos.Contains(nemoId)).ToArray();
        
        return selectableNemos;
    }

    public void ReleaseNemoSlot(SuccessionSlot successionSlot)
    {
        successionSlot.targetNemo = 0;
        successionSlot.slotStartTime = BackEndManager.Instance.GetCurrentServerTime();
    }

    public void ResetTime(SuccessionSlot successionSlot)
    {
        successionSlot.slotStartTime = DateTime.MinValue;
    }

    public ItemArgs GetResetTimeCost(SuccessionSlot successionSlot)
    {
        int maxCost = 100;
        System.DateTime endTime = successionSlot.slotStartTime.AddHours(NemoLevelSuccessionDB.REGIST_COOLDOWN_HOURS);
        System.TimeSpan leftTime = endTime - BackEndManager.Instance.GetCurrentServerTime();
        float ratio = (float)leftTime.TotalSeconds / (NemoLevelSuccessionDB.REGIST_COOLDOWN_HOURS * 3600);

        BigInteger cost = (BigInteger)(Math.Round(maxCost * ratio));

        if(cost < 0)
        {
            cost = 0; // 비용이 음수가 되지 않도록 보정
        }
        if (cost > 100)
        {
            cost = 100; // 최대 비용은 100으로 제한
        }
        return new ItemArgs(12, cost);
    }

    public bool IsCanActiveUnlockButton(SuccessionSlot successionSlot)
    {
        int index = GetIndex(successionSlot);
        int beforeIndex = index - 1;
        if (beforeIndex < 0)
        {
            return false; // 첫 번째 슬롯은 항상 활성화
        }
        SuccessionSlot beforeSlot = GetSuccessionSlot(beforeIndex);
        if (beforeSlot.isUnlocked)
        {
            return true;
        }

        return false;
    }

    public override void Load()
    {
    }

    public override void Save()
    {
    }
}
