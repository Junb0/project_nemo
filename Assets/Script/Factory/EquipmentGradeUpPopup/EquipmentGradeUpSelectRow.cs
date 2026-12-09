using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentGradeUpSelectRow : MonoBehaviour
{
    private bool isSelected = false;
    public bool IsSelected { get { return isSelected; } }

    [SerializeField] private Button selectButton;
    [SerializeField] private Sprite deselectedImage;
    [SerializeField] private Sprite selectedImage;
    [SerializeField] private EquipmentGradeImage equipmentGradeImage;
    public void Start()
    {
        selectButton.onClick.AddListener(OnSelectButtonClicked);
    }

    public void SetGrade(int grade)
    {
        equipmentGradeImage.SetGrade(grade);
    }

    private void OnSelectButtonClicked()
    {
        isSelected = !isSelected;
        UpdateVisualState();
        // Notify parent popup or manager about the selection change
    }
    private void UpdateVisualState()
    {
        if (isSelected)
        {
            selectButton.image.sprite = selectedImage;
        }
        else
        {
            selectButton.image.sprite = deselectedImage;
        }
    }
}
