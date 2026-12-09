using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class DontControlPowerBless : StageBlessing // 주체할 수 없는 힘
{
    public DontControlPowerBless(int id) : base(id) { }
    private Sprite skull = AddressableLoader.Load<Sprite>("Artifact/AttObj/Skull");
    private GameObject attObj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj");
    protected override void BlessingEffect()
    {
       
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            for(int i=0;i<StageBinder.namoDeckCreate.DeckNamoList.Count;i++)
            {
                Namo namo = StageBinder.namoDeckCreate.DeckNamoList[i];
                namo.OnAttack.Subscribe(_ =>
                {
                    GameObject G = BattlePullingManager.InstantiatePulling(attObj);
                    AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
                    att.SetDefault(namo, 0, namo.GetMyTeam(),skull, namo.transform.position, speed: 3,persent:100);
                    att.meetDestroy = true;
                    att.transform.rotation = namo.transform.rotation;
                    att.SetNetureDamage(namo.GetHpm() * 0.015f);
                });
            }   
        }); 

    }
}
