using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class GoldBoxBless : StageBlessing//골드 상자
{
    public GoldBoxBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        if (SteamMode.Enabled) { SteamMedals.GrantGoldBlessing(0); return; } // 스팀판: 골드 대신 훈장
        itemsDB.AddItem(11, 150);
    }
}
