using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;

public class AnotherWorldBSStarterButton : MonoBehaviour
{
    [SerializeField] private AnotherWorldBonusStatPopup bonusStatPopupPrefab;

    [Inject] private AnotherWorldEventSystem anotherWorldEventSystem;
    [Inject] private PopupAgent popupAgent;
    private AnotherWorldBonusStatSystem bonusStatSystem;

    [SerializeField] private AnotherWorldBonusStatPanel currentStatPanel;

    public void Start()
    {
        bonusStatSystem = anotherWorldEventSystem.BonusStatSystem;
        bonusStatSystem.onLevelUp.Subscribe(_ => SetUI()).AddTo(this);
        SetUI();
    }

    public void SetUI()
    {
        var currentStats = bonusStatSystem.GetAddStats();
        currentStatPanel.SetData(bonusStatSystem.GetNowLevel(), currentStats.damage, currentStats.hp);
    }

    public void OnClick()
    {
        AnotherWorldBonusStatPopup anotherWorldBonusStatPopup = popupAgent.PushPopupPrefab(bonusStatPopupPrefab.gameObject).GetComponent<AnotherWorldBonusStatPopup>();
        anotherWorldBonusStatPopup.Init(bonusStatSystem);
    }
}
