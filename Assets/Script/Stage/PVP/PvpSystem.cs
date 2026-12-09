
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject.SpaceFighter;
using System.Linq;
using UnityEngine.UI;
using Zenject;
using System;



public class PvpSystem : MonoBehaviour, Iinit
{
    public static PvpDeck PVP_DECK = null;
    [SerializeField] private StageFlowController stageFlowController;
    [SerializeField] private float ratio = 5;
    [SerializeField] private Transform centerPos;





    [SerializeField] private CameraFocus cameraFocus;
    [SerializeField] private NamoDeckCreate namoDeckCreate;
    [Inject] private StageEnemySpawner enemySpawner;


    public StageReload stageReload;




    public void AwakeInit()
    {
        if (NormalStageSystem.STAGE_TYPE != StageType.PVP && NormalStageSystem.STAGE_TYPE != StageType.RANKPVP)
        {
            return;
        }
        NemoStageStatGetter.Init();//스테이지 유닛의 추가 스펙 데이터
        StageFlowController.REWARD_KEY = "null";

        namoDeckCreate.OnAllNamoDie.Subscribe(_ =>
        {
            if (stageFlowController != null)
            {
                stageFlowController.OpenStageFail();
            }
        });
        namoDeckCreate.OnAllBlackNamoDie.Subscribe(_ =>
        {
            if (stageFlowController != null)
            {
                stageFlowController.OpenStageClear();
            }
        });

        namoDeckCreate.Resurrection(UserDeckDB.DeckType.Pvp_Offense, 2, 1);
        namoDeckCreate.ResetPosition();
        namoDeckCreate.DeleteSummonUnit();
        PvpDeck pvpDeck = PVP_DECK;
        NemoAwakening.ClearEnemyMarks();
        for (int i = 0; i < pvpDeck.ids.Length; i++)
        {
            StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
            {
                spawnPreset = -1
            };
            stageActSpawn.enemyId = pvpDeck.ids[i];
            pvpDeck.positions[i] = new Vector2(pvpDeck.positions[i].x, 100 - pvpDeck.positions[i].y);
            Vector2 offsetTrans = (pvpDeck.positions[i] / 100f - new Vector2(0.5f, 0.5f));
            offsetTrans *= ratio;
            offsetTrans += (Vector2)centerPos.transform.position;
            stageActSpawn.spawnPosition = offsetTrans;
            pvpDeck.nemoList[i].nemoStatData.hp = (int)(pvpDeck.nemoList[i].nemoStatData.hp * 2f);
            Namo spawned = namoDeckCreate.Spawn(pvpDeck.ids[i], offsetTrans, pvpDeck.nemoList[i].nemoStatData, NemoStageStatGetter.GetNull(), true, pvpDeck.nemoList[i].skill2Active, pvpDeck.nemoList[i].skill3Active, Team.Black);
            NemoAwakening.MarkEnemy(spawned, pvpDeck.nemoList[i].awakened);
        }
        if (pvpDeck.ids.Length == 0)
        {
            //3초뒤
            Observable.Timer(TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
            {
                stageFlowController.OpenStageClear();
            });
        }
        StartCoroutine(AttackUp());
    }
    IEnumerator AttackUp()
    {
        yield return new WaitForSeconds(10f);
        while (true)
        {
            foreach (var namo in namoDeckCreate.CreateBlackNamoList)
            {
                namo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.05f,
                    layer = StatLayer.FinalMultiply,
                });
            }
            foreach (var namo in namoDeckCreate.CreatedNamoList)
            {
                namo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.05f,
                    layer = StatLayer.FinalMultiply,
                });
            }
            yield return new WaitForSeconds(1f);
        }
    }
}

/*
1001,1004,1017,1018,1027,|(43, 81),(75, 60),(30, 49),(69, 17),(50, 39),|1,11,52,12.12,1.01,1,0,505,0,0,0,0.45,1,0,0,0,0,0,0,1,0,0,|1,11,52,12.12,1.01,1,0,505,0,0,0,0.45,1,0,0,0,0,0,0,1,10,|1,11,52,10.504,1.01,1,0,489.042,0,0,0,1.2,1,0,0,0,0,0,0,1,11|1,11,52,10.0596,1.01,1,0,378.75,0,0,0,1.6,1,0,0,0,0,0,0,1,11|1,11,52,3.9996,1.01,1,0,343.4,0,0,0,1.6,1,0,0,0,0,0,0,1,11|
*/
/*
 deckData += stat.attackSpeed.ToString() + ",";
            deckData += stat.criticalChance.ToString() + ",";
            deckData += stat.criticalDamage.ToString() + ",";
            deckData += stat.damage.ToString() + ",";
            deckData += stat.finalDamage.ToString() + ",";
            deckData += stat.finalHp.ToString() + ",";
            deckData += stat.guard.ToString() + ",";
            deckData += stat.hp.ToString() + ",";
            deckData += stat.hpDrain.ToString() + ",";
            deckData += stat.hpRegen.ToString() + ",";
            deckData += stat.ignoreGuard.ToString() + ",";
            deckData += stat.range.ToString() + ",";
            deckData += stat.size.ToString() + ",";
            deckData += stat.skillCoolTime[0].ToString() + ",";
            deckData += stat.skillCoolTime[1].ToString() + ",";
            deckData += stat.skillCoolTime[2].ToString() + ",";
            deckData += stat.skillDamage[0].ToString() + ",";
            deckData += stat.skillDamage[1].ToString() + ",";
            deckData += stat.skillDamage[2].ToString() + ",";
            deckData += stat.speed.ToString() + ",";
            deckData += userNemoDB.GetNemoGrade(data.Key)>=2 ? "1" : "0" + ",";
            deckData += userNemoDB.GetNemoGrade(data.Key)>=3 ? "1" : "0" + ",";
            */