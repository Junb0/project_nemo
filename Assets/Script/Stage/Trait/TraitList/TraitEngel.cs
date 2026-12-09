using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class TraitEngel : TraitList
{
    NamoDeckCreate namoCreateManager;
    public TraitEngel(TraitListInput input)
    {
        maxLevel = input.maxLevel;
        namoCreateManager = StageBinder.namoDeckCreate;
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
                        if(this.level == 1)
                        {
                            namo.AddState(new ResurrectionBuf1(namo, 999999, 30),AddressableLoader.Load<Sprite>("Trait/Sprite/EngelResurrection"));
                        }
                        else if(this.level==2)
                        {
                            namo.AddState(new ResurrectionBuf2(namo, 999999, 30),AddressableLoader.Load<Sprite>("Trait/Sprite/EngelResurrection"));
                        }
                        else if(this.level == 3)
                        {
                            namo.AddState(new ResurrectionBuf3(namo, 999999, 30),AddressableLoader.Load<Sprite>("Trait/Sprite/EngelResurrection"));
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
