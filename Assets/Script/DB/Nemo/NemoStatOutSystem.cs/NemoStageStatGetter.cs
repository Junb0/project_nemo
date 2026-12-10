using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI.Extensions.Tweens;
using UniRx;
// using BackEnd.Quobject.SocketIoClientDotNet.Client;

public enum StatType
{
    Damage,
    Hp,
    AttackSpeed,
    CriticalChance,
    CriticalDamage,
    SkillCoolTime,
    SkillDamage,
    Speed,
    Guard,
    HpDrain,
    HpRegen,
    FinalHp,
    FinalDamage
}
public class NemoStageStatGetter
{
    public struct ArtifactEquipData
    {
        public int pos;
        public int id;
        public BuffData buffData;
    }
    public struct EnchantEquipData
    {
        public int pos;
        public EnchantType enchantType;
        public BuffData buffData;
    }
    class ArtifactMaxModifier
    {
        public string source;
        public int value;
    }
    private static int statMax = 200;
    public static int statPlusGaze = 20;
    public static int statMinusGaze = 7;
    private static int statMinusMax = 70;
    private static List<ArtifactMaxModifier>[] artifactMaxModifiers;
    private static List< modifierStat>[]statModifiers;
    public static Dictionary<StatType, Subject<NemoInfoDatabase.NemoStatData>> OnChangeStat;
    public static Dictionary<StatType, Subject<Tuple<bool,bool>>> OnChangeStatGaze;//pos, isPlus
    public static Subject<NemoInfoDatabase.NemoStatData> OnChange;
    public static Subject<UniRx.Unit> OnRejectArtifact;
    public static Subject<ArtifactIngameData>[] OnAddArtifact;

    public static List<ArtifactEquipData> currentEquipArtifactData = new List<ArtifactEquipData>();
    public static List<EnchantEquipData> currentEquipEnchantData = new List<EnchantEquipData>();

    public static int GetArtifactMax(int pos)
    {
        if (artifactMaxModifiers == null || pos < 0 || pos >= artifactMaxModifiers.Length)
        {
            Debug.LogError("NemoStageStatGetter.GetArtifactMax: pos is out of range or artifactMax is not initialized");
            return 0;
        }
        if(artifactMaxModifiers[pos] == null)
        {
            return 4;
        }
        return Mathf.Min(4 + artifactMaxModifiers[pos].Sum(m => m.value), 10);
    }
    public static int SetArtifactMax(int pos, int value, string source)
    {
        if (artifactMaxModifiers == null || pos < 0 || pos >= artifactMaxModifiers.Length)
        {
            Debug.LogError("NemoStageStatGetter.SetArtifactMax: pos is out of range or artifactMax is not initialized");
            return 0;
        }

        if (artifactMaxModifiers[pos] == null)
        {
            artifactMaxModifiers[pos] = new List<ArtifactMaxModifier>();
        }

        var list = artifactMaxModifiers[pos];

        // 기존 source 찾기
        var modifier = list.FirstOrDefault(m => m.source == source);

        if (modifier != null)
        {
            // 값 갱신
            modifier.value = value;
        }
        else
        {
            // 새로 추가
            list.Add(new ArtifactMaxModifier
            {
                source = source,
                value = value
            });
        }
        OnChangeArtifactList[pos].OnNext(nemoArtifactList[pos]);
        return GetArtifactMax(pos);
    }
    // ---------- 스팀판 이어하기(SteamResume) ----------
    /// <summary>판 안에서 쌓인 수치. 유물 목록 · 버프는 유물을 다시 넣어 되살리므로 여기 없다.</summary>
    public class RunStats
    {
        public NemoInfoDatabase.NemoStatData stat;
        public List<modifierStat>[] modifiers;
        public Dictionary<string, int>[] artifactMax;
    }
    public static RunStats SaveRun() => new RunStats
    {
        stat = nemoStatData,
        modifiers = statModifiers.Select(l => l == null ? new List<modifierStat>() : l.ToList()).ToArray(),
        artifactMax = artifactMaxModifiers.Select(l => l == null ? new Dictionary<string, int>() : l.ToDictionary(m => m.source, m => m.value)).ToArray(),
    };
    public static void LoadArtifactMax(RunStats s)
    {
        for (int i = 0; i < artifactMaxModifiers.Length; i++)
            artifactMaxModifiers[i] = s.artifactMax[i].Select(m => new ArtifactMaxModifier { source = m.Key, value = m.Value }).ToList();
    }
    public static void LoadRun(RunStats s)
    {
        nemoStatData = s.stat;
        for (int i = 0; i < statModifiers.Length; i++) statModifiers[i] = s.modifiers[i].ToList();
        LoadArtifactMax(s);
        foreach (var change in OnChangeStat.Values) change.OnNext(nemoStatData); // 화면 숫자
    }
    public static List<modifierStat> GetUnitStatModifiers(int pos)
    {
        if (statModifiers == null || pos < 0 || pos >= statModifiers.Length)
        {
            Debug.LogError("NemoStageStatGetter.GetUnitStatModifiers: pos is out of range or statModifiers is not initialized");
            return new List<modifierStat>();
        }
        if(statModifiers[pos] == null)
        {
            statModifiers[pos] = new List<modifierStat>();
        }
        return statModifiers[pos];
    }

    public static void AddUnitStatModifier(int pos, modifierStat modifier)
    {
         if (statModifiers == null || pos < 0 || pos >= statModifiers.Length)
        {
            Debug.LogError("NemoStageStatGetter.AddUnitStatModifier: pos is out of range or statModifiers is not initialized");
            return;
        }
        if(statModifiers[pos] == null)
        {
            statModifiers[pos] = new List<modifierStat>();
        }
        statModifiers[pos].Add(modifier);
    }
    public static Subject<List<ArtifactIngameData>>[] OnChangeArtifactList;
    public static NemoInfoDatabase.NemoStatData GetNull()
    {
        NemoInfoDatabase.NemoStatData nemoStatData = new NemoInfoDatabase.NemoStatData
        {
            damage = 0,
            hp = 0,
            attackSpeed = 0,
            criticalChance = 0,
            criticalDamage = 0,
            skillCoolTime = new float[3] { 0, 0, 0 },
            skillDamage = new float[3] { 0, 0, 0 },
            speed = 0,
            guard = 0,
            hpDrain = 0,
            hpRegen = 0
        };
        return nemoStatData;
    }
    public static NemoInfoDatabase.NemoStatData nemoStatData;
    private static List<ArtifactIngameData>[] nemoArtifactList;
    public static int GetNemoCount()
    {
        return  StageBinder.namoDeckCreate.DeckNamoList.Count;
    }
    public static void MissionCheck(int pos)
    {
        int[] tier = { 0, 0, 0, 0, 0 };
        ArtifactInfoDB artifactInfoDatabase = DatabaseCenter.Get<ArtifactInfoDB>();
        foreach (var artifactIngameData in nemoArtifactList[pos])
        {
            tier[artifactInfoDatabase.GetArtifact(artifactIngameData.id).grade]++;
        }
        if (tier[3] >= 3)
            EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Legend_artifact_full_one_nemo, 1));
        if (tier[4] >= 3)
            EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Relics_artifact_full_one_nemo, 1));

    }
    public static void AddArtifactTry(int pos, int id, EnchantType enchantType, bool init = false)
    {
        if(!init)
        id = StageBinder.stageBlessingController.ResolveArtifactEquip(id);
        AddArtifact(pos, id, enchantType);
    }
    public static void AddArtifact(int pos, int id, EnchantType enchantType)
    {
        if (pos < 0) return;
        if (pos >= nemoArtifactList.Length)
        {
            Debug.LogError("NemoStageStatGetter.AddArtifact: pos is out of range");
            return;
        }
        if (!SteamResume.Record(SteamResume.Act.Artifact, id, pos, (int)enchantType)) return;
        nemoArtifactList[pos].Add(new ArtifactIngameData { id = id, enchantType = enchantType });
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        if (!SteamResume.Restoring) // 스팀판 이어하기로 다시 넣을 때는 세지 않는다
        {
            SteamMeta.RecordArtifact(id); // 스팀판 유물 도감
            EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Stage_artifact_get, 1));
            EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Artifact_collect, 1, id));
            MissionCheck(pos);
        }
        float multiplier = 1;
        if(enchantType == EnchantType.Luxury)
        {
            multiplier = 2f;
        }
        if(enchantType == EnchantType.Expansion)
        {
            SetArtifactMax(pos, 1, $"Expansion_{id}");
        }

        foreach (var stat in artifactInfoDB.ArtifactDic[id].stat.statDic)
        {
            if (stat.Key == StatType.Damage || stat.Key == StatType.Hp)
            {
                AddStat( stat.Key, stat.Value * multiplier);
            }
            
        }
        OnChangeArtifactList[pos].OnNext(nemoArtifactList[pos]);
        OnAddArtifact[pos].OnNext(new ArtifactIngameData { id = id, enchantType = enchantType });
        if(nemoArtifactList[pos].Count(x => x.id == id) > 1)
        {
            return;
        }
        BuffData buffData = new BuffData()
        {
            pos = pos
        };
        
        ArtifactList.ArtifactOneFactory(StageBinder.namoDeckCreate.DeckNamoList[pos], id, buffData);
        NemoOtherStat.AddStats(pos,artifactInfoDB.GetArtifact(id).keywords);
        
        currentEquipArtifactData.Add(new ArtifactEquipData
        {
            pos = pos,
            id = id,
            buffData = buffData
        });
        if(enchantType != EnchantType.None && enchantType != EnchantType.Expansion && enchantType != EnchantType.Luxury)
        {
            currentEquipEnchantData.Add(new EnchantEquipData
            {
                pos = pos,
                enchantType = enchantType,
                buffData = buffData
            });
        }

        //StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        //{
        //    //ArtifactList.ArtifactFactory(StageBinder.namoDeckCreate.DeckNamoList[pos], id, buffData);
            

        //}).AddTo(StageBinder.namoDeckCreate);

    
    }
    public static int GetPosById(int id)
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType());
        int idx = -1;
        foreach(var i in deckData.nemoPosition.Keys)
        {
            if(i == id)
            {
                idx = i;
                break;
            }
        }
        if(idx == -1)
        {
            Debug.LogError("NemoStageStatGetter.GetPosById: nemo not found");
            return -1;
        }
        return idx;
    }

    public static int GetArtifactCount(int pos)
    {
        if(pos>=nemoArtifactList.Length || pos < 0)
        {
            Debug.LogError("NemoStageStatGetter.GetArtifactCount: pos is out of range");
            return 3;
        }
        return nemoArtifactList[pos].Count;
    }
    public static List<ArtifactIngameData> GetArtifactList(int pos)
    {
        if(pos>=nemoArtifactList.Length)
        {
            Debug.LogError("NemoStageStatGetter.GetArtifactList: pos is out of range");
            return new List<ArtifactIngameData>();
        }
        return nemoArtifactList[pos];
    }
    public static bool IsArtifactFull()
    {
        for (int i = 0; i < nemoArtifactList.Length; i++)
        {
            if (nemoArtifactList[i].Count < GetArtifactMax(i))
            {
                return false;
            }
        }
        return true;
    }

    public static void Init()
    {
        StageSpecialStat.Init();
        NemoOtherStat.Init();
        currentEquipArtifactData.Clear();
        currentEquipEnchantData.Clear();
        nemoStatData = new NemoInfoDatabase.NemoStatData();
        OnChange = new Subject<NemoInfoDatabase.NemoStatData>();
        OnChangeStat = new Dictionary<StatType, Subject<NemoInfoDatabase.NemoStatData>>();
        OnChangeStatGaze = new Dictionary<StatType, Subject<Tuple<bool, bool>>>();
        OnRejectArtifact = new Subject<UniRx.Unit>();
        statModifiers = new List<modifierStat>[5];
        artifactMaxModifiers = new List<ArtifactMaxModifier>[5];
        for (StatType i = 0; (int)i < Enum.GetValues(typeof(StatType)).Length; i++)
        {
            OnChangeStat.Add(i, new Subject<NemoInfoDatabase.NemoStatData>());
            if (i == StatType.Damage || i == StatType.Hp)
            {
                OnChangeStatGaze.Add(i, new Subject<Tuple<bool, bool>>());
                OnChangeStatGaze[i] = new Subject<Tuple<bool, bool>>();
                
            }

            OnChangeStat[i] = new Subject<NemoInfoDatabase.NemoStatData>();
        }

        nemoArtifactList = new List<ArtifactIngameData>[5];
        for (int i = 0; i < nemoArtifactList.Length; i++)
        {
            nemoArtifactList[i] = new List<ArtifactIngameData>();
        }
        OnChangeArtifactList = new Subject<List<ArtifactIngameData>>[5];
        for (int i = 0; i < nemoArtifactList.Length; i++)
        {
            OnChangeArtifactList[i] = new Subject<List<ArtifactIngameData>>();
        }
        OnAddArtifact = new Subject<ArtifactIngameData>[5];
        for (int i = 0; i < OnAddArtifact.Length; i++)
        {
            OnAddArtifact[i] = new Subject<ArtifactIngameData>();
        }

        nemoStatData = new NemoInfoDatabase.NemoStatData();
        nemoStatData.damage = 0;
        nemoStatData.hp = 0;
        nemoStatData.attackSpeed = 0;
        nemoStatData.criticalChance = 0;
        nemoStatData.criticalDamage = 0;
        nemoStatData.skillCoolTime = new float[3] { 0, 0, 0 };
        nemoStatData.skillDamage = new float[3] { 0, 0, 0 };
        nemoStatData.speed = 0;
        nemoStatData.guard = 0;
        nemoStatData.hpDrain = 0;
        nemoStatData.hpRegen = 0;
        nemoStatData.finalDamage = 0;
    

         StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            List<BufBase> bufList = new List<BufBase>();
            //ArtifactList.ArtifactFactory(StageBinder.namoDeckCreate.DeckNamoList[pos], id, buffData);
            foreach(var data in currentEquipArtifactData)
            {
                BufBase buf = ArtifactList.ArtifactFactory(StageBinder.namoDeckCreate.DeckNamoList[data.pos], data.id, data.buffData);
                if(buf != null)
                {
                    bufList.Add(buf);
                }
            }

            bufList.Sort((a, b) => a.priority.CompareTo(b.priority));

            foreach(var buf in bufList)
            {
                Namo namo = buf.namo;
                namo.AddState(buf);
            }
            
            List<BufBase> enchantBufList = new List<BufBase>();
            foreach(var data in currentEquipEnchantData)
            {
                BufBase buf = ArtifactList.EnchantFactory(StageBinder.namoDeckCreate.DeckNamoList[data.pos], data.enchantType, data.buffData);
                if(buf != null)
                {
                    enchantBufList.Add(buf);
                }
            }

            enchantBufList.Sort((a, b) => a.priority.CompareTo(b.priority));

            foreach(var buf in enchantBufList)
            {
                Namo namo = buf.namo;
                namo.AddState(buf);
            }

        }).AddTo(StageBinder.namoDeckCreate);
    }

    public NemoStageStatGetter()
    {
        Init();
    }
    public static void SetStat( StatType statType, float value)
    {
        switch (statType)
        {
            case StatType.Damage:
                nemoStatData.damage = value;
                OnChangeStat[StatType.Damage].OnNext(nemoStatData);
                break;
            case StatType.Hp:
                nemoStatData.hp = value;
                OnChangeStat[StatType.Hp].OnNext(nemoStatData);
                break;
            case StatType.AttackSpeed:
                nemoStatData.attackSpeed = value;
                OnChangeStat[StatType.AttackSpeed].OnNext(nemoStatData);
                break;
            case StatType.CriticalChance:
                nemoStatData.criticalChance = value;
                OnChangeStat[StatType.CriticalChance].OnNext(nemoStatData);
                break;
            case StatType.CriticalDamage:
                nemoStatData.criticalDamage = value;
                OnChangeStat[StatType.CriticalDamage].OnNext(nemoStatData);
                break;
            case StatType.Speed:
                nemoStatData.speed = value;
                OnChangeStat[StatType.Speed].OnNext(nemoStatData);
                break;
            case StatType.Guard:    
                nemoStatData.guard = value;
                OnChangeStat[StatType.Guard].OnNext(nemoStatData);
                break;
            case StatType.HpDrain:
                nemoStatData.hpDrain = value;
                OnChangeStat[StatType.HpDrain].OnNext(nemoStatData);
                break;
            case StatType.HpRegen:  
                nemoStatData.hpRegen = value;
                OnChangeStat[StatType.HpRegen].OnNext(nemoStatData);
                break;
            case StatType.FinalDamage:
                //nemoStatData.damage = value;
                OnChangeStat[StatType.Damage].OnNext(nemoStatData);
                break;
            case StatType.FinalHp:
                //nemoStatData.hp = value;
                OnChangeStat[StatType.Hp].OnNext(nemoStatData);
                break;
        }
        OnChange.OnNext(nemoStatData);
    }
    public static void SetStat(int pos, StatType statType, float[] value)
    {
        switch (statType)
        {
            case StatType.SkillCoolTime: 
                nemoStatData.skillCoolTime = value;
                OnChangeStat[StatType.SkillCoolTime].OnNext(nemoStatData);
                break;
            case StatType.SkillDamage:
                nemoStatData.skillDamage = value;
                OnChangeStat[StatType.SkillDamage].OnNext(nemoStatData);
                break;
        }
        OnChange.OnNext(nemoStatData);
    }
    public static void AddStatPoint( StatType statType)
    {
        AddStat( statType, statPlusGaze);
    }
    public static void SubStatPoint( StatType statType)
    {
        AddStat( statType, -statMinusGaze);
    }
    public static void AddStat(StatType statType, float value)
    {
        switch (statType)
        {
            case StatType.Damage:
                nemoStatData.damage += value;
                OnChangeStat[StatType.Damage].OnNext(nemoStatData);
                break;
            case StatType.Hp:
                nemoStatData.hp += value;
                OnChangeStat[StatType.Hp].OnNext(nemoStatData);
                break;
            case StatType.AttackSpeed:
                nemoStatData.attackSpeed += value;
                OnChangeStat[StatType.AttackSpeed].OnNext(nemoStatData);
                break;
            case StatType.CriticalChance:
                nemoStatData.criticalChance += value;
                OnChangeStat[StatType.CriticalChance].OnNext(nemoStatData);
                break;
            case StatType.CriticalDamage://100이 100%
                nemoStatData.criticalDamage += value;
                OnChangeStat[StatType.CriticalDamage].OnNext(nemoStatData);
                break;
            case StatType.Speed:
                nemoStatData.speed += value;
                OnChangeStat[StatType.Speed].OnNext(nemoStatData);
                break;
            case StatType.Guard:
                nemoStatData.guard += value;
                OnChangeStat[StatType.Guard].OnNext(nemoStatData);
                break;
            case StatType.HpDrain:
                nemoStatData.hpDrain += value;
                OnChangeStat[StatType.HpDrain].OnNext(nemoStatData);
                break;
            case StatType.HpRegen:
                nemoStatData.hpRegen += value;
                OnChangeStat[StatType.HpRegen].OnNext(nemoStatData);
                break;
            case StatType.FinalDamage:
                //nemoStatData.damage += value * 100;
                //OnChangeStat[StatType.Damage].OnNext(nemoStatData);
                break;
            case StatType.FinalHp:
                //nemoStatData.hp += value * 100;
                //OnChangeStat[StatType.Hp].OnNext(nemoStatData);
                break;
            case StatType.SkillCoolTime:
                nemoStatData.skillCoolTime[0] += value;
                nemoStatData.skillCoolTime[1] += value;
                nemoStatData.skillCoolTime[2] += value;
                OnChangeStat[StatType.SkillCoolTime].OnNext(nemoStatData);
                break;
            case StatType.SkillDamage:
                nemoStatData.skillDamage[0] += value;
                nemoStatData.skillDamage[1] += value;
                nemoStatData.skillDamage[2] += value;
                OnChangeStat[StatType.SkillDamage].OnNext(nemoStatData);
                break;

        }
        OnChange.OnNext(nemoStatData);
    }
    public static void AddStat(int pos, StatType statType, float[] value)
    {
        switch (statType)
        {
            case StatType.SkillCoolTime:
                nemoStatData.skillCoolTime[0] += value[0];
                nemoStatData.skillCoolTime[1] += value[1];
                nemoStatData.skillCoolTime[2] += value[2];
                OnChangeStat[StatType.SkillCoolTime].OnNext(nemoStatData);
                break;
            case StatType.SkillDamage:
                nemoStatData.skillDamage[0] += value[0];
                nemoStatData.skillDamage[1] += value[1];
                nemoStatData.skillDamage[2] += value[2];
                OnChangeStat[StatType.SkillDamage].OnNext(nemoStatData);
                break;
        }
        OnChange.OnNext(nemoStatData);
    }
    public static float GetStat( StatType statType)
    {

        switch (statType)
        {
            case StatType.Damage:
                return nemoStatData.damage;
            case StatType.Hp:
                return nemoStatData.hp;
            case StatType.AttackSpeed:
                return nemoStatData.attackSpeed;
            case StatType.CriticalChance:
                return nemoStatData.criticalChance;
            case StatType.CriticalDamage:
                return nemoStatData.criticalDamage;
            case StatType.SkillCoolTime:
                return nemoStatData.skillCoolTime[0];
            case StatType.SkillDamage:
                return nemoStatData.skillDamage[0];
            case StatType.Speed:
                return nemoStatData.speed;
            case StatType.Guard:
                return nemoStatData.guard;
            case StatType.HpDrain:
                return nemoStatData.hpDrain;
            case StatType.HpRegen:
                return nemoStatData.hpRegen;
            case StatType.FinalHp:
                return nemoStatData.hp;
            case StatType.FinalDamage:
                return nemoStatData.damage;
        }
        return 0;
    }
    public static void Reset(int pos)
    {
        nemoStatData = GetNull();
        OnChange.OnNext(nemoStatData);
    }
    public static void ResetAll()
    {
        nemoStatData = GetNull();
        OnChange.OnNext(nemoStatData);
    }
}
public class StageSpecialStat
{
    public static float auraDamage = 1;
    public static float starDamage = 1;
    public static int starCount = 0;
    public static bool isStar = true;
    public static float goldMultiplier = 1;
    public static int eventPatienceCount = 2;
    public static int goldCount = 0;
    public static int adsCount = 0;
    public static int statMaxPlus = 0;
    public static float enchantPercent = 15;
    public static void Init()
    {
        auraDamage = 1;
        starDamage = 1;
        starCount = 0;
        goldMultiplier = 1;
        isStar = true;
        eventPatienceCount = 2;
        goldCount = 0;
        adsCount = 0;
        statMaxPlus = 0;
        enchantPercent = 15;
    }

    public static string GetSpecialStatString()
    {
        return $"auraDamage:{auraDamage},starDamage:{starDamage},starCount:{starCount},isStar:{isStar},goldMultiplier:{goldMultiplier},eventPatienceCount:{eventPatienceCount},goldCount:{goldCount},adsCount:{adsCount},statMaxPlus:{statMaxPlus},enchantPercent:{enchantPercent}";
    }
    public static void SetSpecialStatFromString(string statString)
    {
        var pairs = statString.Split(',');
        foreach (var pair in pairs)
        {
            var keyValue = pair.Split(':');
            if (keyValue.Length != 2) continue;

            string key = keyValue[0];
            string value = keyValue[1];

            switch (key)
            {
                case "auraDamage":
                    auraDamage = float.Parse(value);
                    break;
                case "starDamage":
                    starDamage = float.Parse(value);
                    break;
                case "starCount":
                    starCount = int.Parse(value);
                    break;
                case "isStar":
                    isStar = bool.Parse(value);
                    break;
                case "goldMultiplier":
                    goldMultiplier = float.Parse(value);
                    break;
                case "eventPatienceCount":
                    eventPatienceCount = int.Parse(value);
                    break;
                case "goldCount":
                    goldCount = int.Parse(value);
                    break;
                case "adsCount":
                    adsCount = int.Parse(value);
                    break;
                case "statMaxPlus":
                    statMaxPlus = int.Parse(value);
                    break;
                case "enchantPercent":
                    enchantPercent = float.Parse(value);
                    break;
            }
        }
    }

}