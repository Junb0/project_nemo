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
        itemsDB.AddItem(11, 150);
    }
}
