using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using LitJson;
using System.Linq;
using UniRx;

public class PvpDB
{
    public class PlayerPvpOutputData
    {
        public string userId;
        public int rating;
        public PlayerPvpDeckData playerPvpDeckData;
        public Queue<DefenseRecordData> defenseRecordData;

        public string GetDefenseRecordDataSaveString()
        {
            string saveString = null;
            if(defenseRecordData == null)
            {
                return saveString;
            }
            DefenseRecordData[] defenseRecordDatas = defenseRecordData.ToArray();

            for (int i = 0; i < defenseRecordDatas.Length; i++)
            {
                saveString += defenseRecordDatas[i].ToSaveString() + "$";
            }

            return saveString;
        }
    }

    [System.Serializable]
    public class DefenseRecordData
    {
        public string userId;
        public bool isDefended;

        //0 = nowRevenge, 1 = revenge, 2 = revengeFail
        public int revengeState;

        public void Load(string saveString)
        {
            if (string.IsNullOrEmpty(saveString))
            {
                return;
            }

            string[] saveStrings = saveString.Split('&');

            userId = saveStrings[0];
            isDefended = bool.Parse(saveStrings[1]);
            revengeState = int.Parse(saveStrings[2]);
        }

        public string ToSaveString()
        {
            string saveString = userId + "&" + isDefended + "&" + revengeState;

            return saveString;
        }
    }

    [System.Serializable]
    public class PlayerPvpDeckData
    {
        public Dictionary<int, Vector2> nemoPosition;
        public Dictionary<int, NemoInfoDatabase.NemoStatData> defenseNemoStatData;

        public void Load(string saveString)
        {
            if(nemoPosition == null)
            {
                nemoPosition = new Dictionary<int, Vector2>();
            }

            if(defenseNemoStatData == null)
            {
                defenseNemoStatData = new Dictionary<int, NemoInfoDatabase.NemoStatData>();
            }
            if (string.IsNullOrEmpty(saveString))
            {
                return;
            }

            string[] nemoPositionStrings = saveString.Split('$');
            for (int i = 0; i < nemoPositionStrings.Length; i++)
            {
                string[] nemoPositionString = nemoPositionStrings[i].Split('&');

                int id = 0;
                if (int.TryParse(nemoPositionString[0], out id) == false)
                {
                    continue;
                }
                float x = float.Parse(nemoPositionString[1]) / 100f;
                float y = float.Parse(nemoPositionString[2]) / 100f;
                nemoPosition.Add(id, new Vector2(x, y));
                NemoInfoDatabase.NemoStatData nemoStatData = JsonMapper.ToObject<NemoInfoDatabase.NemoStatData>(nemoPositionString[3]);
                defenseNemoStatData.Add(id, nemoStatData);
            }
        }

        public string ToSaveString()
        {
            string saveString = null;

            int[] keys = nemoPosition.Keys.ToArray();

            if(keys == null)
            {
                return saveString;
            }

            for (int i = 0; i < keys.Length; i++)
            {
                if (keys[i] != 0)
                {
                    saveString += keys[i] + "&" + (int)(nemoPosition[keys[i]].x * 100) + "&" + (int)(nemoPosition[keys[i]].y * 100) + "&" 
                        + JsonMapper.ToJson(defenseNemoStatData[keys[i]]) + "$";
                }
            }    

            return saveString;
        }
    }

    private PlayerPvpOutputData myPvpData;
    public PlayerPvpOutputData MyPvpData
    {
        get
        {
            return myPvpData;
        }
    }

    public readonly Subject<Unit> OnDefenseDeckDataChange = new Subject<Unit>();

    public readonly Subject<Unit> OnMyPvpDataLoad = new Subject<Unit>();
    private bool isMyDataLoaded = false;
    public bool IsMyDataLoaded
    {
        get
        {
            return isMyDataLoaded;
        }
    }

    public PvpDB()
    {
        // LoadMyPvpData();
    }

    public void AddRating(int rating)
    {
        myPvpData.rating += rating;

        if (myPvpData.rating < 0)
        {
            myPvpData.rating = 0;
        }

    }

    public void GetDefenseRecordDatas(System.Action<DefenseRecordData[]> callback)
    {
    }
}
