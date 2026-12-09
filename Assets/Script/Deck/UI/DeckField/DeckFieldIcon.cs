using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class DeckFieldIcon : MonoBehaviour
{
    public Subject<DeckFieldIcon> OnDropSubject = new Subject<DeckFieldIcon>();

    public void OnDrop()
    {
        OnDropSubject.OnNext(this);
    }    
}
