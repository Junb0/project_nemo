using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using TMPro;

public class UnboxingBox : MonoBehaviour
{
    [SerializeField] private int id;
    [SerializeField] private Rigidbody2D rigidbody2D;
    public int Id => id;
    private int hp;
    public int Hp
    {
        get{ return hp; }
    }
    public Subject<UnboxingBox> OnDead = new Subject<UnboxingBox>();

    public void TakeDamage(int damage)
    {
        hp -= damage;

        rigidbody2D.AddForce(new Vector2(0, 0.3f), ForceMode2D.Impulse);

        if(hp <= 0)
        {
            OnDead.OnNext(this);
            ObjectPool.Recycle(this);
        }
    }

    public void SetHp(int hp)
    {
        this.hp = hp;
    }
}
