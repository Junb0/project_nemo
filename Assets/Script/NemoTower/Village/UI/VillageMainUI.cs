using UnityEngine;
using Zenject;

public class VillageMainUI : MonoBehaviour
{
    [SerializeField] private VillageBuildingElement[] buildingElements;
    public VillageBuildingElement[] BuildingElements => buildingElements;
    [SerializeField] private GameObject villageBuildPopupPrefab;

    [Inject] private PopupAgent popupAgent;
    [SerializeField] private ItemCountText[] itemCountTexts;

    private void Start()
    {
        for (int i = 0; i < buildingElements.Length; i++)
        {
            buildingElements[i].Setup(i + 1);
            buildingElements[i].OnDetailClicked += OnDetailClicked;
        }

        for(int i = 0; i < itemCountTexts.Length; ++i)
        {
            itemCountTexts[i].SetItem(301 + i);
        }
    }

    private void OnDetailClicked(int id)
    {
        GameObject popupObj = popupAgent.PushPopupPrefab(villageBuildPopupPrefab);
        VillageBuildPopup popup = popupObj.GetComponent<VillageBuildPopup>();
        if (popup != null)
            popup.Setup(id);
    }
}
