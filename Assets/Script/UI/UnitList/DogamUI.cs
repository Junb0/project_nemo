using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DogamUI : MonoBehaviour
{
    [SerializeField] private GameObject nemoObject;
    [SerializeField] private GameObject artifactObject;
    [SerializeField] private GameObject deckObject;
    [SerializeField] private GameObject collectObject;

    public void OnEnable()
    {
        nemoObject.SetActive(true);
        artifactObject.SetActive(false);
        deckObject.SetActive(false);
        collectObject.SetActive(false);
    }

    public void OnClickNemo()
    {
        nemoObject.SetActive(true);
        artifactObject.SetActive(false);
        deckObject.SetActive(false);
        collectObject.SetActive(false);
    }

    public void OnClickCollect()
    {
        nemoObject.SetActive(false);
        artifactObject.SetActive(false);
        deckObject.SetActive(false);
        collectObject.SetActive(true);
    }
}
