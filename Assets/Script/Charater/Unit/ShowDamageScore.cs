using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShowDamageScore : MonoBehaviour
{
    Namo namo;
    TextMeshPro text;
    public void Start()
    {
        text = GetComponent<TextMeshPro>();
        namo = transform.parent.GetComponent<Namo>();
        text.text = namo.GetDamageScore().ToString();
    }
    public void Update()
    {
        text.text = namo.GetDamageScore().ToString();
    }
}
