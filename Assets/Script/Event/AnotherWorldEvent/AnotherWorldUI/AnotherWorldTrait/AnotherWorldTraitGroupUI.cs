using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using TraitData = AnotherWorldTraitSystem.TraitData;

public class AnotherWorldTraitGroupUI : MonoBehaviour
{
    [SerializeField] private AnotherWorldTraitIconGroup[] traitIconGroups;
    [Inject] private AnotherWorldEventSystem anotherWorldEventSystem;

    public Subject<TraitData> OnClickIcon = new Subject<TraitData>();

    public void Start()
    {
        foreach (var group in traitIconGroups)
        {
            group.OnClickIcon.Subscribe(traitData => OnClickIcon.OnNext(traitData)).AddTo(this);
        }
    }

    public void SetTraitGroup(Dictionary<int, Dictionary<int, TraitData>> trait, Dictionary<int, int> traitChoices)
    {
        // int[] keys = new int[trait.Count];
        // trait.Keys.CopyTo(keys, 0);
        // for (int i = 0; i < traitIconGroups.Length; i++)
        // {
        //     traitIconGroups[i].gameObject.SetActive(true);
        //     List<TraitData> traits = new List<TraitData>(trait[keys[i]].Values);
        //     traitIconGroups[i].SetTrait(traits, keys[i]);
        //     int choiceIndex = -1;
        //     if (traitChoices.ContainsKey(keys[i]))
        //     {
        //         choiceIndex = traitChoices[keys[i]];
        //     }
        //     traitIconGroups[i].SetTraitSelect(choiceIndex);
        // }

        for(int i = 0; i < traitIconGroups.Length; ++i)
        {
            bool hasTrait = trait.ContainsKey(i);
            traitIconGroups[i].SetTrait(hasTrait ? new List<TraitData>(trait[i].Values) : null, i);

            if(hasTrait)
            {
                int choiceIndex = -1;
                if (traitChoices.ContainsKey(i))
                {
                    choiceIndex = traitChoices[i];
                }
                traitIconGroups[i].SetTraitSelect(choiceIndex);
            }

            traitIconGroups[i].SetNowStage(anotherWorldEventSystem.TraitSystem.NowStage);
        }
    }
}
