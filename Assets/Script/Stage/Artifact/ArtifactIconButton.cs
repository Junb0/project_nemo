using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ArtifactIconButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private ArtifactPopupText popup;
    [SerializeField] private float size = 1;
    [SerializeField] private PopupAgent popupAgent;

    private int id;
    private EnchantType enchantType;

    public void SetId(int id, EnchantType enchantType)
    {
        this.id = id;
        this.enchantType = enchantType;
    }

    public ArtifactPopupText GetPopup()
    {
        if (popup == null)
        {
            popupAgent.PushPopupAddress("UI/StageArtifactCardPopupUI");
            //popup.transform.localScale = Vector3.one * size;
        }
        return popup;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(id < 500)
            return;
        
        
        ArtifactPopupText popup = popupAgent.PushPopup("UI/StageArtifactCardPopupUI").GetComponent<ArtifactPopupText>();
        ArtifactInfoDB artifactDB = DatabaseCenter.Get<ArtifactInfoDB>();
        ArtifactInfoDB.Artifact artifact = artifactDB.ArtifactDic[id];

        popup.SetArtifact(artifact, enchantType);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
    }
}
