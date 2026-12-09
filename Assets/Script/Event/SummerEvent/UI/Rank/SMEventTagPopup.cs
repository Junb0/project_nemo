using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SMEventTagPopup : MonoBehaviour
{
    [SerializeField] private Button[] buttons;

    [SerializeField] private GameObject[] indexes;

    public void Start()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            buttons[i].onClick.AddListener(() => OnClick(index));
        }
    }

    public void OnEnable()
    {
        // 기본적으로 첫 번째 버튼을 활성화
        OnClick(0);
    }
    private void OnClick(int index)
    {
        for (int i = 0; i < indexes.Length; i++)
        {
            indexes[i].SetActive(i == index);
        }

        for(int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = i != index;
        }
    }
}
