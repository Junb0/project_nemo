using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class PunchEarnObject : MonoBehaviour
{
    [System.Serializable]
    public struct PuchEarnObjectImageInfo
    {
        public Vector2 hpRange;
        public Sprite targetSprite;
    }

    private int hp = 2;
    public Subject<PunchEarnObject> OnDieEvent = new Subject<PunchEarnObject>();
    [SerializeField] private SpriteRenderer objectSpriteRenderer;
    [SerializeField] private Rigidbody2D objectRigidbody2D;

    [SerializeField] private PuchEarnObjectImageInfo[] puchEarnObjectImageInfos;

    public void Hit()
    {
        hp--;
        if (hp <= 0)
        {
            OnDieEvent.OnNext(this);
            OnDie();
        }

        objectRigidbody2D.AddForce(Vector2.up * Random.Range(8f, 15f) + Vector2.right * Random.Range(-10f, 10f), ForceMode2D.Impulse);
        objectRigidbody2D.AddRelativeForce(Vector2.right * Random.Range(-10f, 10f), ForceMode2D.Impulse);

        SetGraphic();
    }    

    public void SetHp(int hp)
    {
        this.hp = hp;
    }

    public void SetMaxHp(int maxHp)
    {
        hp = maxHp;
        transform.localScale = Vector3.one * 4 + Vector3.one * (maxHp - 1) * 1.4f;
    }

    public virtual void OnDie()
    {
        gameObject.SetActive(false);
    }

    public virtual void SetGraphic()
    {
        for(int i = 0; i < puchEarnObjectImageInfos.Length; ++i)
        {
            if (hp >= puchEarnObjectImageInfos[i].hpRange.x && hp <= puchEarnObjectImageInfos[i].hpRange.y)
            {
                objectSpriteRenderer.sprite = puchEarnObjectImageInfos[i].targetSprite;
                break;
            }
        }
    }
}
