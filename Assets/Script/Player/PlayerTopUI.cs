using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;

public class PlayerTopUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private SlicedFilledImage expBarImage;
    [SerializeField] private TextMeshProUGUI expText;
    private void Start()
    {
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        PlayerLevelInfoDatabase playerLevelInfoDatabase = DatabaseCenter.Get<PlayerLevelInfoDatabase>();

        int requireExp = playerLevelInfoDatabase.GetRequireExp(playerLevelDB.GetPlayerLevel());

        levelText.text = playerLevelDB.GetPlayerLevel().ToString();
        
        playerLevelDB.OnPlayerLevelUp
            .Subscribe(level => levelText.text = level.ToString())
            .AddTo(this.gameObject);

        expBarImage.fillAmount = playerLevelDB.GetPlayerExp() / (float)requireExp;
        expText.text = playerLevelDB.GetPlayerExp().ToString() + "/" + requireExp;
        playerLevelDB.OnPlayerExpChange
            .Subscribe(exp =>
            {
                int require = playerLevelInfoDatabase.GetRequireExp(playerLevelDB.GetPlayerLevel());
                expBarImage.fillAmount = exp / (float)require;
                expText.text = exp.ToString() + "/" + require;
            })
            .AddTo(this.gameObject);
        
        string inDate = BackEndManager.Instance.GetUserInDate();
    }
}
