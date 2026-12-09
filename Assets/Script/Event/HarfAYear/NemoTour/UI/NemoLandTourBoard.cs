using UnityEngine;

public class NemoLandTourBoard : MonoBehaviour
{
    [SerializeField] private NemoLandTourElement[] boardElements;
    public NemoLandTourElement[] BoardElements
    {
        get { return boardElements; }
    }

    public void SetBoardElements(NemoLandTourSystem nemoLandTourSystem)
    {
        for (int i = 0; i < boardElements.Length; i++)
        {
            if (nemoLandTourSystem.BoardElementTable.TryGetValue(i, out var boardElement))
            {
                boardElements[i].SetElement(boardElement);
            }
        }
    }
}
