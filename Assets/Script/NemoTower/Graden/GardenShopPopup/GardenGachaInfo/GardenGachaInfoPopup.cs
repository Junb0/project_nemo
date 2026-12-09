using UnityEngine;

public class GardenGachaInfoPopup : MonoBehaviour
{
    [SerializeField] private GardenGachaInfoPopupElement elementPrefab;
    [SerializeField] private Transform content;

    public void Start()
    {
        GardenGachaInfoDatabase gardenGachaInfoDatabase = DatabaseCenter.Get<GardenGachaInfoDatabase>();
        foreach (var info in gardenGachaInfoDatabase.GetGardenGachaInfos())
        {
            GardenGachaInfoPopupElement element = Instantiate(elementPrefab, content);
            element.SetGachaInfo(info);
        }
    }
}
