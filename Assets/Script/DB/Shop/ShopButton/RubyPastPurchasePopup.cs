using UnityEngine;
using TMPro;
using System;
using UniRx;
using System.Numerics;
using Zenject;
public class RubyPastPurchasePopup : MonoBehaviour
{
    [SerializeField] private PopupAgent popupAgent;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private PuchaseButton puchaseButton;
    [Inject] private IAPRewardHandler iapRewardHandler;

    private BigInteger rubyDeficit = 0;
    private BigInteger startRuby = 0;
    private BigInteger addRuby = 0;

    private int[] rubyPackages = new int[] { 1000, 2000, 3000, 5000, 6000, 7000, 15000, 20000, 40000, 70000, 100000 };

    private IDisposable closePopupHandle;

    public void OpenPopup(int rubyDeficit)
    {
        messageText.text = $"{rubyDeficit.ToString("N0")} 루비가 부족합니다.";
        int targetIndex = GetTargetPackageIndex(rubyDeficit);

        puchaseButton.SetProduct("ruby_" + rubyPackages[targetIndex]);

        this.rubyDeficit = rubyDeficit;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        startRuby = itemsDB.GetItem(28).value;
        closePopupHandle = iapRewardHandler.OnPurchaseSubject.Subscribe(item =>
        {
            // if (item == 28)
            // {
                BigInteger currentRuby = itemsDB.GetItem(28).value;
                addRuby = currentRuby - startRuby;

                BigInteger newRubyDeficit = rubyDeficit - addRuby;
                
                messageText.text = $"{newRubyDeficit.ToString("N0")} 루비가 부족합니다.";

                if (addRuby >= rubyDeficit)
                {
                    popupAgent.ClosePopup();
                    closePopupHandle?.Dispose();
                }
            // }
        });
    }

    public void OnDisable()
    {
        if (closePopupHandle != null)
        {
            closePopupHandle.Dispose();
            closePopupHandle = null;
        }
    }

    public int GetTargetPackageIndex(int rubyDeficit)
    {
        for (int i = 0; i < rubyPackages.Length; i++)
        {
            if (rubyPackages[i] >= rubyDeficit)
            {
                return i;
            }
        }
        return rubyPackages.Length - 1;
    }
}
