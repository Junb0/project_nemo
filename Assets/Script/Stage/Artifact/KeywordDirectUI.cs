using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class KeywordDirectUI : MonoBehaviour, IPointerClickHandler
{
    private TextMeshProUGUI text;
    [Inject]
    private PopupAgent popupAgent;

    public void OnPointerClick(PointerEventData eventData)
    {
        if(text == null)
        {
            text = GetComponent<TextMeshProUGUI>();
        }
        int linkIndex = TMP_TextUtilities.FindIntersectingLink(
            text,
            eventData.position,
            eventData.pressEventCamera
        );

        if (linkIndex != -1)
        {
            TMP_LinkInfo linkInfo = text.textInfo.linkInfo[linkIndex];
            string linkId = linkInfo.GetLinkID();

            KeywordInfoDB keywordInfoDB = DatabaseCenter.Get<KeywordInfoDB>();
            if (keywordInfoDB.GetKeyword(int.Parse(linkId)) != null)
            {
                GameObject G = popupAgent.PushPopup("KeywordDetailPopup");
                G.GetComponent<KeywordDetailUI>().SetKeyword(int.Parse(linkId));
            }
        }
    }
}