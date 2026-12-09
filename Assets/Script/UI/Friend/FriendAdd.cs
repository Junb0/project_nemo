using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FriendAdd : MonoBehaviour
{
    [SerializeField] private UserPanel[] UserPanel;
    [SerializeField] private TMP_InputField SearchInputField;
    void OnEnable()
    {
        //Backend.RandomInfo.SetRandomData(RandomType.User, "7b5e1380-ebf2-11ee-8301-a746cf2ae59b", Random.Range(0, 1000000));
        //SendQueue.Enqueue(Backend.RandomInfo.GetRandomData, RandomType.User, 
        // "7b5e1380-ebf2-11ee-8301-a746cf2ae59b", Random.Range(0, 1000000), 5, 3, (callback) => UserPanelInit(callback));
    }
    public void SearchUser()
    { }
    void AddFriend(GameObject userPanel, string indate)
    { }

}
