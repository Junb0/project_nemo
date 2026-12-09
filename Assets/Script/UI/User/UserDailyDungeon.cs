using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class UserDailyDungeon : MonoBehaviour
{
    [SerializeField] private TMP_Text dailyDungeonCount;
    public void Init(PlayerFriendDB.PlayerFriendData friendData)
    {
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
        int[] stage = userDataDB.GetDailyStage(friendData.playerIndate);
        string text = stage[0] +"/"+ stage[1] +"/"+ stage[2];
        dailyDungeonCount.text =  text;
    }
}
