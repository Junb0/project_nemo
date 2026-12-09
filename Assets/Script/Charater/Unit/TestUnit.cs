using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestUnit : Namo
{
    [SerializeField]
    private Sprite whiteNamo;
    [SerializeField]
    private Sprite blackNamo;
    [SerializeField]
    private Sprite whiteLeftHand;
    [SerializeField]
    private Sprite whiteRightHand;
    [SerializeField]
    private Sprite blackLeftHand;
    [SerializeField]
    private Sprite blackRightHand;

    private void Start()
    {
        SetImage(whiteNamo, whiteLeftHand, whiteRightHand, blackNamo, blackLeftHand, blackRightHand);
        SetHp(100);
        SetAttDamage(5);
        SetDis(0.45f);

        updateOperate.Add(new NamoKnockBackMove(this, this));
        //updateOperate.Add(new NamoFindEnemy(this, this));
        //fixedUpdateOperate.Add(new NamoTargetMove(this, 1f, this));
        //updateOperate.Add(new NamoTargetPunchAttack(this, this));
    }
}
