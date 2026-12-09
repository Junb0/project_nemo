using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class TraitUI : MonoBehaviour, Iinit
{
    [SerializeField] private GameObject obj;
    private Dictionary<int,TraitSlot> slots;

    [SerializeField] private StageTraitController stageTraitController;

    public void AwakeInit()
    {
        if(NormalStageSystem.STAGE_RULE.UseTrait == false)
        {
            gameObject.SetActive(false);
            return;
        }

        stageTraitController.OnTraitChange.Subscribe(stageTrait =>
        {
            Show(stageTrait);
        });
        stageTraitController.OnTraitInit.Subscribe(traits =>
        {
            Init(traits);
        });
    }
    public void Init(Dictionary<int,StageTrait> stageTrait)
    {

        slots = new Dictionary<int, TraitSlot>();

        foreach (var i in stageTrait)
        {
            GameObject G = Instantiate(obj, transform);
            TraitSlot slot = G.GetComponent<TraitSlot>();
            slot.SetTrait(stageTrait[i.Key]);
            slots.Add(i.Key, slot);
            G.SetActive(false);
        }
        Show(stageTrait);


    }
    public void Show(Dictionary<int,StageTrait> stageTrait)
    {
        foreach (var i in slots)
        {
            i.Value.gameObject.SetActive(false);
        }
        foreach(var i in stageTrait)
        {
            if(i.Value.level >= 0 && StageBinder.normalStageSystem.GetTraitList().Contains(i.Key))
            {
                slots[i.Key].gameObject.SetActive(true);
                slots[i.Key].SetTrait(stageTrait[i.Key]);
            }
        }
    }


}