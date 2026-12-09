using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UniRx;
using UnityEngine;
using Zenject;

public class DeckPowerCounter : IDisposable
{
    private BigInteger nowPower = 0;
    public BigInteger NowPower => nowPower;

    public static ReactiveProperty<BigInteger> NowPowerProperty = new ReactiveProperty<BigInteger>(0);
    public Subject<BigInteger> OnChangeSubject = new Subject<BigInteger>();

    private UserDeckDB userDeckDB;

    private int[] nowKeys;

    private System.IDisposable callDispose = null;

    private CompositeDisposable disposables = new CompositeDisposable();
    private CompositeDisposable equipDisposables = new CompositeDisposable();

    private GardenShopSystem gardenShopSystem;

    public DeckPowerCounter(GardenShopSystem gardenShopSystem)
    {
        userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        this.gardenShopSystem = gardenShopSystem;

        RegistEquip();
        Recaculate();

        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        disposables.Add(userEquipmentDB.EquipmentingNemoChange.Subscribe(_ =>
        {
            CallRecaculate();
            RegistEquip();
        }));

        disposables.Add(userEquipmentDB.OnRemoveTryEquipment.Subscribe(_ =>
        {
            RegistEquip();
            CallRecaculate();
        }));

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        disposables.Add(userNemoDB.OnChangeLevelData.Subscribe(id =>
        {
            if(GetDeckNemos().Contains(id))
            {
                CallRecaculate();
            }
        }));

        disposables.Add(userNemoDB.OnChangeGradeData.Subscribe(id =>
        {
            if(GetDeckNemos().Contains(id))
            {
                CallRecaculate();
            }
        }));

        disposables.Add(gardenShopSystem.OnLevelUp.Subscribe(_ =>
        {
            CallRecaculate();
        }));

        disposables.Add(userDeckDB.OnDeckDataChange.Subscribe(_ =>
        {
            CallRecaculate();
        }));

        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        disposables.Add(treasureDB.OnTreasureUpdated.Subscribe(_ =>
        {
            CallRecaculate();
        }));

        NemoCollectDB nemoCollectDB = DatabaseCenter.Get<NemoCollectDB>();

        disposables.Add(nemoCollectDB.OnCollectSubject.Subscribe(id =>
        {
            CallRecaculate();
            
        }));

        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        disposables.Add(villageDB.OnVillageBuildLevelUp.Subscribe(_ =>
        {
            CallRecaculate();
        }));
    }

    public void RegistEquip()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        int[] deckNemos = GetDeckNemos();

        List<EquipmentData> equippedEquipments = new List<EquipmentData>();
        for (int i = 0; i < userEquipmentDB.EquipmentDatas.Count; i++)
        {
            EquipmentData equipmentData = userEquipmentDB.EquipmentDatas[i];
            if (deckNemos.Contains(equipmentData.equipmentingNemo))
            {
                equippedEquipments.Add(equipmentData);
            }
        }

        equipDisposables?.Clear();

        for (int i = 0; i < equippedEquipments.Count; i++)
        {
            EquipmentData equipmentData = equippedEquipments[i];
            equipDisposables.Add(equipmentData.OnChangeSmelting.Subscribe(_ =>
            {
                CallRecaculate();
            }));

            equipDisposables.Add(equipmentData.OnChangeGrade.Subscribe(_ =>
            {
                CallRecaculate();
            }));

            equipDisposables.Add(equipmentData.OnChangeLevel.Subscribe(_ =>
            {
                CallRecaculate();
            }));
        }
    }

    public void CallRecaculate()
    {
        callDispose?.Dispose();

        callDispose = UniRx.Observable.Timer(TimeSpan.FromSeconds(0.1f)).Subscribe(_ =>
        {
            Recaculate();
        });
    }

    public void Dispose()
    {
        disposables.Dispose();
        equipDisposables.Dispose();
    }

    public int[] GetDeckNemos()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();

        var nowdeckType = userDeckDB.GetCurrentStageDeckType();
        var nowDeck = userDeckDB.GetDeckData(nowdeckType);

        nowKeys = nowDeck.nemoPosition.Keys.ToArray();
        return nowKeys;
    }

    public void Recaculate()
    {
        BigInteger beforePower = nowPower;

        nowPower = 0;
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();

        var nowdeckType = userDeckDB.GetCurrentStageDeckType();
        var nowDeck = userDeckDB.GetDeckData(nowdeckType);

        nowKeys = nowDeck.nemoPosition.Keys.ToArray();

        for (int i = 0; i < nowKeys.Length; i++)
        {
            int key = nowKeys[i];
            nowPower += NemoStatGetter.GetTotalPower(key);
        }

        if (nowPower != beforePower)
        {
            OnChangeSubject.OnNext(nowPower - beforePower);
            NowPowerProperty.Value = nowPower;
        }
    }
}
