using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class NemoLandTourDiceUI : MonoBehaviour
{
    [SerializeField] private Sprite[] diceSprites;
    [SerializeField] private Image diceImage;
    [SerializeField] private TextMeshProUGUI diceText;

    public void Roll(int diceRoll, float rollDuration)
    {
        Sequence rollSequence = DOTween.Sequence();
        rollSequence.Append(diceImage.transform.DORotate(new Vector3(0, 0, 360), rollDuration, RotateMode.FastBeyond360).SetLoops(3, LoopType.Restart));
        rollSequence.AppendCallback(() =>
        {
            diceImage.sprite = diceSprites[diceRoll - 1];
            diceText.text = diceRoll.ToString();
        });
        rollSequence.Play();
    }
}
