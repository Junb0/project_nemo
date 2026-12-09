using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class SeasonPassRewardIcon : MonoBehaviour
{
    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private Button getRewardButton;
    [SerializeField] private GameObject lockObject;

    public Subject<int> OnRewardSubject = new Subject<int>();

    private int id;
    private int count;
    private int buttonIndex = 0;

    public void SetReward(int buttonIndex, int id, int count)
    {
        this.buttonIndex = buttonIndex;
        this.id = id;
        this.count = count;
        itemIconUI.SetItem(id, count);
    }

    public void SetLock(bool isLock)
    {
        lockObject.SetActive(isLock);
        getRewardButton.interactable = !isLock;
    }

    public void SetCanReward(bool canReward)
    {
        getRewardButton.interactable = (canReward);
    }

    public void OnGetReward()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.AddPeice(id, count);
        OnRewardSubject.OnNext(buttonIndex);
    }
}
