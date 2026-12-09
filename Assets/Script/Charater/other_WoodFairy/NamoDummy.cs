using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoDummy : Namo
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

    public override void Init()
    {
        base.Init();
        SetImage(whiteNamo, whiteLeftHand, whiteRightHand, blackNamo, blackLeftHand, blackRightHand);

        if (GetMyTeam() == Team.Black)
            SetHandEffect(effecthitblack, true);
        else SetHandEffect(effecthit, true);

    }
    public override void Update()
    {
        base.Update();
        if (transform.position.y > 1000f)
        {
            transform.position = new Vector3(transform.position.x, 0f, transform.position.z);
        }
    }
}
