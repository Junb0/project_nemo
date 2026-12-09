using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MissionsButton : MonoBehaviour
{
    
    private Button _button;
    
    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(() =>
        {
        });
    }
}