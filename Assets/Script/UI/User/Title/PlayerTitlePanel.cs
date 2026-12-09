using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class PlayerTitlePanel : MonoBehaviour
{
    [SerializeField] private Image titleImage;
    public void SetTitle(int titleId)
    {
        PlayerTitleDB playerTitleDB = DatabaseCenter.Get<PlayerTitleDB>();
        Debug.Log("Setting title: " + titleId);
        titleImage.sprite = AddressableLoader.Load<Sprite>("Title/" + titleId.ToString());
    }
    public void SetTitle(PlayerFriendDB.PlayerFriendData friendData)
    {
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
        int titleId = userDataDB.GetCurrentTitleId(friendData.playerIndate);

        SetTitle(titleId);
    }

}