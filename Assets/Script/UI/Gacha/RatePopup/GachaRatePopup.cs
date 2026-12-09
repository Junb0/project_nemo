using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GachaRatePopup : MonoBehaviour
{
    [SerializeField] private GachaRateElement gachaRateElementPrefab;
    [SerializeField] private Transform contentTransform;
    [Inject] private DiContainer diContainer;

    public void SetData(List<GachaRateElement.ItemRate> itemRates)
    {
        foreach (Transform child in contentTransform)
        {
            Destroy(child.gameObject);
        }

        foreach (var itemRate in itemRates)
        {
            GachaRateElement element = diContainer.InstantiatePrefabForComponent<GachaRateElement>(gachaRateElementPrefab, contentTransform);
            element.SetData(itemRate);
        }
    }
}
