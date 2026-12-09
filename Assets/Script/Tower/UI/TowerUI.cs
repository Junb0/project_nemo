using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class TowerUI : MonoBehaviour
{
    [Inject] DiContainer container;
    [SerializeField] private TowerPanelUI contentObject;
    [SerializeField] private Transform contentParent;
    public void Start()
    {
        TowerInfoDataBase towerDB = DatabaseCenter.Get<TowerInfoDataBase>();
        for (int i = towerDB.GetTowerCount() - 1; i >= 0; i--)
        {
            TowerPanelUI panel = Instantiate(contentObject, contentParent);
            panel.Init((i + 1).ToString());
            panel.gameObject.SetActive(true);
            container.Inject(panel);
        }
        TowerDB TDB = DatabaseCenter.Get<TowerDB>();
        contentParent.GetComponent<RectTransform>().anchoredPosition = Vector3.up * 250 * (towerDB.GetTowerCount() - TDB.GetTowerLastClearFloor()-2);
    }
}