using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class NemoTowerUI : MonoBehaviour
{
    [SerializeField] private ScrollRect villageScrollRect;

    public void OnEnable()
    {
        villageScrollRect.normalizedPosition = new Vector2(0, 0);

        Observable.Timer(System.TimeSpan.FromSeconds(0.2f))
            .Subscribe(_ =>
            {
                if (villageScrollRect != null)
                {
                    villageScrollRect.normalizedPosition = new Vector2(0, 0);
                }
            });
    }
}
