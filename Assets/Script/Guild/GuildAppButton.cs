using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Zenject;
using UnityEngine.SceneManagement;
using UniRx;

public class GuildAppButton : MonoBehaviour
{
    [SerializeField] private MyGuild myGuild;
    public void Awake()
    {
        myGuild.OnEnableSubject.Subscribe(_ => { Init();}).AddTo(this);
    }
    private void Init()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        if (guildDB.myGuildUser.userPosition != "master")
        {
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);
        }
    }
}