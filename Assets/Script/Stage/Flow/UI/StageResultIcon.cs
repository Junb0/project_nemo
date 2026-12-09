using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class StageResultIcon : MonoBehaviour
{
    [SerializeField]
    private Image iconImage;
    [SerializeField]
    private Image leftSideImage;
    [SerializeField]
    private Image rightSideImage;

    [SerializeField]
    private TMP_Text worldText;
    [SerializeField]
    private TMP_Text messageText;

    public void Init(bool win)
    {
        if (win)
        {
            iconImage.sprite = AddressableLoader.GetSprite("Sprite/Result/WinIcon");
            leftSideImage.sprite = AddressableLoader.GetSprite("Sprite/Result/WinIcon2");
            leftSideImage.rectTransform.sizeDelta = leftSideImage.sprite.rect.size;
            rightSideImage.sprite = AddressableLoader.GetSprite("Sprite/Result/WinIcon1");
            rightSideImage.rectTransform.sizeDelta = rightSideImage.sprite.rect.size;
            if (NormalStageSystem.STAGE_TYPE == StageType.STAGE)
            {
                if (NormalStageSystem.GetStageWorld() < 1000)
                {
                    worldText.text = "월드 " + NormalStageSystem.GetStageWorld() + " - " + NormalStageSystem.GetStageLevel();
                }
                else if (NormalStageSystem.GetStageWorld() == 1100)
                {
                    worldText.text = "길드 레이드";
                }
                else
                {
                    worldText.text = "이벤트 스테이지";
                }
            }
            else
            {
                worldText.text = "";
            }
            messageText.text = "승리";
        }
        else
        {
            iconImage.sprite = AddressableLoader.GetSprite("Sprite/Result/FailIcon");
            leftSideImage.sprite = AddressableLoader.GetSprite("Sprite/Result/FailIcon2");
            leftSideImage.rectTransform.sizeDelta = leftSideImage.sprite.rect.size;
            rightSideImage.sprite = AddressableLoader.GetSprite("Sprite/Result/FailIcon1");
            rightSideImage.rectTransform.sizeDelta = rightSideImage.sprite.rect.size;
            if (NormalStageSystem.STAGE_TYPE == StageType.STAGE)
            {
                if (NormalStageSystem.GetStageWorld() < 1000)
                {
                    worldText.text = "월드 " + NormalStageSystem.GetStageWorld() + " - " + NormalStageSystem.GetStageLevel();
                }
                else
                {
                    worldText.text = "이벤트 스테이지";
                }
            }
            else
            {
                worldText.text = "";
            }
            messageText.text = "패배";
        }
    }

}