using UnityEngine;
using Zenject;

public class NemoLandActiveButton : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;
    public void OnOpenQuest()
    {
        GameObject popup = popupAgent.PushPopup("Popup/HalfEvent");
    }

}
