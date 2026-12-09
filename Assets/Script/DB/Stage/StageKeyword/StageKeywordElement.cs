using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class StageKeywordElement : MonoBehaviour
{
    [SerializeField]
    private TMP_Text keywordText;
    [SerializeField]
    private Image image;
    public void SetKeywordText(int keyword, int level = -1)
    {
        keywordText.text = level >= 0 ? level.ToString() : "";
        image.sprite = AddressableLoader.Load<Sprite>("Keyword/"+keyword.ToString());
    }
}