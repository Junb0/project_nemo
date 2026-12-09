using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;
using System;

public class GardenSystem : ITickable, IDisposable
{
    private GardenDatabase gardenDatabase;
    private CompositeDisposable disposables = new CompositeDisposable();
    public GardenSystem(MemberShipSystem memberShipSystem)
    {
        gardenDatabase = DatabaseCenter.Get<GardenDatabase>();
    
        MemberShip memberShip = memberShipSystem.GetMemberShip(MemberShipType.Garden);

        if(memberShip.IsActive())
        {
            gardenDatabase.SetActivePremium(true);
        }
        else
        {
            gardenDatabase.SetActivePremium(false);
        }
        
        disposables.Add(memberShip.OnActiveMemberShip
            .Subscribe(_ =>
            {
                gardenDatabase.SetActivePremium(true);
            }));
    }

    public void Dispose()
    {
        disposables.Clear();
    }
    public void Tick()
    {
        gardenDatabase.Update();
    }
}
