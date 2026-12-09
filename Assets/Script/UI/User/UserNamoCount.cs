using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UserNamoCount : MonoBehaviour
{
    [SerializeField] private TMP_Text hasNamoCount;
    public void Init(PlayerFriendDB.PlayerFriendData friendData)
    {
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        hasNamoCount.text = userDataDB.GetNamoCount(friendData.playerIndate) + "/" + nemoInfoDB.GetNemoCount();
    }
}
