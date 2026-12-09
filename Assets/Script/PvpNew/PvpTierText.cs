using UnityEngine;
using TMPro;
using Zenject;

public class PvpTierText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tierText;
    [Inject] private PvpRankSystem pvpRankSystem;

    [Inject]
    private void Construct()
    {
        SetTier();
    }
    public void SetTier()
    {
        tierText.text = pvpRankSystem.GetMyTierData().name;
    }
}

    