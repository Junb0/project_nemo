using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class PunchEarnMouse : MonoBehaviour
{
    public Subject<PunchEarnObject> OnHitEvent = new Subject<PunchEarnObject>();
    private bool isPunchActive = false;
    
    public void SetPunchActive(bool isActive)
    {
        isPunchActive = isActive;
    }

    public void Update()
    {
        if(isPunchActive)
        {
            if(Input.GetMouseButtonDown(0)) 
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit2D[] hits = Physics2D.GetRayIntersectionAll (ray, Mathf.Infinity);
                foreach (var hit in hits) 
                {
                    if(hit.transform.gameObject.TryGetComponent<PunchEarnObject>(out PunchEarnObject punchEarnObject))
                    {
                        punchEarnObject.Hit();
                        OnHitEvent.OnNext(punchEarnObject);
                    }
                }
            }
        }
    }
}
