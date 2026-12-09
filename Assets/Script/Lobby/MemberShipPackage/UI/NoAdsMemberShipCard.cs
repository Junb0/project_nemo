using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;

public class NoAdsMemberShipCard : MonoBehaviour
{
    [Inject] private MemberShipSystem memberShipSystem;

    public void Start()
    {
        MemberShip noAdsMemberShip = memberShipSystem.GetMemberShip(MemberShipType.NoAdsPermanent);
        if (noAdsMemberShip.IsActive())
        {
            gameObject.SetActive(false);
        }

        noAdsMemberShip.OnActiveMemberShip.Subscribe(_ =>
        {
            if (noAdsMemberShip.IsActive())
            {
                gameObject.SetActive(false);
            }
        }).AddTo(this);
    }
}
