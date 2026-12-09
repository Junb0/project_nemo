using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class TraitFairy : TraitList
{
    public TraitFairy(TraitListInput input)
    {
        maxLevel = input.maxLevel;
    }
    public void FairyEffect()
    {
        foreach(Namo namo in StageBinder.namoDeckCreate.DeckNamoList)
        {
            namo.AddState(new FairyBuf(namo,999999,level),AddressableLoader.Load<Sprite>("Trait/Sprite/Fairy"));
        }
    }
    public override void Effect(int level)
    {
        
        if (level == 1)
        {
            StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
            {
                FairyEffect();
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
