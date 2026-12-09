using UnityEngine;
using System.Collections.Generic;
using Zenject;
using UniRx;    
using BackEnd;

public interface IRubyPassSystem
{
    ItemArgs GetActiveCost();
    bool IsCostEnoughForPass();
    List<ItemArgs> OnPurchasePass();

}

public class ArtifactCollectEventPass : IRubyPassSystem
{
    private Pass _pass;
    public Pass CurrentPass
    {
        get { return _pass; }
    }
    private Pass.Factory _passFactory;

    private ArtifactCollectEventSystem _artifactCollectEventSystem;

    public Subject<int> OnPointChanged = new Subject<int>();

    public ArtifactCollectEventPass(ArtifactCollectEventSystem artifactCollectEventSystem, Pass.Factory passFactory)
    {
        _passFactory = passFactory;
        _artifactCollectEventSystem = artifactCollectEventSystem;
        List<PassNodeData> passNodeDataList = TableManager.Get<PassNodeData>("Table/artifact_collect_event_pass");
        Pass.SaveData saveData = SaveDataManager.Instance.Get<Pass.SaveData>("artifact_collect_event_pass");

        List<PassNode> passNodes = new List<PassNode>();
        foreach (var node in passNodeDataList)
        {
            passNodes.Add(new PassNode(node));
        }
        _pass = _passFactory.Create(51, 1, passNodes, saveData);

        _artifactCollectEventSystem.OnArtifactApplied.Subscribe(artifactId =>
        {
            _pass.SetLevel(GetTotalLevel());
            OnPointChanged.OnNext(GetTotalPoint());
        });

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue.Where(x => x == 156).Subscribe(_ =>
        {
            _pass.SetLevel(GetTotalLevel());
            OnPointChanged.OnNext(GetTotalPoint());
        });

        Debug.Log($"ArtifactCollectEventPass initialized");
    }

    public int GetPointItemCount()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        int pointCount = (int)itemsDB.GetItem(156).value;
        return pointCount;
    }
    public int GetTotalLevel()
    {
        int points = _artifactCollectEventSystem.GetCollectPoint() + GetPointItemCount();
        return points / 100;
    }

    public int GetTotalPoint()
    {
        int points = _artifactCollectEventSystem.GetCollectPoint() + GetPointItemCount();
        return points;
    }


    public void SetLevel(int level)
    {
        _pass.SetLevel(level);
    }

    public ItemArgs GetActiveCost()
    {
        return new ItemArgs(28, 20000);
    }

    public bool IsCostEnoughForPass()
    {
        ItemArgs cost = GetActiveCost();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        int currentAmount = (int)itemsDB.GetItem(cost.id).value;
        return currentAmount >= cost.value;
    }

    public List<ItemArgs> OnPurchasePass()
    {
        ItemArgs cost = GetActiveCost();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(cost.id, -cost.value);

        _pass.ActivatePremium();
        _pass.ActivateAdvanced();

        Param param = new Param();
        param.Add("costId", cost.id);
        param.Add("costValue", cost.value);
        Backend.GameLog.InsertLogV2("AC_PurchasePass", param);

        return null;
    }
}
