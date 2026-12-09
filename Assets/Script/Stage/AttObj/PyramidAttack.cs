using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using DG.Tweening;


public class PyramidAttack : MonoBehaviour
{
    Namo namo;
    public void Init(Namo namo)
    {
        transform.localScale = Vector3.one * 0;
        this.namo = namo;
        StartCoroutine(AttackCoroutine());
    }
    IEnumerator AttackCoroutine()
    {
        transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
        transform.position = namo.transform.position;
        yield return new WaitForSeconds(1f);
        GameObject layer = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("AttObject/PyramidAttackLayer"));
        layer.transform.position = transform.position;
        layer.transform.rotation = namo.transform.rotation;

        for (int i = 0; i < 9; i++)
        {
            yield return new WaitForSeconds(0.5f);
            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj"));
            AttObject att = G.GetComponent<AttObject>();
            AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(namo).
            SetMyTeam(namo.GetMyTeam()).
            SetPersent(1500 / 9f).
            SetAttObject(att).
            SetSpeed(0).
            SetMeetDestroy(false).
            SetSize(Vector2.right*1.2f + Vector2.up*20).
            SetOffset(Vector2.up*10).
            SetSoundEffect(501).
            SetKnockPower(5).
            SetPosition(layer.transform.position).
            SetRotation(layer.transform.rotation).
            SetLife(0.1f).
            Build();
        }
        transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.OutBack);
        yield return new WaitForSeconds(0.5f);
        gameObject.SetActive(false);
    }
}
