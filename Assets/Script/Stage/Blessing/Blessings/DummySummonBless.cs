using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class DummySummonBless : StageBlessing//더미 운용 자격증
{
    public DummySummonBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            NamoDeckCreate namoDeckCreateManager = StageBinder.namoDeckCreate;
            //Nemo/Other/Dummy
                NemoInfoDatabase.NemoStatData stat = namoDeckCreateManager.CreatedNamoList[0].GetStatData();
                foreach(var i in namoDeckCreateManager.CreatedNamoList)
                {
                    stat += i.GetStatData();
                }
                stat -= namoDeckCreateManager.CreatedNamoList[0].GetStatData();
                stat.attackSpeed = 1;
                stat.range = 0.48f;
                stat.attFactor = 1;
                stat.hpFactor = 1;
                stat.speed = 0;
                stat.damage = 0;
                stat.hp = stat.hp / 100 * 30; 
                stat.size = 1f;
                Namo namo = namoDeckCreateManager.Spawn(3002,Vector2.up,stat,NemoStageStatGetter.GetNull(),false,false,false);
            
            
        });
    }
}
