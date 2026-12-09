using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Zenject;
using UniRx;

public class MyGuild : MonoBehaviour
{
    [SerializeField] private TMP_Text guildName;
    [SerializeField] private TMP_Text guildNotice;
    [SerializeField] private TMP_Text guildRank;
    [SerializeField] private TMP_Text guildMasterName;
    [SerializeField] private TMP_Text guildScore;

    public Subject<Unit> OnEnableSubject = new Subject<Unit>();
    [Inject] private PopupAgent popupAgent;
    public void LeaveGuild()
    { }

    public void OnEnable()
    {
        SetGuild();
    }
    public void SetGuild()
    {
        OnEnableSubject.OnNext(Unit.Default);
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        if (guildName != null)
            guildName.text = guildDB.myGuildData.guildName + "길드";
        if (guildNotice != null)
            guildNotice.text = guildDB.myGuildData.guildNotice;
        if (guildMasterName != null)
            guildMasterName.text = "마스터 : " + guildDB.myGuildData.guildMasterNickname;
        if (guildRank != null)
            guildRank.text = "길드 랭크 : " + guildDB.GetGuildRank().ToString() + "위";
        if (guildScore != null)
            guildScore.text = "총 점수 : " + guildDB.myGuildData.guildRadeScore.ToString();
    }
}
