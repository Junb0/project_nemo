using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NemoLandTourElement : MonoBehaviour
{
    public enum TileType
    {
        Big,
        Horizontal,
        Vertical,
    }
    [SerializeField] private ItemIconUI itemIcon;
    [SerializeField] private TextMeshProUGUI itemAmountText;

    [SerializeField] private Image tileImage;
    [SerializeField] private Sprite[] itemTileImage;
    [SerializeField] private Sprite[] effectTileImage;

    [SerializeField] private TileType tileType;

    [SerializeField] private Image addDiceImage;
    [SerializeField] private Image addImage;
    [SerializeField] private Image backImage;
    [SerializeField] private Image skipImage;

    private NemoLandTourSystem.BoardElement currentBoardElement;
    public NemoLandTourSystem.BoardElement CurrentBoardElement => currentBoardElement;
    public void SetElement(NemoLandTourSystem.BoardElement boardElement)
    {
        currentBoardElement = boardElement;
        itemIcon.gameObject.SetActive(false);
        itemAmountText.gameObject.SetActive(false);
        addDiceImage.gameObject.SetActive(false);
        backImage.gameObject.SetActive(false);
        skipImage.gameObject.SetActive(false);
        addImage.gameObject.SetActive(false);
        switch (boardElement.type)
        {
            case NemoLandTourSystem.BoardType.Item:
                itemIcon.gameObject.SetActive(true);
                itemAmountText.gameObject.SetActive(true);
                itemIcon.SetItem(boardElement.item_id, boardElement.item_amount);
                itemAmountText.text = boardElement.item_amount.ToString();
                if(tileType != TileType.Big)
                    tileImage.sprite = itemTileImage[(int)tileType - 1];
                break;
            case NemoLandTourSystem.BoardType.AddDice:
                if(tileType != TileType.Big)
                    tileImage.sprite = effectTileImage[(int)tileType - 1];
                addDiceImage.gameObject.SetActive(true);
                itemAmountText.gameObject.SetActive(true);
                itemAmountText.text = "주사위 +" + boardElement.item_amount.ToString();
                break;
            case NemoLandTourSystem.BoardType.Back:
            
                if(tileType != TileType.Big)
                    tileImage.sprite = effectTileImage[(int)tileType - 1];
                backImage.gameObject.SetActive(true);
                itemAmountText.gameObject.SetActive(true);
                itemAmountText.text = "뒤로 " + boardElement.item_amount.ToString() + "칸";
                break;
            case NemoLandTourSystem.BoardType.Skip:
                if(tileType != TileType.Big)
                    tileImage.sprite = effectTileImage[(int)tileType - 1];
                skipImage.gameObject.SetActive(true);
                itemAmountText.gameObject.SetActive(true);
                itemAmountText.text = "즉시 완주";
                break;
            case NemoLandTourSystem.BoardType.Add:
                if(tileType != TileType.Big)
                    tileImage.sprite = effectTileImage[(int)tileType - 1];
                addImage.gameObject.SetActive(true);
                itemAmountText.gameObject.SetActive(true);
                itemAmountText.text = boardElement.item_amount.ToString();
                itemAmountText.text = "앞으로 " + boardElement.item_amount.ToString() + "칸";
                break;
        }
    }
}
