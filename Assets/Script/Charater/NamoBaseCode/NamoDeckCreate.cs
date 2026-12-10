using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UniRx;
using Zenject;
using System;


public class NamoDeckCreate : MonoBehaviour
{
    [SerializeField] private NamoCreateManager namoCreateManager;
    [SerializeField] private Transform centerPos;
    [SerializeField] private float ratio = 5;

    [Inject] private StageEnemySpawner enemySpawner;

    private Dictionary<Namo, Vector2> namoPosition = new Dictionary<Namo, Vector2>();
    private List<Namo> deckNamoList = new List<Namo>();
    public List<Namo> DeckNamoList { get { return deckNamoList; } }
    private List<Namo> createdNamoList = new List<Namo>();
    public List<Namo> CreatedNamoList { get { return createdNamoList; } }
    private List<Namo> createBlackNamoList = new List<Namo>();
    public List<Namo> CreateBlackNamoList { get { return createBlackNamoList; } }
    private Dictionary<Namo, int> namoKeyDic = new Dictionary<Namo, int>();
    public Dictionary<Namo, int> NamoKeyDic { get { return namoKeyDic; } }
    public Subject<Unit> OnNamoDeckCreate = new Subject<Unit>();
    public Subject<Unit> OnNamoDeckAllCreate = new Subject<Unit>();
    public Subject<Unit> OnNamoDeckAllCreateLowAfter = new Subject<Unit>();
    public Subject<Unit> OnNamoDeckAllCreateAfter = new Subject<Unit>();
    public Subject<Unit> OnAllNamoDie = new Subject<Unit>();
    public Subject<Unit> OnAllBlackNamoDie = new Subject<Unit>();
    public Subject<Unit> OnEndSpawn = new Subject<Unit>();
    public Subject<Unit> OnNamoDie = new Subject<Unit>();
    private List<Namo> dieReadyNamoList = new List<Namo>();
    public List<Namo> DieReadyNamoList { get { return dieReadyNamoList; } }
    private List<Namo> dieReadyBlackNamoList = new List<Namo>();
    public List<Namo> DieReadyBlackNamoList { get { return dieReadyBlackNamoList; } }

    [SerializeField] private bool isPvp = false;

    [Header("TEST MODE")]
    [SerializeField] private bool isTestMode = false;

    private bool allDieNamoOn = true;

    public int GetNemoCount()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType());
        int count = deckData.nemoPosition.Count;
        return count;
    }
    public void Start()
    {
        if (isTestMode)
        {
            return;
        }

        if (isPvp)
        {
            SpawnDeck(UserDeckDB.DeckType.Pvp_Offense, 1f, 1f);
        }
        else
        {
            //SpawnDeck();
        }
    }
    public Namo Spawn(string id, Vector3 pos, NemoInfoDatabase.NemoStatData stat, NemoInfoDatabase.NemoStatData addStat, bool is1SkillOn, bool is2SkillOn, bool is3SkillOn, Team team = Team.White)
    {
        string nemoKey = id;
        Vector2 offsetTrans = pos;
        Namo namo;
        if (team == Team.White)
        {
            namo = namoCreateManager.CreateWhite(offsetTrans, nemoKey);
        }
        else
        {
            namo = namoCreateManager.CreateBlack(offsetTrans, nemoKey);
        }
        namo.SetStatData(stat, addStat,-1, is1SkillOn, is2SkillOn, is3SkillOn);

        if (team == Team.White)
        {
            createdNamoList.Add(namo);
            AddDieEvent(namo);
        }
        else
        {
            createBlackNamoList.Add(namo);
            AddBlackDieEvent(namo);
        }
        return namo;
    }

    public Namo Spawn(int id, Vector3 pos, NemoInfoDatabase.NemoStatData stat, NemoInfoDatabase.NemoStatData addStat, bool is1SkillOn, bool is2SkillOn, bool is3SkillOn, Team team = Team.White)
    {
        string nemoKey = "Nemo/" + id;
        Namo namo = Spawn(nemoKey, pos, stat, addStat, is1SkillOn, is2SkillOn, is3SkillOn, team);
        return namo;
    }

    public void DeleteSummonUnit()
    {
        /*
        Transform t = centerPos.parent;
        for(int i = 0; i < t.childCount; ++i)
        {
            if(t.GetChild(i).gameObject.activeSelf)
            {
                if (!namoPosition.ContainsKey(t.GetChild(i).GetComponent<Namo>()) && !(t.GetChild(i).name == "Namo_WoodFairy(Clone)"))
                {
                    t.GetChild(i).gameObject.SetActive(false);
                }
            }
        }*/
    }
    public void ClearNamo()
    {
        foreach (Namo namo in createdNamoList)
        {
            namo.gameObject.SetActive(false);
        }
        foreach (Namo namo in createBlackNamoList)
        {
            namo.gameObject.SetActive(false);
        }
        createdNamoList.Clear();
        dieReadyNamoList.Clear();
        namoPosition.Clear();
        deckNamoList.Clear();
        createBlackNamoList.Clear();
        dieReadyBlackNamoList.Clear();
        namoKeyDic.Clear();
        OnNamoDeckCreate.OnNext(Unit.Default);
        OnEndSpawn.OnNext(Unit.Default);
    }

    public void SpawnDeck(UserDeckDB.DeckType deckType, float hpFactor, float attFactor)
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(deckType);
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        int[] keys = SteamCampaign.FilterDeck(deckType, deckData); // 스팀 캠페인 판: 해금 · 덱 칸

        for (int i = 0; i < keys.Length; ++i)
        {
            if (keys[i] == 0)
            {
                continue;
            }
            string nemoKey = "Nemo/" + keys[i];
            Vector2 offsetTrans = ((Vector2)deckData.nemoPosition[keys[i]]) / 100f - new Vector2(0.5f, 0.5f);
            offsetTrans *= ratio;
            offsetTrans += (Vector2)centerPos.transform.position;
            Namo namo = namoCreateManager.CreateWhite(offsetTrans, nemoKey);

            NemoInfoDatabase.NemoStatData stat = NemoStatGetter.GetNemoStatData(keys[i]);
            /*if (NormalStageSystem.GetStageWorld() == 1000 && NormalStageSystem.STAGE_TYPE == StageType.STAGE)//어나더월드 끝나고 반드시 삭제 필요 TODO
            {
                Debug.Log("AnotherWorldEventSystem");
                stat = AnotherWorldEventSystem.Instance.GetNemoStat(keys[i]);
                Debug.Log("attack : " + stat.damage + " hp : " + stat.hp);
            }*/
            stat.hp = (int)(stat.hp * hpFactor);
            stat.damage = (int)(stat.damage * attFactor);
            namo.SetStatData(stat, NemoStageStatGetter.nemoStatData, i,onSkill1: true,
            userNemoDB.GetNemoGrade(keys[i]) >= 2,
            userNemoDB.GetNemoGrade(keys[i]) >= 3,
            id: i);
            foreach(var modifier in NemoStageStatGetter.GetUnitStatModifiers(i))
            {
                namo.StatAdd(modifier);
            }

            foreach (var statType in Enum.GetValues(typeof(NamoStat.StatType)))
            {
                if(NemoOtherStat.isUseStat((NamoStat.StatType)statType))
                {
                    namo.StatAdd(new modifierStat()
                    {
                        statType = (NamoStat.StatType)statType,
                        type = NamoStat.ModifierType.Additive,
                        value = NemoOtherStat.GetStat(i, (NamoStat.StatType)statType),
                        layer = StatLayer.Additive,
                    });
                }
            }

            AddDieEvent(namo);

            createdNamoList.Add(namo);
            deckNamoList.Add(namo);
            namoPosition.Add(namo, offsetTrans);
            namoKeyDic.Add(namo, keys[i]);
        }
        if (NormalStageSystem.GetStageWorld() == 1100)//길드레이드
        {
            foreach (var guildNemo in GuildRade.GuildRadeNemo)
            {
                string nemoKey = "Nemo/" + guildNemo.id;
                Vector2 offsetTrans = Vector2.up + (Vector2)centerPos.transform.position;
                Namo namo = namoCreateManager.CreateWhite(offsetTrans, nemoKey);
                namo.SetStatData(guildNemo.stat, NemoStageStatGetter.GetNull(),-1, onSkill1: true,
                true,
                true,
                id: 999);
                // namo.SetHp()
                AddDieEvent(namo);

                createdNamoList.Add(namo);
                //deckNamoList.Add(namo);
                namoPosition.Add(namo, offsetTrans);
            }
        }

        OnNamoDeckCreate.OnNext(Unit.Default);
        OnNamoDeckAllCreate.OnNext(Unit.Default);
        OnNamoDeckAllCreateLowAfter.OnNext(Unit.Default);
        OnNamoDeckAllCreateAfter.OnNext(Unit.Default);
    }
    public void SetNotLose()
    {
        allDieNamoOn = false;
    }
    public void Resurrection(UserDeckDB.DeckType deckType = UserDeckDB.DeckType.none, float hpFactor = 1f, float attFactor = 1f)//모험모드 전용
    {
        allDieNamoOn = false;
        ClearNamo();
        if(deckType == UserDeckDB.DeckType.none)
        {
            UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
            deckType = userDeckDB.GetCurrentStageDeckType();
        }
        SpawnDeck(deckType, hpFactor, attFactor);
        allDieNamoOn = true;
    }


    public void AddDieEvent(Namo createdNamo)
    {
        dieReadyNamoList.Add(createdNamo);
        createdNamo.OnDie.Take(1).Subscribe(nemo =>
        {
            dieReadyNamoList.Remove(createdNamo);
            if (dieReadyNamoList.Count == 0 && allDieNamoOn)
            {
                OnAllNamoDie.OnNext(Unit.Default);
            }
            OnNamoDie.OnNext(Unit.Default);
        });
    }
    public void AddBlackDieEvent(Namo createdNamo)
    {
        dieReadyBlackNamoList.Add(createdNamo);
        createdNamo.OnDie.Take(1).Subscribe(nemo =>
        {
            dieReadyBlackNamoList.Remove(createdNamo);
            if (dieReadyBlackNamoList.Count == 0 && allDieNamoOn)
            {
                OnAllBlackNamoDie.OnNext(Unit.Default);
            }
        });
    }

    public void ResetPosition()
    {
        foreach (KeyValuePair<Namo, Vector2> pair in namoPosition)
        {
            pair.Key.transform.GetComponent<Namo>().SetForceSetPos(pair.Value);
            pair.Key.transform.GetComponent<Namo>().ResetQueueAnimation();
        }
    }

    public void OnOff(bool onoff)
    {
        foreach (KeyValuePair<Namo, Vector2> pair in namoPosition)
        {
            pair.Key.OnOff(onoff);
        }
    }
    public float GetUnitAllDamage()
    {
        float damage = 0;

        for (int i = 0; i < deckNamoList.Count; i++)
        {
            damage += deckNamoList[i].GetAttDamage();
        }
        return damage;
    }
    public float GetMaxUnitDamage()
    {
        float maxDamage = 0;

        for (int i = 0; i < deckNamoList.Count; i++)
        {
            maxDamage = Mathf.Max(maxDamage, deckNamoList[i].GetAttDamage());
        }
        return maxDamage;
    }
    public float GetUnitAllHp()
    {
        float hp = 0;

        for (int i = 0; i < deckNamoList.Count; i++)
        {
            hp += deckNamoList[i].GetHp();
        }
        return hp;
    }
}
