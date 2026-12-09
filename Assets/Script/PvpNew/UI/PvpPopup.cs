using UnityEngine;
using UnityEngine.UI;
using Zenject;
public class PvpPopup : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private string popupAddress;

    public void ShowMessage()
    {
        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
        if (!newPvpDB.PvpTime())
        {
            popupAgent.ShowMessage("점검시간입니다.");
            return;
        }
        popupAgent.PushPopup(popupAddress);
    }
}