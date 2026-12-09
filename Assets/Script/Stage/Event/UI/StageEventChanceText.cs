using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StageEventChanceText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI chanceText;

    public void Awake()
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float value = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.EventSuccessRate).value1;
        if (chanceText.text != null && chanceText.text.Length > 1 && value > 0)
        {
            int currentValue = 0;
            //chageText에서 숫자를 찾아서, 추출
            string numberString = chanceText.text.Split('%')[0];
            if(int.TryParse(numberString, out currentValue))
            {
                chanceText.text = $"{currentValue}+{(int)value}%";
            }
            else
            {
                chanceText.text = $"{(int)value}%";
            };
        }
    }
}