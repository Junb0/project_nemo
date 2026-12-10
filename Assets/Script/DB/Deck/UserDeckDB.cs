using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using CodeStage.AntiCheat.ObscuredTypes;
using System.Linq;

public class UserDeckDB : WritableDatabase
{
    [System.Serializable]
    public enum DeckType
    {
        none = 0,
        Stage_1 = 1,
        Stage_2 = 2,
        Stage_3 = 3,
        Stage_4 = 4,
        Stage_5 = 5,
        Dungeon_1 = 6,
        Dungeon_2 = 7,
        Dungeon_3 = 8,
        Pvp_Defense = 9,
        Pvp_Offense = 10,
    }

    [System.Serializable]
    public class DeckData
    {
        public static ObscuredInt MAX_NEMO_COUNT = 5;
        public Dictionary<int, Vector2Int> nemoPosition = new Dictionary<int, Vector2Int>();

        public DeckData(Dictionary<int, Vector2> nemoPosition)
        {
            this.nemoPosition = new Dictionary<int, Vector2Int>();
            foreach (KeyValuePair<int, Vector2> pair in nemoPosition)
            {
                this.nemoPosition.Add(pair.Key, new Vector2Int((int)(pair.Value.x * 100), (int)(pair.Value.y * 100)));
            }
        }

        public DeckData()
        {
            this.nemoPosition = new Dictionary<int, Vector2Int>();
        }
        public DeckData(Dictionary<int, Vector2Int> nemoPosition)
        {
            this.nemoPosition = new Dictionary<int, Vector2Int>();
            foreach (KeyValuePair<int, Vector2Int> pair in nemoPosition)
            {
                this.nemoPosition.Add(pair.Key, pair.Value);
            }
        }
        
        public void AddNemo(int id, Vector2 position)
        {
            if (MAX_NEMO_COUNT <= nemoPosition.Count)
            {
                return;
            }

            position *= 100f;
            position = CheckNemoPos(position);

            Vector2Int positionInt = new Vector2Int((int)(position.x), (int)(position.y));
            nemoPosition.Add(id, positionInt);
        }

        public Vector2 CheckNemoPos(Vector2 vec)
        {
            for (int j = 0; j < 10; j++)
            {
                bool check = false;
                foreach (Vector2 i in nemoPosition.Values)
                {
                    if (Vector2.Distance(i, vec) < 5f)
                    {
                        check = true;
                    }
                }
                if (check)
                {
                    if (j == 0 | j == 2)
                        vec.x += 6f;
                    else vec.x += 7f;
                }
                else break;
            }
            return vec;
        }
        public void RemoveNemo(int id)
        {
            if (nemoPosition.ContainsKey(id))
            {
                nemoPosition.Remove(id);
            }
        }
    }
    
    [System.Serializable]
    public class SaveData
    {
        public Dictionary<DeckType, DeckData> deckDataDictionary = new Dictionary<DeckType, DeckData>();
    }
    private SaveData saveData;

    public static string CURRENT_STAGE_DECK_TYPE_KEY = "CURRENT_STAGE_DECK_TYPE";
    public Subject<(DeckType, int id)> OnDeckDataChange = new Subject<(DeckType, int id)>();
    public Subject<(DeckType, int id)> OnAddDeckData = new Subject<(DeckType, int id)>();
    public Subject<(DeckType, int id)> OnRemoveDeckData = new Subject<(DeckType, int id)>();
    public Subject<(DeckType, int id)> OnMoveDeckNemo = new Subject<(DeckType, int id)>();

    public UserDeckDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("UserDeckDB");
        if (saveData.deckDataDictionary.Count == 0)
        {
            //saveData = new SaveData();
            for (DeckType i = DeckType.Stage_1; i <= DeckType.Pvp_Offense; i++)
            {
                DeckData deckData = new DeckData();
                deckData.AddNemo(1001, new Vector2(0.3f, 0.8f));
                deckData.AddNemo(1002, new Vector2(0.5f, 0.5f));
                deckData.AddNemo(1008, new Vector2(0.7f, 0.8f));
                deckData.AddNemo(1024, new Vector2(0.3f, 0.6f));
                deckData.AddNemo(1025, new Vector2(0.7f, 0.6f));
                saveData.deckDataDictionary.Add(i, deckData);
            }
            SaveDataManager.Instance.Save();
        }
    }

    public override void Save()
    {

    }

    public override void Load()
    {
    }

    public void SaveDeckData(DeckType deckType)
    {
    }

    public DeckType GetHighestBattlePointDeckType()
    {
        int highestBattlePoint = 0;
        DeckType index = DeckType.Stage_1;
        for (int i = (int)DeckType.Stage_5; i >= (int)DeckType.Stage_1; i--)
        {
            int tempPoint = 0;
            foreach (var j in saveData.deckDataDictionary[(DeckType)i].nemoPosition)
            {
                tempPoint += NemoStatGetter.GetTotalPower(j.Key);
            }
            if (highestBattlePoint < tempPoint)
            {
                highestBattlePoint = tempPoint;
                index = (DeckType)i;
            }
        }
        return index;
    }

    public void AddNemo(DeckType deck, int id)
    {
        DeckData deckData = saveData.deckDataDictionary[deck];

        if (deckData.nemoPosition == null)
        {
            deckData.nemoPosition = new Dictionary<int, Vector2Int>();
        }

        if (deckData.nemoPosition.Keys != null)
        {
            foreach (int key in deckData.nemoPosition.Keys)
            {
                if (key == id)
                {
                    Debug.Log("Remove DECK: " + id);
                    deckData.RemoveNemo(id);
                    OnDeckDataChange.OnNext((deck, id));
                    OnRemoveDeckData.OnNext((deck, id));
                    return;
                }
            }
        }

        Debug.Log("ADD DECK: " + id);
        deckData.AddNemo(id, new Vector2(0.5f, 0.5f));
        OnDeckDataChange.OnNext((deck, id));
        OnAddDeckData.OnNext((deck, id));
        SaveDataManager.Instance.Save();
    }

    public void ChangeNemo(DeckType deck, int[] newNemoIds)
    {
        DeckData deckData = saveData.deckDataDictionary[deck];
        Vector2Int[] oldPositions = deckData.nemoPosition.Values.ToArray();
        deckData.nemoPosition.Clear();

        for (int i = 0; i < newNemoIds.Length; i++)
        {
            int nemoId = newNemoIds[i];
            if (nemoId == 0)
                continue;

            if (oldPositions.Length > i)
            {
                deckData.nemoPosition.Add(nemoId, oldPositions[i]);
            }
            else
            {
                deckData.AddNemo(nemoId, new Vector2(0.5f, 0.5f));
            }

        }
        if(newNemoIds.Length > 0)
            OnDeckDataChange.OnNext((deck, newNemoIds[0]));
    }

    public void SetNemoPosition(DeckType deck, int id, Vector2 position)
    {
        Vector2Int positionInt = new Vector2Int((int)(position.x * 100), (int)(position.y * 100));
        saveData.deckDataDictionary[deck].nemoPosition[id] = positionInt;
        // OnDeckDataChange.OnNext((deck, id));
        OnMoveDeckNemo.OnNext((deck, id));
    }

    public DeckData GetDeckData(DeckType deck)
    {
        return saveData.deckDataDictionary[deck];
    }

    public void RemoveNemo(DeckType deck, int id)
    {
        saveData.deckDataDictionary[deck].RemoveNemo(id);
        OnDeckDataChange.OnNext((deck, id));
        OnRemoveDeckData.OnNext((deck, id));
        SaveDataManager.Instance.Save();
    }

    public bool IsInDeck(DeckType deck, int id)
    {
        return saveData.deckDataDictionary[deck].nemoPosition.ContainsKey(id);
    }

    public DeckType GetCurrentStageDeckType()
    {
        return (DeckType)PlayerPrefs.GetInt(CURRENT_STAGE_DECK_TYPE_KEY, (int)DeckType.Stage_1);
    }

    public void SetCurrentStageDeckType(DeckType deckType)
    {
        PlayerPrefs.SetInt(CURRENT_STAGE_DECK_TYPE_KEY, (int)deckType);

        UserEquipmentDB equipmentPresetDB = DatabaseCenter.Get<UserEquipmentDB>();
        equipmentPresetDB.SetPreset(deckType.ToString());
    }
    
    public int GetDeckPower(DeckType deckType)
    {
        int power = 0;
        foreach (var nemo in saveData.deckDataDictionary[deckType].nemoPosition)
        {
            power += NemoStatGetter.GetTotalPower(nemo.Key);
        }
        return power;
    }

    public void ApplyAutoDeck(DeckType deckType)
    {
        DeckData deckData = saveData.deckDataDictionary[deckType];
        deckData.nemoPosition.Clear();

        List<int> ownedNemos = DatabaseCenter.Get<UserNemoDB>().GetHasNemoIds().ToList();
        ownedNemos.Sort((a, b) => NemoStatGetter.GetTotalPower(b).CompareTo(NemoStatGetter.GetTotalPower(a)));
        PlaceDeck(deckType, deckData, ownedNemos);
    }

    /// <summary>정한 유닛들로 덱을 놓는다(앞줄 근접 · 탱커, 뒷줄 나머지). 스팀 로비 덱 편성이 쓴다.</summary>
    public void ApplyDeck(DeckType deckType, List<int> nemos)
    {
        DeckData deckData = saveData.deckDataDictionary[deckType];
        deckData.nemoPosition.Clear();
        PlaceDeck(deckType, deckData, nemos);
    }

    /// <summary>정한 유닛 · 자리로 덱을 놓는다(스팀 로비 드래그 배치).</summary>
    public void ApplyDeck(DeckType deckType, Dictionary<int, Vector2Int> positions)
    {
        DeckData deckData = saveData.deckDataDictionary[deckType];
        deckData.nemoPosition.Clear();
        foreach (var p in positions) deckData.nemoPosition.Add(p.Key, p.Value);
        OnDeckDataChange.OnNext((deckType, 0));
        SaveDataManager.Instance.Save();
    }

    private void PlaceDeck(DeckType deckType, DeckData deckData, List<int> ownedNemos)
    {

        NemoTypeInfoDatabase nemoTypeInfoDB = DatabaseCenter.Get<NemoTypeInfoDatabase>();

        int frontStack = 0;
        int backStack = 0;

        int frontCount = 0;
        int backCount = 0;
        for (int i = 0; i < DeckData.MAX_NEMO_COUNT && i < ownedNemos.Count; i++)
        {
            NemoTypeInfoDatabase.NemoTypeInfo nemoTypeInfo = nemoTypeInfoDB.GetNemoTypeInfo(ownedNemos[i]);
            if(nemoTypeInfo.roleType == NemoTypeInfoDatabase.NemoType.Melee || nemoTypeInfo.roleType == NemoTypeInfoDatabase.NemoType.Tank)
            {
                frontCount++;
            }
            else
            {
                backCount++;
            }
        }

        for (int i = 0; i < DeckData.MAX_NEMO_COUNT && i < ownedNemos.Count; i++)
        {
            float y = 0.5f;
            float x = 0.1f;

            int fIndex = 5 - frontCount;
            int bIndex = 5 - backCount;
            NemoTypeInfoDatabase.NemoTypeInfo nemoTypeInfo = nemoTypeInfoDB.GetNemoTypeInfo(ownedNemos[i]);
            if(nemoTypeInfo.roleType == NemoTypeInfoDatabase.NemoType.Melee || nemoTypeInfo.roleType == NemoTypeInfoDatabase.NemoType.Tank)
            {
                y = 0.8f;
                x += 0.2f * (frontStack + fIndex);
                frontStack++;
            }
            else
            {
                y = 0.2f;
                x += 0.2f * (backStack + bIndex);
                backStack++;
            }
            deckData.AddNemo(ownedNemos[i], new Vector2(x, y));
        }

        if (ownedNemos.Count > 0)
            OnDeckDataChange.OnNext((deckType, ownedNemos[0]));
    }
}
