using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageSelectUI : MonoBehaviour
{
    [SerializeField] private StageReadyOpenButton[] stageReadyOpenButtons;
    [SerializeField] private StageReadyUI stageReadyUI;

    public void Start()
    {
        SetWorld(1);
    }

    public void SetWorld(int world)
    {
        for(int i = 0; i < stageReadyOpenButtons.Length; i++)
        {
            stageReadyOpenButtons[i].SetData(stageReadyUI, world, i + 1);
        }
    }
}
