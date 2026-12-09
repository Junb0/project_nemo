using TMPro;
using UnityEngine;

public class VillageStatusTextRow : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI statusText;

    public void SetInfo(int id, int level)
    {
        VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();
        OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();

        VillageBuildLevelInfoData levelInfo = villageInfoDatabase.GetVillageBuildLevelInfoData(id, level);
        if (levelInfo != null)
        {
            levelText.text = $"Lv.{levelInfo.level}";
            statusText.text = outGameValueInfoDatabase.GetOutGameValueText(levelInfo.effect, levelInfo.effect_value);
        }
    }
}
