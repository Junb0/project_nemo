using UnityEngine;
using TMPro;

public class AnotherStoryStageInfoGroup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI storyText;
    [SerializeField] private TextMeshProUGUI effectText;

    public void SetAnotherStoryThemaInfo(AnotherStoryThemaInfoDatabase.AnotherStoryInfo anotherStoryInfo)
    {
        storyText.text = anotherStoryInfo.intro;
        effectText.text = anotherStoryInfo.chapter_special;
    }    
}
