using UnityEngine;

public class HourGlassText : MonoBehaviour
{
    [SerializeField] private DungeonKeyCount dungeonKeyCount;

    public void OnEnable()
    {   
        SetMaxCount();
    }

    public void SetMaxCount()
    {
        int defaultMax = 100;
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float maxAdd = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.HourglassMaxCountUp).value1;
        int count = (int)(defaultMax + maxAdd);
        dungeonKeyCount.SetMaxKeyCount(count);
    }
}
