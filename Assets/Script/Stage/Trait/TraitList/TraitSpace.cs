using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class TraitSpace : TraitList
{
    NamoDeckCreate namoDeckCreateManager;
    public TraitSpace(TraitListInput input)
    {
        namoDeckCreateManager = StageBinder.namoDeckCreate;
        maxLevel = input.maxLevel;
    }
    public override void Effect(int level)
    {
        if (level == 1)
        {
            namoDeckCreateManager.OnNamoDeckAllCreateAfter.Subscribe(_ =>
            {
                Debug.Log(namoDeckCreateManager.CreatedNamoList.Count);
                foreach(Namo namo in namoDeckCreateManager.CreatedNamoList)
                {
                    if (namo.GetMyTeam() == Team.White)
                    {
                        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Trait/Temp/SpaceRing"),namo.transform);
                        SpaceRing spaceRing = G.GetComponent<SpaceRing>();
                        spaceRing.Init(this.level,damageMultiplier);
                        namo.AddAura(spaceRing);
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
