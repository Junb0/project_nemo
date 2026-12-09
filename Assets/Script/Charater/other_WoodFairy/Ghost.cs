using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ghost : Namo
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
    [SerializeField]
    private GameObject effecthit;
    [SerializeField]
    private GameObject effecthitblack;
    [SerializeField]
    private Sprite icon;

    [SerializeField]
    private bool test;
    [SerializeField]
    private GameObject attackObj;

    protected override void NamoPush(Transform other)
    {
        return ;
    }
    public override void Init()
    {
        base.Init();
        SetImage(whiteNamo, whiteLeftHand, whiteRightHand, blackNamo, blackLeftHand, blackRightHand);

        if (GetMyTeam() == Team.Black)
            SetHandEffect(effecthitblack, true);
        else SetHandEffect(effecthit, true);

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_Punch"));
    }
    public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(100).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.16f).
        SetHitEffect(effecthit, false).
        SetSoundEffect(501).
        SetPosition(GetMyRightHand().position).
        SetLife(0.1f).
        Build();
    }
}
