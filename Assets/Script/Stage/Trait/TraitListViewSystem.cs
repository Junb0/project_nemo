using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using TMPro;
using UnityEngine.UI;


public class TraitListViewSystem : MonoBehaviour
{
    [SerializeField] private TraitSlot[] traitSlots;

    [SerializeField] private StageTraitController stageTraitController;

    [SerializeField] private TMP_Text[] traitDesc;
    private Transform pos;

    Dictionary<int, StageTrait> stageTraits = null;
    

    private bool isInit = false;

    private void Start()
    {
        stageTraitController = StageBinder.stageTraitController;
        stageTraitController.OnTraitChange.Subscribe(stageTrait =>
        {
            Show(stageTrait);
        });
        Show(stageTraitController.StageTraits);
        if (SteamMode.Enabled) SteamBattleLayout.EnlargePauseTraits(transform, traitSlots, traitDesc);
    }
    public void Show(Dictionary<int, StageTrait> stageTrait)
    {

        List<int> nowStageTraits = StageBinder.normalStageSystem.GetTraitList();

        this.stageTraits = stageTrait;
        for(int i = 0; i < traitSlots.Length; i++)
        {
            traitSlots[i].gameObject.SetActive(false);
        }
        int index = 0;
        foreach (var trait in stageTrait)
        {
            if (!nowStageTraits.Contains(trait.Key))
            {
                continue;
            }
            traitSlots[index].gameObject.SetActive(true);
            if (index >= traitSlots.Length) break;

            traitSlots[index].SetTrait(trait.Value);

            if (!isInit)
            {
                int key = trait.Key;
                SetTraitDesc(key);
                traitSlots[index].GetComponent<Button>().onClick.AddListener(() =>
                {
                    SetTraitDesc(key);
                });
                stageTraitController.OnTraitChange.Subscribe(_ =>
                {
                    SetTraitDesc(key);
                }).AddTo(traitSlots[index].gameObject);
            }
            index++;
        }
        isInit = true;
    }

    public void SetTraitDesc(int index)
    {
        if (stageTraits == null)
        {
            return;
        }
        Debug.Log("SetTraitDesc " + index);
        for (int i = 0; i < 3; i++)
        {
            if (stageTraits[index].level <= i)
            {
                traitDesc[i].color = Color.white - new Color(0,0,0,0.7f);
            }
            else
            {
                traitDesc[i].color = Color.white;
            }
            if (SteamMode.Enabled) traitDesc[i].color = new Color(0.12f, 0.14f, 0.2f, stageTraits[index].level <= i ? 0.72f : 1f); // 밝은 칸이라 어두운 글자
            traitDesc[i].text = stageTraits[index].trait.levelDescription[i].Item2;
            if (SteamMode.Enabled) traitDesc[i].text = traitDesc[i].text.Replace("./", ". ");
        }
    }


}