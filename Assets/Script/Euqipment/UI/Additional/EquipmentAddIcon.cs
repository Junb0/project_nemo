using UnityEngine.UI;
using UnityEngine;

public class EquipmentAddIcon : MonoBehaviour
{
    [System.Serializable]
    public class AddOptionIcon
    {
        [SerializeField] private OutGameValueDatabase.OutGameValueType addOption;
        public OutGameValueDatabase.OutGameValueType AddOption { get { return addOption; } }
        [SerializeField] private Sprite[] icons;
        public Sprite[] Icons { get { return icons; } }
    }

    [SerializeField] private AddOptionIcon[] addOptionIcons;
    [SerializeField] private Image icon;

    public void SetAddOption(EquipmentOptionInfo optionInfo)
    {
        EquipAddOptionInfoDatabase equipAddOptionInfoDatabase = DatabaseCenter.Get<EquipAddOptionInfoDatabase>();
        (OutGameValueDatabase.OutGameValueType addOption, float value) = equipAddOptionInfoDatabase.GetAddOption(optionInfo.id, optionInfo.optionGrade);

        SetAddOption(addOption, optionInfo.optionGrade - 1);
    }

    public void SetAddOption(OutGameValueDatabase.OutGameValueType addOption, int level)
    {
        for(int i = 0; i < addOptionIcons.Length; i++)
        {
            if(addOptionIcons[i].AddOption == addOption)
            {
                if(level < 0 || level >= addOptionIcons[i].Icons.Length)
                {
                    Debug.LogError("Invalid level: " + level);
                    return;
                }
                icon.sprite = addOptionIcons[i].Icons[level];
                return;
            }
        }
        // Debug.LogError("AddOption not found: " + addOption);
    }
}
