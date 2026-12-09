using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using System.Numerics;

public class StaminaCountText : ItemCountText
{
    private PlayerLevelDB playerLevelDB;
    private PlayerLevelInfoDatabase playerLevelInfoDB;
    public override void Init()
    {
        base.Init();
        
        playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        playerLevelInfoDB = DatabaseCenter.Get<PlayerLevelInfoDatabase>();
        playerLevelDB.OnPlayerLevelUp.Subscribe((x) => SetCount(itemsDB.GetItem(base.targetItemID).value)).AddTo(this);
    }

    public override void SetCount(BigInteger count)
    {
        int max = playerLevelInfoDB.GetMaxStamina(playerLevelDB.GetPlayerLevel());
        itemCountText.text = string.Format("{0}/{1}", count, max);
    }
}
