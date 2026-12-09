using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;
using TMPro;
using BackEnd;

public class PvpPlayerHpUI : MonoBehaviour
{
    public PvpHpUI MyHpUI;
    public PvpHpUI EnemyHpUI;

    [Inject] private  NamoCreateManager namoCreateManager;

    public void Awake()
    {
        
        if (NormalStageSystem.STAGE_TYPE != StageType.RANKPVP)
        {
            gameObject.SetActive(false);
            return;
        }
    }

    [Inject]
    public void Construct()
    {
        if (NormalStageSystem.STAGE_TYPE != StageType.RANKPVP)
        {
            gameObject.SetActive(false);
            return;
        }
        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();

        string Nickname = newPvpDB.GetNickname();
        int BattlePower = newPvpDB.GetDeckPower();

        List<Namo> enemyNamos = new List<Namo>();
        for (int i = 0; i < namoCreateManager.GetBlackTransform().childCount; i++)
        {
            Transform child = namoCreateManager.GetBlackTransform().GetChild(i);
            if (child.gameObject.activeSelf && child.TryGetComponent<Namo>(out Namo namo))
            {
                enemyNamos.Add(namo);
            }
        }
        Debug.Log($"Enemy Namos Count: {enemyNamos.Count}");
        EnemyHpUI.InitializeHpBars(enemyNamos, Nickname, BattlePower);

        List<Namo> myNamos = new List<Namo>();
        for (int i = 0; i < namoCreateManager.GetWhiteTransform().childCount; i++)
        {
            Transform child = namoCreateManager.GetWhiteTransform().GetChild(i);
            if (child.gameObject.activeSelf && child.TryGetComponent<Namo>(out Namo namo))
            {
                myNamos.Add(namo);
            }
        }
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();


        Nickname = Backend.PlayerNickName;
        BattlePower = userDeckDB.GetDeckPower(UserDeckDB.DeckType.Pvp_Offense);
        Debug.Log($"My Namos Count: {myNamos.Count}");
        MyHpUI.InitializeHpBars(myNamos, Nickname, BattlePower);

    }
}