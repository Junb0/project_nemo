using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class ArtifactReworkBless : StageBlessing//아티팩트 리워크
{
    public ArtifactReworkBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        for(int i=0;i<NemoStageStatGetter.GetNemoCount();i++)
        {
            int index = i;
            NemoStageStatGetter.OnAddArtifact[i].Subscribe(id =>
            {
                ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
                
                foreach(var stat in artifactInfoDB.ArtifactDic[id.id].stat.statDic)
                {
                    if(stat.Key == StatType.Hp || stat.Key == StatType.Damage)
                    {
                        Debug.Log(stat.Key + " " + stat.Value + " " + index);
                        NemoStageStatGetter.AddStat(stat.Key, stat.Value/10f*3f);
                    }
                    
                }
            });
            //기존 이미 착용중인 아티팩트도 적용
            ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
                
            for(int j=0;j<NemoStageStatGetter.GetArtifactList(i).Count;j++)
            {
                int id = NemoStageStatGetter.GetArtifactList(i)[j].id;
                foreach(var stat in artifactInfoDB.ArtifactDic[id].stat.statDic)
                {
                    if(stat.Key == StatType.Hp || stat.Key == StatType.Damage)
                    {
                    Debug.Log(stat.Key + " " + stat.Value + " " + index);
                        NemoStageStatGetter.AddStat(stat.Key, stat.Value/10f*3f);
                    }
                    
                }

            }
        }
    }
}
