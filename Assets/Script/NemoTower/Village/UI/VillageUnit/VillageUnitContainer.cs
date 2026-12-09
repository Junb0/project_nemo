using UnityEngine;

public class VillageUnitContainer : MonoBehaviour
{
    
    [SerializeField] private VillageUnitImage unitImagePrefab;
    [SerializeField] private Transform unitImageParent;

    [SerializeField] private Transform[] unitStopPositions;

    public void Start()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int[] ids = userNemoDB.GetHasNemoIds();

        foreach (var unitId in ids)
        {
            VillageUnitImage unitImage = Instantiate(unitImagePrefab, unitImageParent);
            unitImage.SetUnitImage(unitId);
            unitImage.SetPathPoints(unitStopPositions);
        }
    }
}
