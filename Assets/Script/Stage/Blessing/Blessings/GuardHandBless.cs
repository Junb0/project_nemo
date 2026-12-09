using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class GuardHandBless : StageBlessing//보호의 손길
{
    public GuardHandBless(int id) : base(id){}
    private Coroutine guardCoroutine;
    private int buffId = -1;
    protected override void BlessingEffect()
    {
        guardCoroutine = StageBinder.normalStageSystem.StartCoroutine(GuardCoroutine());
    }
    IEnumerator GuardCoroutine()
    {
        Namo bufNamo = null;
        while(true)
        {
            float damage = StageBinder.namoDeckCreate.DeckNamoList[0].GetDamageScore();
            Namo namo = null;
            foreach(var n in StageBinder.namoDeckCreate.DeckNamoList)
            {
                if(n.GetDamageScore() < damage)
                {
                    damage = n.GetDamageScore();
                    namo = n;
                }
            }
            if(namo != null && namo != bufNamo)
            {
                if(bufNamo != null)
                {
                    bufNamo.StatRemove(buffId, NamoStat.StatType.Guard);
                }
                buffId = namo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Guard,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.3f,
                    layer = StatLayer.FinalMultiply,
                });
                bufNamo = namo;
            }
            yield return new WaitForSeconds(1f);
        }
    }
}
