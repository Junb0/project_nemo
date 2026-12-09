using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class TraitScience : TraitList
{
    NamoDeckCreate namoCreateManager;
    public TraitScience(TraitListInput input)
    {
        namoCreateManager = StageBinder.namoDeckCreate;
        maxLevel = input.maxLevel;
    }
    public override void Effect(int level)
    {
        
        if (level == 1)
        {
            namoCreateManager.OnNamoDeckAllCreate.Subscribe(_ =>
            {
                foreach(Namo namo in namoCreateManager.CreatedNamoList)
                {
                    if (namo.GetMyTeam() == Team.White)
                    {
                        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Trait/Temp/ScienceDrone"),namo.transform);
                        G.GetComponent<TraitDrone>().Init(namo,damageMultiplier,this.level);
                        if(this.level == 3)
                        {
                        G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Trait/Temp/ScienceDrone"),namo.transform);
                        G.GetComponent<TraitDrone>().Init(namo,damageMultiplier,4);
                        }
                    }
                }
            });
            // Apply effect for level 1
        }
        else if (level == 2)
        {
            // Apply effect for level 2
        }
        else if (level == 3)
        {
            // Apply effect for level 3
        }
    }
}
