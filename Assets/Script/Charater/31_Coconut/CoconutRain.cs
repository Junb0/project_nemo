using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CoconutRain : MonoBehaviour
{

    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private GameObject hitEffect;
    public Namo namo;
    public Transform target;
    
    private Animator animator;
    private ParticleSystem particleSystem;

    public void Awake()
    {
        animator = GetComponent<Animator>();
        particleSystem = GetComponent<ParticleSystem>();
        
    }
    public void OnEnable()
    {
        animator.Play("CoconutRain", 0, 0);
        if (particleSystem != null)
        {
            particleSystem.Play();
        }
    }
    public void Update()
    {
        if (target != null && target.gameObject.activeSelf)
        {
            transform.position = target.position;
        }
    }
    public void createAttackObj()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(namo).
            SetMyTeam(namo.GetMyTeam()).
            SetPersent(namo.GetSkillFactorSkill3(0) * namo.GetSkillDamagePersent(2) / 6f).
            SetAttObject(att as AttThrowObject).
            SetSpeed(0).
            SetMeetDestroy(true).
            SetSprite(null).
            SetHitEffect(hitEffect, false).
            SetSoundEffect(501).
            SetRotation(transform.rotation).
            SetPosition(transform.position).
            SetSize(Vector2.one).
            Build();

            namo.AttackObjChain(new AttObjectChainData()
            {
                myNamo = namo,
                attObject = att,
                attType = AttType.Throw,
                isInjection = false,
                isCopy = false
            });
    }
}

