using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NemoPieceText : MonoBehaviour
{
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private TMPro.TextMeshProUGUI pieceText;

    public void SetNemo(int nemoId)
    {
        nemoIcon.SetId(nemoId, false);
    }

    public void SetPieceCount(int pieceCount)
    {
        pieceText.text = pieceCount.ToString();
    }
}
