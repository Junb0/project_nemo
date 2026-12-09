using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class URLButton : MonoBehaviour
{
    [SerializeField] private string url = "https://example.com"; // Default URL

    public void OnClick()
    {
        // Open the URL in the default web browser
        Application.OpenURL(url);
    }
}
