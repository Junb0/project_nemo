using Unity.Mathematics;
using UnityEngine;

//체력돼지 벽소환 + 보스 못움직임
public class TowerStageWall : TowerStage
{
    public override void Init(TowerStageData data)
    {
        data.bossNamo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.MoveSpeed,
            type = NamoStat.ModifierType.Override,
            value = 0f,
            layer = StatLayer.Base,
        });
        // TowerStage5 초기화 로직 작성
        for (int i = 0; i < 20; i++)
        {
            NemoInfoDatabase.NemoStatData s = data.bossNamo.statData;
            s.hp = 10000000;
            s.size = 1;
            Namo namo = StageBinder.namoDeckCreate.Spawn("Nemo/Wall", Vector3.up + Vector3.right * (i * 0.32f - 3.2f), s, data.bossNamo.plusStatData, false, false, false, data.bossNamo.GetMyTeam());
            namo.GetComponent<NamoWall>().SetLife(1000000);
            namo.transform.rotation = quaternion.identity;
        }
    }
}