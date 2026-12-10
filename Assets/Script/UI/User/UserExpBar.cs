using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class UserExpBar : MonoBehaviour
{
    [SerializeField] private Image bar;
    [SerializeField] private TMP_Text exp;

    [SerializeField] private bool isSelf = false;
    public void Init(PlayerFriendDB.PlayerFriendData friendData)
    {
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
        PlayerLevelInfoDatabase playerLevelDB = DatabaseCenter.Get<PlayerLevelInfoDatabase>();

        int playerLevel = userDataDB.GetPlayerLevel(friendData.playerIndate);
        int playerExp = userDataDB.GetPlayerExp(friendData.playerIndate);
        int maxExp = playerLevelDB.GetRequireExp(playerLevel);

        bar.fillAmount = (float)playerExp / maxExp;
        exp.text = playerExp + " / " + maxExp;
    }
    public void Start()
    {
        if( isSelf)
        {
            UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
            PlayerLevelInfoDatabase playerLevelDB = DatabaseCenter.Get<PlayerLevelInfoDatabase>();

            int playerLevel = userDataDB.GetPlayerLevel(OfflinePlayer.PlayerInDate);
            int playerExp = userDataDB.GetPlayerExp(OfflinePlayer.PlayerInDate);
            int maxExp = playerLevelDB.GetRequireExp(playerLevel);

            bar.fillAmount = (float)playerExp / maxExp;
            exp.text = playerExp + " / " + maxExp;
        }
    }
}
