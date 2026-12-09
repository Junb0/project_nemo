using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

//슬라임 15초마다 소환 10초후 제거 및 힐
public class TowerStageSlime : TowerStage
{
    TowerStageData data;
    public override void Init(TowerStageData data)
    {
        this.data = data;
        StageBinder.normalStageSystem.StartCoroutine(SpawnSlime());
    }
    IEnumerator SpawnSlime()
    {
        while (true)
        {
            if (data.bossNamo == null || !data.bossNamo.gameObject.activeSelf) yield break;
            yield return new WaitForSeconds(5f);
            NemoInfoDatabase.NemoStatData s = data.bossNamo.statData;
            s.hp /= 10;
            s.damage /= 10;
            s.size = 1;
            List<Namo> summonList = new List<Namo>();
            for (int i = 0; i < 15; i++)
            {
                Namo namo = StageBinder.namoDeckCreate.Spawn("Nemo/1008", data.bossNamo.transform.position, s, data.bossNamo.plusStatData, false, false, false, data.bossNamo.GetMyTeam());
                namo.transform.rotation = quaternion.identity;
                summonList.Add(namo);
            }
            yield return new WaitForSeconds(10f);
            foreach (Namo n in summonList)
            {
                if (n != null && n.gameObject.activeSelf)
                {
                    data.bossNamo.GetHeal(data.bossNamo.GetHpm() / 20);
                    n.SetDie();
                }
            }
        }
    }
}