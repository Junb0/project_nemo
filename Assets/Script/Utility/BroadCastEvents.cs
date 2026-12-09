using System.Collections.Generic;
using UnityEngine;

namespace FlowDot.Events
{
    public struct QuestAction
    {
        public enum CountingSetting
        {
            Add,
            Set
        }
        public MainQuestInfoDatabase.MainQuestGoalType goalType;
        public int count;
        public CountingSetting countingSetting;
        
        public QuestAction(MainQuestInfoDatabase.MainQuestGoalType goalType, int count, CountingSetting countingSetting = CountingSetting.Add)
        {
            this.goalType = goalType;
            this.count = count;
            this.countingSetting = countingSetting;
        }
    }

    public struct OnGachaSceneEnd
    {
        public int[] result;
        public OnGachaSceneEnd(int[] result)
        {
            this.result = result;
        }
    }

    public struct StageClear 
    {
        public int world;
        public int stage;

        public StageClear(int world, int stage)
        {
            this.world = world;
            this.stage = stage;
        }
    }
   
    public struct PlayFX
    {
        public int effectId;
        public Vector3 position;
        public Transform parent;
        public bool includeSFX;

        public PlayFX(int id, Vector3 position, Transform parent = null)
        {
            this.effectId = id;
            this.position = position;
            this.parent = parent;
            this.includeSFX = true;
        }
        
        public PlayFX(int id, bool includeSfx, Vector3 position, Transform parent = null)
        {
            this.effectId = id;
            this.position = position;
            this.parent = parent;
            this.includeSFX = includeSfx;
        }
    }

    public struct PlaySFX
    {
        public int sfxId;
        public Vector3 position;
        public Transform parent;
        
        public PlaySFX(int id, Vector3 position, Transform parent = null)
        {
            this.sfxId = id;
            this.position = position;
            this.parent = parent;
        }

        public PlaySFX(List<int> ids, Vector3 position, Transform parent = null)
        {
            if (ids.Count > 0) this.sfxId = ids[Random.Range(0, ids.Count)];
            else this.sfxId = -1;
            this.position = position;
            this.parent = parent;
        }
    }
    public struct PlayBGM
    {
        public int bgmId;
        public PlayBGM(int id)
        {
            bgmId = id;
        }
    }

    public struct NemoGacha
    {
        public int count;
    }

    public struct MissionEvent
    {
        public MissionType missionType;
        public int count;
        public int var;

        public MissionEvent(MissionType missionType, int count, int var = 0)
        {
            this.missionType = missionType;
            this.count = count;
            this.var = var;
        }
    }
    
    public struct InterstitialAdStart { }


} 