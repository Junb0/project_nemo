using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class AnotherWorldStageParticle : MonoBehaviour
{
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private Image image;

    public void OnEnable()
    {
        if (sprites.Length == 0)
            return;

        image.sprite = sprites[Random.Range(0, sprites.Length)];
        image.SetNativeSize();
        image.DOFade(0, Random.Range(5.5f, 10f)).SetLoops(-1, LoopType.Yoyo);
        transform.localScale = Vector3.one * Random.Range(0.7f, 1f);
        transform.localRotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
    }
}
