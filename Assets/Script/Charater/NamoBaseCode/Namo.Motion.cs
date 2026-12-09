using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;
using UniRx;
using UnityEngine.SceneManagement;
using Unity.Mathematics;
using System.Linq;
using BackEnd.Quobject.SocketIoClientDotNet.Client;

// Namo의 이동 속도, 애니메이션, 타겟, 트랜스폼 참조. Namo는 partial 클래스로 나뉘어 있다(본체·필드는 Namo.cs).
public abstract partial class Namo
{
    public float GetXspeed()
    {
        return xSpeed;
    }
    public float GetYspeed()
    {
        return ySpeed;
    }
    public Animator GetAnimator()
    {
        return animator;
    }
    public bool SetAnimationNormalAttack(string name)
    {
        if (SetAnimtion(name))
        {
            OnStartNormalAttack();
            return true;
        }
        return false;
    }
    public bool SetAnimtion(string name)
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Namo_Idle"))
        {
            animator.Play(name);
            return true;
        }
        return false;
    }
    public void AddQueueAnimation(string name, UnityAction action = null)
    {
        animationQueue.Enqueue(new Tuple<string, UnityAction>(name, action));
    }
    public void ForceSetAnimtion(string name)
    {
        animator.Play(name);
    }
    public void OnStartNormalAttack()
    {
        OnAttack.OnNext(this);
        foreach (var operate in startNormalAttackOperate)
        {
            if (StateCheck(operate))
                operate.Operate();
        }
    }
    public void StartNormalAttack()
    {
        /*
        OnAttack.OnNext(this);
        foreach (var operate in startNormalAttackOperate)
        {
            if (StateCheck(operate))
                operate.Operate();
        }*/
    }
    public void ResetQueueAnimation()
    {
        animationQueue.Clear();
    }
    public void SetAnimationIdle()
    {
        if (animationQueue.Count == 0)
        {
            animator.Play("Namo_Idle");
        }
        else
        {
            animator.Play(animationQueue.Peek().Item1, 0, 0);
            if (animationQueue.Peek().Item2 != null)
            {
                UnityEvent timeEvent;
                timeEvent = new UnityEvent();
                timeEvent.AddListener(animationQueue.Peek().Item2);
                timeEvent.Invoke();
            }
            animationQueue.Dequeue();
        }
    }
    public void SetTotalAnimationSpeed(float speed)
    {
        animator.speed = speed;
    }

    public float GetAnimationSpeed()
    {
        return  GetStat(NamoStat.StatType.AttackSpeed);
    }

    public float GetMoveSpeed()
    {
        return GetStat(NamoStat.StatType.MoveSpeed);
    }

    public void SetHandEffect(GameObject effect, bool setEnemyPos = false, int soundEffectId = -1)
    {
        l_hand.GetComponent<AttHandObject>().SetHitEffect(effect, setEnemyPos);
        r_hand.GetComponent<AttHandObject>().SetHitEffect(effect, setEnemyPos);
        if (soundEffectId != -1)
        {
            l_hand.GetComponent<AttObject>().SetSoundEffect(soundEffectId);
            r_hand.GetComponent<AttObject>().SetSoundEffect(soundEffectId);
        }

    }

    public Namo GetTargetNamo()
    {
        return target;
    }
    public float GetTargetDisF()
    {
        return targetDistance;
    }
    public void SetTargetNamo(Namo target)
    {
        this.target = target;
    }
    public bool GetTargetDis(float plusDis = 0)
    {
        if(IsState<LoveBuf>()) return false;
        RaycastHit2D[] hit = Physics2D.RaycastAll(transform.position, transform.up, (GetDis() + plusDis), LayerMask.GetMask("Namo"));
        foreach (var a in hit)
        {
            if (a.collider == null) continue;
            if (a.collider.gameObject == gameObject) continue;
            if (a.collider.gameObject.activeSelf == false) continue;
            if (a.collider.GetComponent<Namo>().GetMyTeam() == GetMyTeam()) continue;
            return true;
        }
        return false;
    }
    public void SetTargetDis(float dis)
    {
        targetDistance = dis;
    }
    public Vector3 GetTargetPos()
    {
        return targetPos;
    }
    public void SetTargetPos(Vector3 pos)
    {
        targetPos = pos;
    }
    public Transform GetMyTransform()
    {
        return transform;
    }
    public Transform GetMyLeftHand()
    {
        return l_hand;
    }
    public Transform GetMyRightHand()
    {
        return r_hand;
    }
    public Rigidbody2D GetMyBody()
    {
        return body;
    }

    public void SetXspeed(float xpower)
    {
        if (math.abs(xSpeed) < math.abs(xpower)) ;
        xSpeed = xpower;
    }
    public void SetYspeed(float ypower)
    {
        if (math.abs(ySpeed) < math.abs(ypower)) ;
        ySpeed = ypower;
    }

    public void SetFrontSpeed(float power)
    {
        Vector3 v = transform.up;

        SetXspeed(v.x * power);
        SetYspeed(v.y * power);
    }

    protected virtual void NamoPush(Transform other)
    {
        if (transform.position != other.position)
        {
            transform.position = (Vector2)(transform.position + ((transform.position - other.transform.position).normalized) * GetTimeScale() / 2);
        }
        else
        {
            transform.position = transform.position += Vector3.up * UnityEngine.Random.Range(-0.01f, 0.01f);
        }
    }

    public void SetForceSetPos(Vector2 pos)
    {
        forceSetPos = pos;
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }
    public Vector2 GetForceSetPos()
    {
        return forceSetPos;
    }
}
