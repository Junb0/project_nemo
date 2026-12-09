using System.Collections.Generic;
using UnityEngine;
using Zenject;

public struct TowerStageData
{
    public Namo bossNamo;
    public StageEnemySpawner stageEnemySpawner;
}
public class TowerStageFactory : MonoBehaviour
{

    public static TowerStage CreateTowerStage(int floor, TowerStageData data)
    {
        TowerStage towerStage = null;
        switch (floor)
        {
            case 5:
                towerStage = new TowerStageWall();
                break;
            case 7:
                towerStage = new TowerStageSlime();
                break;
            case 10:
                towerStage = new TowerStageStartGuard();
                break;
            case 12:
                towerStage = new TowerStageArrow();
                break;
            case 14:
                towerStage = new TowerStageStartCriticalGuard();
                break;
            case 16:
                towerStage = new TowerStageStartDisGuard();
                break;
            case 18:
                towerStage = new TowerStageStartCountGuard();
                break;
            //case 20:
            //    towerStage = new TowerStageStartCountUpGuard();
            //    break;
            case 22:
                towerStage = new TowerStageGuanyu();
                break;
            case 25:
                towerStage = new TowerStageTwoBoss();
                break;
            case 27:
                towerStage = new TowerStageBossDebuf();
                break;
            case 30:
                towerStage = new TowerStageTwoBoss();
                break;
            case 32:
                towerStage = new TowerStageArrow();
                break;
            case 35:
                towerStage = new TowerStageStartDisGuard();
                break;
            case 39:
                towerStage = new TowerStageSlime();
                break;
            case 43:
                towerStage = new TowerStageTwoBoss();
                break;
            case 46:
                towerStage = new TowerStageStartCriticalGuard();
                break;
            case 49:
                towerStage = new TowerStageStartDisGuard();
                break;
            case 52:
                towerStage = new TowerStageStartCountGuard();
                break;
            case 56:
                towerStage = new TowerStageStartCountGuard();
                break;
            case 62:
                towerStage = new TowerStageStartCriticalGuard();
                break;
            default:
                Debug.LogError("해당 층에 대한 TowerStage가 없습니다: " + floor);
                break;
        }

        towerStage?.Init(data);
        return towerStage;
    }
}