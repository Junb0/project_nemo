using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UniRx;
public class NemoAbilityPointGetUI : MonoBehaviour
{
    [SerializeField] private GameObject abilityPointGetObject;
    [SerializeField] private GameObject nemoIcon;
    [SerializeField] private GameObject abilityButton;
    [SerializeField] private ParticleSystem abilityPointGetParticle;

    private Sequence nowSequence;

    public void Start()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.OnChangeGradeData.Subscribe(id =>
        {
            if (userNemoDB.GetNemoGrade(id) > 5)
            {
                OnStartEffect();
            }
        }).AddTo(this);
    }
    
    public void OnStartEffect()
    {
        if(nowSequence != null)
            nowSequence.Kill();
        abilityPointGetObject.SetActive(true);
        abilityPointGetParticle.Play();
        abilityPointGetObject.transform.position = nemoIcon.transform.position;
        abilityPointGetObject.transform.localScale = Vector3.zero;
        nowSequence = DOTween.Sequence();
        nowSequence.Append(abilityPointGetObject.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack))
            .Insert(0.4f,abilityPointGetObject.transform.DOMove(abilityButton.transform.position, 0.4f).SetEase(Ease.InCirc))
            .Insert(0.9f,abilityPointGetObject.transform.DOScale(Vector3.zero, 0.4f).SetEase(Ease.OutBack))
            .OnComplete(() =>
            {
                abilityPointGetObject.SetActive(false);
            });
        nowSequence.Play();

        EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(50, Vector3.zero));
    }
}
