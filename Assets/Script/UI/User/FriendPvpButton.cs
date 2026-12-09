using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class FriendPvpButton : MonoBehaviour
{
    public string playerIndate;
    [Inject] private SceneLoadingSystem sceneLoadingSystem;
    public void Init(string indate)
    {
        playerIndate = indate;

    }
    public void OnClick()
    {        
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
        
        PvpSystem.PVP_DECK = PvpDeckConvert.ConvertToPvpDeck(userDataDB.GetPlayerPvpDeck(playerIndate));
        NormalStageSystem.STAGE_TYPE = StageType.PVP;
        sceneLoadingSystem.StartLoad(2,3);    
    }
}
