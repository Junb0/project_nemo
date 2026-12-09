using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class VillageBuildingElement : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Button detailButton;
    public Button DetailButton => detailButton;

    [SerializeField] private VillageBuildingStateUI stateUI;
    [SerializeField] private GameObject canLevelUpUI;

    public int Id { get; private set; }

    public event Action<int> OnDetailClicked;

    private CompositeDisposable disposables = new CompositeDisposable();

    public void Start()
    {
        CheckCost();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();   
        disposables.Add(itemsDB.OnChangedItemValue
            .Subscribe(_ => CheckCost()));
    }

    public void CheckCost()
    {
        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        if (villageDB.IsEnoughLevelUpCost(Id) && !villageDB.IsBuilding(Id))
        {
            canLevelUpUI.SetActive(true);
        }
        else
        {
            canLevelUpUI.SetActive(false);
        }
    }

    public void Setup(int id)
    {
        Id = id;

        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();

        VillageBuildSaveData saveData = villageDB.GetVillageBuildSaveData(id);
        if (saveData != null)
        {
            if (levelText != null)
                levelText.text = $"Lv.{saveData.level}";
        }

        VillageBuildInfoData infoData = villageInfoDatabase.GetVillageBuildInfoData(id);
        if (nameText != null && infoData != null)
            nameText.text = infoData.name;

        detailButton.onClick.RemoveAllListeners();
        detailButton.onClick.AddListener(() => OnDetailClicked?.Invoke(Id));

        villageDB.OnVillageBuildLevelUp
            .Where(upgradedId => upgradedId == Id)
            .Subscribe(_ =>
            {
                VillageBuildSaveData updatedSaveData = villageDB.GetVillageBuildSaveData(Id);
                if (updatedSaveData != null && levelText != null)
                {
                    levelText.text = $"Lv.{updatedSaveData.level}";
                }
            })
            .AddTo(disposables);

        if (stateUI != null)
        {
            stateUI.SetId(Id);
        }
    }

    private void OnDestroy()
    {
        disposables.Dispose();
    }
}
