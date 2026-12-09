using Zenject;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;
using UniRx;
public class GuildSupportButton : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private NemoIcon nemoIcon;
    [Inject]
    public GuildSupportButton Construct()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        nemoIcon.SetId(guildDB.GetSupportDeckIndex());
        guildDB.OnSupportDeckChanged.Subscribe(_ =>
        {
            nemoIcon.SetId(guildDB.GetSupportDeckIndex());
        }).AddTo(this);
        return this;
    }
    public void OnClickSupport()
    {
        GameObject G = popupAgent.PushPopup("Popup/NemoSelect");
        NemoSelectList nemoSelectList = G.GetComponent<NemoSelectList>();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int[] nemoIds = userNemoDB.GetHasNemoIds();

        nemoSelectList.OpenPopup(nemoIds, (selectedNemoId) =>
        {
            GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
            OnSelect(selectedNemoId);
        });
    }
    public void OnSelect(int selectedNemoId)
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        guildDB.SetSupportDeck(selectedNemoId);
    }
}