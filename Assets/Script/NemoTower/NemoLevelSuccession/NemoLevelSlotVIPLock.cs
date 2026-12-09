using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NemoLevelSlotVIPLock : MonoBehaviour
{
    [SerializeField] private NemoLevelSuccessionSlot slot;
    [SerializeField] private GameObject lockObject;
    [SerializeField] private Button targetButton;

    public void SetLock(bool isLock)
    {
        lockObject.SetActive(isLock);
        targetButton.interactable = !isLock;
        
        if (isLock)
        {
        }
        else
        {
            slot.RestoreUI();
        }
    }
}
