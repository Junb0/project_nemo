using TMPro;
using UnityEngine;

public class VillageBuildingStateUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI buildingTimeText;

    private int villageId = -1;
    public void SetId(int id)
    {
        villageId = id;

    }

    public void Update()
    {
        if(villageId == -1)
        {
            return;
        }
        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        if (villageDB.IsBuilding(villageId))
        {
            if(villageDB.IsEnougthTime(villageId))
            {
                buildingTimeText.text = "건축 완료!";
            }
            else
            {
                buildingTimeText.text = "건축중: " + (villageDB.GetLeftTime(villageId)).ToString("hh\\:mm\\:ss");
            }
        }
        else
        {
            buildingTimeText.text = string.Empty;
        }
    }
}
