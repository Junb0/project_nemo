using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UserStageClear : MonoBehaviour
{
    [SerializeField] private TMP_Text stage;
    public void Init(PlayerFriendDB.PlayerFriendData friendData)
    {
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
        this.stage.text = userDataDB.GetLastStage(friendData.playerIndate);
    }
}
