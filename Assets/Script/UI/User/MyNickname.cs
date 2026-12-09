using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using BackEnd;
using UniRx;
using System;
public class MyNickname : MonoBehaviour, IDisposable
{
    public TextMeshProUGUI nicknameText;
    private CompositeDisposable _eventListener = new CompositeDisposable();

    private void Start()
    {
        nicknameText.text = Backend.UserNickName;
        _eventListener.Add(EventBroadcaster.GetSubject<ChangeNickName>()
            .Subscribe(nickname =>
            {
                nicknameText.text = nickname.newNickname;
            }));
    }
    public void Dispose()
    {
        _eventListener?.Dispose();
    }
}
public struct ChangeNickName
{
    public string newNickname;
    public ChangeNickName(string newNickname)
    {
        this.newNickname = newNickname;
    }
}