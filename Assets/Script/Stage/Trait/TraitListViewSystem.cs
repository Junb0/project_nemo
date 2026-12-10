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

    // 단계 설명은 앞 단계 글을 통째로 되풀이하므로, 스팀판은 그 단계에서 더해지는 것만 "+ …"로 보여 글자를 키운다.
    private static string SteamTraitStep(List<System.Tuple<int, string>> steps, int i)
    {
        string now = steps[i].Item2;
        string before = i > 0 ? steps[i - 1].Item2.Trim() : "";
        if (before.Length > 0 && now.Length > before.Length && now.StartsWith(before))
            now = "+ " + now.Substring(before.Length).TrimStart('/', ' ', (char)10);
        return now.Replace("./", ". ");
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
            if (SteamMode.Enabled) traitDesc[i].text = SteamTraitStep(stageTraits[index].trait.levelDescription, i);
        }
    }


}