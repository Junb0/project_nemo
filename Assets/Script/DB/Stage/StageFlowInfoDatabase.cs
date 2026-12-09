using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageFlowInfoDatabase : Database
{
    public enum StageCommandType
    {
        Wait,
        Message,
        Spawn,
        SetMaxWave,
        AddWave,
        StageEnd,
        ResetPosition,
        OnOff,
    }

    public enum WaitType
    {
        Time,
        AllEnemyDie
    }

    public interface IStageAct
    {

    }

    public struct WaveAdd : IStageAct
    {

    }

    public struct SetMaxWave : IStageAct
    {
        public int wave;
    }

    public struct ResetPosition : IStageAct
    {

    }


    public struct StageActWait : IStageAct
    {
        public float waitTime;
        public WaitType waitType;
    }

    public struct StageActMessage : IStageAct
    {
        public string message;
    }

    public struct StageActSpawn : IStageAct
    {
        public int enemyId;
        public Vector2 spawnPosition;
        public int spawnPreset;
        public int gold;
    }

    public struct StageActOnOff : IStageAct
    {
        public bool onOff;
    }

    public struct StageFlowElement
    {
        public StageCommandType stageCommandType;
        public IStageAct stageAct;
    }

    public StageFlowInfoDatabase()
    {
        LoadPositionPreset();
        LoadEnemyPreset();
    }

    public struct EnemyPreset
    {
        public int id;
        public int baseId;
        public string name;
        public NemoInfoDatabase.NemoStatData nemoStatData;
        public bool isUseSkill1;
        public bool isUseSkill2;
        public bool isUseSkill3;
    }

    public static Dictionary<int, Vector2> POSITION_PRESET;
    public static Dictionary<int, EnemyPreset> ENEMY_PRESET;

    public void LoadEnemyPreset()
    {
        var table = ReadResource("Table/enemy_preset");
        ENEMY_PRESET = new Dictionary<int, EnemyPreset>();

        for(int i = 0; i < table.Count; ++i)
        {
            EnemyPreset enemyPreset = new EnemyPreset();
            enemyPreset.nemoStatData = new NemoInfoDatabase.NemoStatData();

            enemyPreset.id = GetInt(table[i], "id");
            enemyPreset.baseId = GetInt(table[i], "base_unit");
            enemyPreset.name = GetString(table[i], "name");
            enemyPreset.isUseSkill1 = GetString(table[i], "is_use_kill1") == "TRUE";
            enemyPreset.isUseSkill2 = GetString(table[i], "is_use_kill2") == "TRUE";
            enemyPreset.isUseSkill3 = GetString(table[i], "is_use_kill3") == "TRUE";
            enemyPreset.nemoStatData.hp = GetFloat(table[i], "unit_base_HP");
            enemyPreset.nemoStatData.damage = GetFloat(table[i], "unit_base_ATTP");
            enemyPreset.nemoStatData.attackSpeed = GetFloat(table[i], "unit_base_ATTS");
            enemyPreset.nemoStatData.speed = GetFloat(table[i], "unit_base_SPEED");
            enemyPreset.nemoStatData.range = GetFloat(table[i], "unit_base_RANGE");
            enemyPreset.nemoStatData.size = GetFloat(table[i], "unit_base_SIZE");
            enemyPreset.nemoStatData.guard = 0;
            enemyPreset.nemoStatData.ignoreGuard = 0;
            enemyPreset.nemoStatData.criticalChance = 0;
            enemyPreset.nemoStatData.criticalDamage = 1;
            enemyPreset.nemoStatData.finalDamage = 1;

            ENEMY_PRESET.Add(enemyPreset.id, enemyPreset);
        }
    }

    public void LoadPositionPreset()
    {
        var table = ReadResource("Table/stage_position_preset");
        POSITION_PRESET = new Dictionary<int, Vector2>();

        for(int i = 0; i < table.Count; ++i)
        {
            int id = GetInt(table[i], "id");
            float x = GetFloat(table[i], "x");
            float y = GetFloat(table[i], "y");

            POSITION_PRESET.Add(id, new Vector2(x, y));
        }
    }

    public StageActWait GetStageActWait(string line)
    {
        //Wait 1;
        //Wait AllEnemyDie;
        StageActWait stageActWait = new StageActWait();
        string[] commds = line.Split(' ');
        WaitType waitType = WaitType.Time;
        if (int.TryParse(commds[1], out int waitTime))
        {
            stageActWait.waitTime = waitTime;
            stageActWait.waitType = WaitType.Time;
        }
        else
        {
            if (System.Enum.TryParse(typeof(WaitType), commds[1], false, out object returnType))
            {
                waitType = (WaitType)returnType;
                stageActWait.waitType = waitType;
            }
        }

        return stageActWait;
    }

    public StageActOnOff GetUnitOnOff(string line)
    {
        //OnOff on;
        //OnOff off;
        StageActOnOff stageActOnOff = new StageActOnOff();
        string[] commds = line.Split(' ');
        if (commds[1] == "on")
        {
            stageActOnOff.onOff = true;
        }
        else
        {
            stageActOnOff.onOff = false;
        }

        return stageActOnOff;
    }

    public SetMaxWave GetSetMaxWave(string line)
    {
        SetMaxWave setMaxWave = new SetMaxWave();
        string wave = line.Replace("SetMaxWave ", "");
        setMaxWave.wave = int.Parse(wave);

        return setMaxWave;
    }

    public StageActMessage GetStageActMessage(string line)
    {
        //Message "<color = red>반가워</color>";
        StageActMessage stageActMessage = new StageActMessage();
        string message = line.Replace("Message ", "");
        stageActMessage.message = message;

        return stageActMessage;
    }

    public StageActSpawn GetStageActSpawn(string line)
    {
        //Spawn EID:1/POS:100,200;
        //Spawn EID:2/POS:1;
    
        StageActSpawn stageActSpawn = new StageActSpawn();
        string[] commds = line.Split(' ');
        string[] spawnCommds = commds[1].Split('/');
        string[] eidCommds = spawnCommds[0].Split(':');
        string[] posCommds = spawnCommds[1].Split(':');
        string[] posXYCommds = posCommds[1].Split(',');

        stageActSpawn.enemyId = int.Parse(eidCommds[1]);
        if(posXYCommds.Length >= 2)
        {
            stageActSpawn.spawnPosition = new Vector2(float.Parse(posXYCommds[0]), float.Parse(posXYCommds[1]));
            stageActSpawn.spawnPreset = -1;
        }
        else
        {
            stageActSpawn.spawnPreset = int.Parse(posCommds[1]);
        }
        return stageActSpawn;
    }

    public StageFlowElement[] GetStageFlowElement(string stageName)
    {
        TextAsset textAsset = AddressableLoader.Load<TextAsset>("Stage/stage_set_" + stageName);
    
        string[] lines = textAsset.text.Split(';');
        List<StageFlowElement> stageFlowElements = new List<StageFlowElement>();

        for(int i = 0; i < lines.Length; ++i)
        {
            lines[i] = lines[i].Replace("\n", "");
            string[] commds = lines[i].Split(' ');
            
            if(string.IsNullOrWhiteSpace(commds[0]))
            {
                continue;
            }
            if(commds[0] == "//")
            {
                continue;
            }

            StageFlowElement element = new StageFlowElement();
            Debug.Log("LOAD: " + i.ToString() +"  /  " + commds[0]);

            object parse;
            StageCommandType stageCommandType = StageCommandType.Wait;
            if(System.Enum.TryParse(typeof(StageCommandType), commds[0], false, out parse))
            {
                stageCommandType = (StageCommandType)parse;
            }
            else
            {
                continue;
            }

            element.stageCommandType = stageCommandType;

            switch(element.stageCommandType)
            {
                case StageCommandType.Wait:
                    element.stageAct = GetStageActWait(lines[i]);
                    break;
                case StageCommandType.Message:
                    element.stageAct = GetStageActMessage(lines[i]);
                    break;
                case StageCommandType.Spawn:
                    element.stageAct = GetStageActSpawn(lines[i]);
                    break;
                case StageCommandType.SetMaxWave:
                    element.stageAct = GetSetMaxWave(lines[i]);
                    break;
                case StageCommandType.OnOff:
                    element.stageAct = GetUnitOnOff(lines[i]);
                    break;
            }

            stageFlowElements.Add(element);
        }
        return stageFlowElements.ToArray();
    }
}
