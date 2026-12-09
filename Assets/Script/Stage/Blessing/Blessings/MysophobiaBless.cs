using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class MysophobiaBless : StageBlessing // 결벽증
{
    public MysophobiaBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        for (int i = 0; i < NemoStageStatGetter.GetNemoCount(); i++)
        {
            int index = i;
            NemoStageStatGetter.OnChangeArtifactList[index].Subscribe(list =>
            {
                Stat(list, index);
            });
            Stat(NemoStageStatGetter.GetArtifactList(index), index);
        }
    }
    public void Stat(List<ArtifactIngameData> list, int index)
        {
            bool hasDuplicate = false;
        //리스트의 마지막 값이 중복되는지 확인
        for (int i = 0; i < list.Count - 1; i++)
        {
            if (list[i].id == list[list.Count - 1].id)
            {
                hasDuplicate = true;
                break;
            }
        }
            if (hasDuplicate)
            {
                Debug.Log("동일 아티팩트 보유시");
                NemoStageStatGetter.AddStat(StatType.CriticalDamage, 80f);
            }
        }
}
