using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class ArrivalHeroBless : StageBlessing//영웅 등장장
{
    public ArrivalHeroBless(int id) : base(id){}
    private Coroutine guardCoroutine;
    protected override void BlessingEffect()
    {
         guardCoroutine = StageBinder.normalStageSystem.StartCoroutine(GuardCoroutine());
        /*StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            guardCoroutine = StageBinder.normalStageSystem.StartCoroutine(GuardCoroutine());
        });
        StageBinder.namoDeckCreate.OnEndSpawn.Subscribe(_ =>
        {
            StageBinder.normalStageSystem.StopCoroutine(guardCoroutine);
        });*/
    }
    IEnumerator GuardCoroutine()
    {
        Namo bufNamo = null;
        int buffId = -1;
        while(true)
        {
            float damage = 0;
            Namo namo = null;
            foreach(var n in StageBinder.namoDeckCreate.DeckNamoList)
            {
                if(n.GetDamageScore() > damage)
                {
                    damage = n.GetDamageScore();
                    namo = n;
                }
            }
            if(namo != null && namo != bufNamo)
            {
                if(bufNamo != null)
                bufNamo.StatRemove(buffId, NamoStat.StatType.Damage);
                buffId = namo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.3f,
                    layer = StatLayer.FinalMultiply,
                });
                bufNamo = namo;
            }
            else if(bufNamo != null)
            {
                bufNamo.StatRemove(buffId, NamoStat.StatType.Damage);
                bufNamo = null;
                
            }
            yield return new WaitForSeconds(1f);
        }
    }
}
