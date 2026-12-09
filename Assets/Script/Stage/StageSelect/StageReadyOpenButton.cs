using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StageReadyOpenButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI stageText;
    private StageReadyUI stageReadyUI;

    private int world;
    private int stage;

    public void SetData(StageReadyUI stageReadyUI, int world, int stage)
    {
        this.stageReadyUI = stageReadyUI;
        this.world = world;
        this.stage = stage;

        stageText.text = world + "-" + stage;
    }

    public void OnClick()
    {
        stageReadyUI.Open(world, stage);
    }
}
