using UnityEngine;
using Zenject;
using UniRx;
public class AutoSaver : IInitializable
{
    [Inject] private SaveDataManager _saveDataManager;
    [Inject] private DatabaseLoader _databaseLoader;

    private bool _coolTime = false;

    public void Initialize()
    {
        _databaseLoader.OnTaskDone.Subscribe((_)=>
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.OnChangedItemValueWithSave.Subscribe(_ => Save());

            UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
            userEquipmentDB.OnAddEquipment.Subscribe(_ => Save());
            userEquipmentDB.OnRemoveEquipment.Subscribe(_ => Save());

            StageDB stageDB = DatabaseCenter.Get<StageDB>();
            stageDB.OnLastClearStageChanged.Subscribe(_ => Save());

            DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
            dailyDungeonDB.OnLastClearStageChanged.Subscribe(_ => Save());
        });
    }

    public void Save()
    {
        if(_coolTime) return;
        _saveDataManager.Save();
        _coolTime = true;

        Observable.NextFrame().Take(1).Subscribe(_ => _coolTime = false);
    }
}
