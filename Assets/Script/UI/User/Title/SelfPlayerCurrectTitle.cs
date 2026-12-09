using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class SelfPlayerCurrectTitle : MonoBehaviour
{
    [SerializeField] private PlayerTitlePanel titleImage;

    private void Start()
    {
        PlayerTitleDB playerTitleDB = DatabaseCenter.Get<PlayerTitleDB>();
        UpdateTitle(playerTitleDB.GetCurrentTitleId());
        playerTitleDB.OnTitleChanged.Subscribe(_ => UpdateTitle(_)).AddTo(this);
    }


    private void UpdateTitle(int i)
    {
        PlayerTitleDB playerTitleDB = DatabaseCenter.Get<PlayerTitleDB>();
        int currentTitleId = playerTitleDB.GetCurrentTitleId();

        titleImage.SetTitle(currentTitleId);
    }
}