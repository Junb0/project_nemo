using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UniRx;
public class ArtifactCollectionGachaResult : MonoBehaviour
{
    [SerializeField] private Transform content;
    [SerializeField] private ArtifactImageIcon artifactImageIconPrefab;
    [SerializeField] private GameObject[] buttonObjects;

    private List<ArtifactImageIcon> artifactImageIconPools = new List<ArtifactImageIcon>();

    public void Show(int[] id)
    {
        OnClose();
        for(int i = 0; i < buttonObjects.Length; ++i)
        {
            buttonObjects[i].SetActive(false);
        }
        for(int i = 0; i < id.Length; ++i)
        {
            int index = i;
            Observable.Timer(System.TimeSpan.FromSeconds(index * 0.1f)).Subscribe(_ =>
            {
                ArtifactImageIcon artifactImageIcon = ObjectPool.Spawn(artifactImageIconPrefab, content);
                artifactImageIcon.transform.localScale = Vector3.zero;
                artifactImageIcon.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutCirc);
                artifactImageIcon.SetId(id[index], EnchantType.None);
                artifactImageIconPools.Add(artifactImageIcon);
            });
        }

        Observable.Timer(System.TimeSpan.FromSeconds(id.Length * 0.1f)).Subscribe(_ =>
        {
            for(int i = 0; i < buttonObjects.Length; ++i)
            {
                buttonObjects[i].SetActive(true);
            }
        });
    }

    public void OnDisable()
    {
        OnClose();
    }

    public void OnClose()
    {
        ArtifactImageIcon[] array = artifactImageIconPools.ToArray();

        for(int i = 0; i < array.Length; ++i)
        {
            ObjectPool.Recycle(array[i]);
        }

        artifactImageIconPools.Clear();
    }
}
