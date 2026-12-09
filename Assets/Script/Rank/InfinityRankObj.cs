using TMPro;
using UnityEngine;

public class InfinityRankObj : RankObj
{
    [SerializeField] private TextMeshProUGUI textWave;
    [SerializeField] private TextMeshProUGUI textScore;

    public void SetResult(long result)
    {
        int wave  = (int)(result / 10_000_000L);
        int score = (int)(result % 10_000_000L);
        textWave.text  = wave.ToString();
        textScore.text = score.ToString();
    }
}
