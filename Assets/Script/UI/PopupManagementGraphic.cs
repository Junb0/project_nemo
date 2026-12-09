using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class PopupManagementGraphic : PopupManagement
{
    [Inject] private DiContainer container;
    
    public void PushPopupPrefab(GameObject prefab)
    {
        Transform firstChild = transform.GetChild(0);
        GameObject popup = container.InstantiatePrefab(prefab, firstChild);
        PushPopup(popup);    
    }

    public override void PushPopup(GameObject popup, bool isActiveButton = true, bool isActiveBackSpace = true)
    {
        base.PushPopup(popup, isActiveButton, isActiveBackSpace);

        ChangeGraphic();
        SetActiveBackButton(isActiveButton);
    }

    public void PushPopup(GameObject popup)
    {
        base.PushPopup(popup);

        ChangeGraphic();
        SetActiveBackButton(true);
    }

    public void Update()
    {
        
        if(popupStack.Count > 0 && popupStack.Peek().isActiveBackSpace)
        {
            if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace))
            {
                if(popupStack.Count > 0)
                {
                    ClosePopup();
                }
            }
        }
    }

    public override void ClosePopup()
    {
        base.ClosePopup();

        ChangeGraphic();
        if(popupStack.Count > 0)
        {
            SetActiveBackButton(popupStack.Peek().isActiveButton);
        }
        else
        {
            SetActiveBackButton(true);
        }
    }

    private void ChangeGraphic()
    {
        // graphicImage.sprite = popupStack.Count > 0 ? enableSprite : disableSprite;
    }

    public void SetActiveBackButton(bool isActive)
    {
        // graphicImage.gameObject.SetActive(isActive);
    }
}
