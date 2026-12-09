using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
public class ArtifactObj : MonoBehaviour
{
    [SerializeField] private ArtifactPopupText artifactPopupText;

    [SerializeField] private TMP_Text artifactPrice;

    [SerializeField]private Button artifactButton;
    [SerializeField]private Button LockButton;


    public Subject<int> OnClickArtifactSubject = new Subject<int>();
    public Subject<int> OnClickLockSubject = new Subject<int>();
    private int artifactGrade;

    public int id;
    public int pos;

    public bool sold = false;



    public void OnClickArtifact()
    {
        OnClickArtifactSubject.OnNext(pos);
    }
    public void OnClickLock()
    {
        OnClickLockSubject.OnNext(pos);
    }
    public void SoldOut()
    {
        artifactButton.interactable = false;
        //artifactPopupText.SoldOut();
        LockButton.interactable = false;

    }
    public void Lock(bool check)
    {
        if(check)
        {
            LockButton.transform.GetChild(1).GetComponent<Image>().color = new Color(1,0,0,1f);
        }
        else
        {
            LockButton.transform.GetChild(1).GetComponent<Image>().color = new Color(1,1,1,1f);
        }
    }
}

