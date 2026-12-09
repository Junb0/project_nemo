using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;
using System.Linq;

public class AnotherWorldTraitOpenButton : MonoBehaviour
{
    [Inject] private AnotherWorldEventSystem anotherWorldEventSystem;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private AnotherWorldTraitPopup traitPopupPrefab;

    [SerializeField] private AnotherWorldTraitIcon[] traitIcons;


    private AnotherWorldTraitSystem traitSystem;

    public void Start()
    {
        Init();

        traitSystem.OnChoiceTrait.Subscribe(_ => Init()).AddTo(this);
    }
    public void Init()
    {
        traitSystem = anotherWorldEventSystem.TraitSystem;
        Dictionary<int, Dictionary<int, AnotherWorldTraitSystem.TraitData>> traits = traitSystem.TraitDataDict;
        int[] keys = traits.Keys.ToArray();

        for (int i = 0; i < traitIcons.Length; i++)
        {
            int selectedIndex = traitSystem.GetChoiceTrait(keys[i]);
            int stage = keys[i];
            AnotherWorldTraitSystem.TraitData traitData = traitSystem.GetTraitData(stage, selectedIndex);
            if (i < traitSystem.TraitDataDict.Count)
            {
                traitIcons[i].gameObject.SetActive(true);
                traitIcons[i].SetTraitData(traitData);

                bool isLock = traitSystem.NowStage < stage;
                traitIcons[i].SetStageLock(isLock);
                Debug.Log($"Trait Icon {i} - Stage: {stage}, NowStage: {traitSystem.NowStage}, IsLock: {isLock}");
            }
            else
            {
                traitIcons[i].gameObject.SetActive(false);
            }
        }
    }

    public void OnClickOpenTraitPopup()
    {
        GameObject popup = popupAgent.PushPopupPrefab(traitPopupPrefab.gameObject);
        AnotherWorldTraitPopup traitPopup = popup.GetComponent<AnotherWorldTraitPopup>();
        traitPopup.Init(traitSystem, anotherWorldEventSystem.TraitSystem.NowStage);
        traitPopup.SetTraitData(null);
    }
}
