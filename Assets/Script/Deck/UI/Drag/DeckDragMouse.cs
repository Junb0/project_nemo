using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.EventSystems;
using UniRx;

public class DeckDragMouse : MonoBehaviour
{
    [SerializeField] private GraphicRaycaster graphicRaycaster;
    [SerializeField] private NemoIcon viewIcon;
    [SerializeField] private DeckFieldPointer deckFieldPointer;
    private int targetId;

    private NemoIcon currentNemoIcon;
    private DeckIcon currentDeckIcon;

    private DeckIcon dragInNemoIcon;

    private DeckFieldIcon currentDeckFieldIcon;

    public readonly Subject<NemoIcon> OnMouseUpSubject = new Subject<NemoIcon>();
    
    public Subject<(int main, int sub)> OnChangeNemoSubject = new Subject<(int main, int sub)>();

    public void Update()
    {
        MouseDown();


        MouseUp();

        if(viewIcon != null)
        {
            viewIcon.transform.position = Input.mousePosition;
        }
    }

    private void MouseDown()
    {
        if(Input.GetMouseButtonDown(0))
        {
            var ped = new PointerEventData(null);
            ped.position = Input.mousePosition;
            List<RaycastResult> results = new List<RaycastResult>();
            graphicRaycaster.Raycast(ped, results);
            if(results.Count > 0)
            {
                currentNemoIcon = results[0].gameObject.GetComponent<NemoIcon>();

                //덱 필드가 아닌 나머지 아이콘
                if(currentNemoIcon != null)
                {
                    viewIcon.SetId(currentNemoIcon.Id);
                    targetId = currentNemoIcon.Id;

                    currentDeckIcon = currentNemoIcon.GetComponent<DeckIcon>();
                }

                //덱 필드 안에 있는 아이콘 처리
                if(currentNemoIcon != null)
                {
                    if(currentNemoIcon.TryGetComponent<DeckFieldIcon>(out currentDeckFieldIcon))
                    {
                        deckFieldPointer.transform.position = currentNemoIcon.transform.position;
                        deckFieldPointer.SetTargetTransform(currentNemoIcon.transform);
                        deckFieldPointer.SetTargetNemo(currentNemoIcon.Id);
                        deckFieldPointer.gameObject.SetActive(true);

                        viewIcon.SetId(0);
                    }
                }
            }
            else
            {
                currentNemoIcon = null;
            } 
        }
    }

    private void MouseUp()
    {
        if(!Input.GetMouseButtonUp(0))
        {
            return;
        }
        var ped = new PointerEventData(null);
        ped.position = Input.mousePosition;
        List<RaycastResult> results = new List<RaycastResult>();
        graphicRaycaster.Raycast(ped, results);
        if(results.Count > 0)
        {
            dragInNemoIcon = results[0].gameObject.GetComponent<DeckIcon>();
        }
        else
        {
            dragInNemoIcon = null;
        } 

        //swap action
        if(currentDeckIcon != null && dragInNemoIcon != null)
        {
            NemoIcon dragInSlotNemoIcon = dragInNemoIcon.GetComponent<NemoIcon>();
            if(currentNemoIcon == dragInNemoIcon)
            {
                return;
            }

            int dragInSlotId = dragInSlotNemoIcon.Id;
            int currentSlotId = this.currentNemoIcon.Id;

            dragInSlotNemoIcon.SetId(currentSlotId);
            currentNemoIcon.SetId(dragInSlotId);
            OnChangeNemoSubject.OnNext((dragInSlotId, currentSlotId));
        }
        //regist action
        else if(currentDeckIcon == null && currentNemoIcon != null && dragInNemoIcon != null)
        {
            NemoIcon dragInSlotNemoIcon = dragInNemoIcon.GetComponent<NemoIcon>();
            dragInSlotNemoIcon.SetId(currentNemoIcon.Id);
        }

        if(currentDeckFieldIcon != null)
        {
            currentDeckFieldIcon.OnDrop();
        }

        deckFieldPointer.SetTargetNemo(0);
        deckFieldPointer.gameObject.SetActive(false);

        OnMouseUpSubject.OnNext(currentNemoIcon);

        currentNemoIcon = null;
        dragInNemoIcon = null;
        viewIcon.SetId(0);
    }
}
