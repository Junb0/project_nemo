using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;

public class InventoryTab : MonoBehaviour
{
    [SerializeField] private int category;
    [SerializeField] private Button button;
    [SerializeField] private Inventory inventory;
    private InventoryTab[] otherTabs;
    public void Awake()
    {
        otherTabs = transform.parent.GetComponentsInChildren<InventoryTab>();
        otherTabs = otherTabs.Where(x => x != this).ToArray();
    }

    public void OnEnable()
    {
        if(category == 1)
        {
            OnClick();
        }
    }

    public void OnClick()
    {
        inventory.SetCategory(category);

        foreach (InventoryTab tab in otherTabs)
        {
            tab.SetInteractable(true);
        }

        SetInteractable(false);
    }

    public void SetInteractable(bool interactable)
    {
        button.interactable = interactable;
    }
}
