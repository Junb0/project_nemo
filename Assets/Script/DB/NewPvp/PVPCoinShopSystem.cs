using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UniRx;
using UnityEngine;

public class PVPCoinShopSystem : SMEventCoinShopSystem
{
    private int CoinId;

    private Dictionary<int, CoinShopData> coinShopData;
    private SaveData saveData;

    private string RedDotPath => "PvpCoinShop_" + ID;
    public override string saveName => "pvp_coin_";
    public override string tableName => "Table/pvp_coin_shop_";
    private CompositeDisposable disposable = new CompositeDisposable();

    public PVPCoinShopSystem(int id, int coinId) : base(id, coinId)
    {
        
    }
}
