using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class GoldSuperBox2Bless : StageBlessing//골드 무더기기
{
    public GoldSuperBox2Bless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        if (SteamMode.Enabled) { SteamMedals.GrantGoldBlessing(2); return; } // 스팀판: 골드 대신 훈장
        itemsDB.AddItem(11, 1000);
    }
}
