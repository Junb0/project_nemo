using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DisplayUnitInformation : MonoBehaviour
{
    [SerializeField]
    private Image unitImage;

    [SerializeField]
    private Star unitStar;

    [SerializeField]
    private TextMeshProUGUI unitName;

    [SerializeField]
    private TextMeshProUGUI unitLevel;

    [SerializeField]
    private TextMeshProUGUI unitDamage;

    [SerializeField]
    private TextMeshProUGUI unitDescription;

    [SerializeField]
    private TextMeshProUGUI[] unitStats;

    public void Initialize(int id)
    {
        this.Initialize(id, 1);
    }

    public void Initialize(int id, int level)
    {
        NemoInfoDatabase database = DatabaseCenter.Get<NemoInfoDatabase>();

        NemoInfoDatabase.NemoInfoData nemoInfoData = database.GetNemoInfo(id);
        NemoInfoDatabase.NemoStatData nemoStatData = database.GetNemoDefaultStat(id);

        unitImage.sprite = AddressableLoader.GetSprite(nemoInfoData.image);
        unitName.text = nemoInfoData.name;
        unitLevel.text = level.ToString();
        unitDamage.text = nemoStatData.damage.ToString();
        unitDescription.text = nemoInfoData.description;
        unitStar.SetNemo(id);

        // iterate each variables of namoStatData and set the value to the UI using Reflecions
        for (int i = 0; i < unitStats.Length; ++i)
        {
            string statName = unitStats[i].gameObject.name;
            FieldInfo statField = typeof(NemoInfoDatabase.NemoStatData).GetField(statName);
            string statValue = statField.GetValue(nemoStatData).ToString();
            unitStats[i].text = statValue;
        }
    }
}
