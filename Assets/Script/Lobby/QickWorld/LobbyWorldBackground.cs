using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UniRx;
public class LobbyWorldBackground : MonoBehaviour
{
    [SerializeField] private Sprite[] worldBackgrounds;
    [SerializeField] private Sprite[] hardModeBackgrounds;
    [SerializeField] private Image backgroundImage;

    [SerializeField] private QuickWorldButton quickWorldButton;

    private void Start()
    {
        quickWorldButton.OnChangeTargetStage.Subscribe(worldStage =>
        {
            SetBackground(worldStage.world, quickWorldButton.IsHardMode);
        }).AddTo(this);

        quickWorldButton.OnChangeDifficulty.Subscribe(isHardMode =>
        {
            SetBackground(quickWorldButton.TargetWorld, isHardMode);
        }).AddTo(this);
    }
    public void SetBackground(int world, bool isHardMode)
    {
        if (world - 1 < 0 || world - 1 >= worldBackgrounds.Length)
        {
            Debug.LogError("World Background Error");
            return;
        }
        if(isHardMode)
        {
            backgroundImage.sprite = hardModeBackgrounds[world - 1];
        }
        else
        {
            backgroundImage.sprite = worldBackgrounds[world - 1];
        }
    }
}
