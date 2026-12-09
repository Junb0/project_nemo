using System.Collections.Generic;
using Zenject;
using UniRx;
using System.Numerics;
using BackEnd;

public class LevelPassSystem : IInitializable
{
    public enum PassType
    {
        level,
        stage,
    }
    private Pass _pass;
    public Pass CurrentPass
    {
        get { return _pass; }
    }
    private Pass _world2Pass;
    public Pass World2Pass
    {
        get { return _world2Pass; }
    }

    private Pass _world3Pass;
    public Pass World3Pass
    {
        get { return _world3Pass; }
    }

    private Pass _world4Pass;
    public Pass World4Pass
    {
        get { return _world4Pass; }
    }
    [Inject] private SaveDataManager _saveDataManager;
    [Inject] private Pass.Factory _passFactory;


    [System.Serializable]
    public class PassSaveData
    {
        public bool isWorld3 = false;
    }

    [System.Serializable]
    public class PassSaveDataWorld4
    {
        public bool isWorld4 = false;
    }
    public void Initialize()
    {
        List<PassNodeData> passNodeDataList = TableManager.Get<PassNodeData>("Table/stage_pass");
        Pass.SaveData saveData = _saveDataManager.Get<Pass.SaveData>("stage_pass");

        List<PassNode> passNodes = new List<PassNode>();
        foreach (var node in passNodeDataList)
        {
            passNodes.Add(new PassNode(node));
        }
        _pass = _passFactory.Create(51, 1, passNodes, saveData);

        _pass.LinkRedDot("LevelPass");

        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        SetWorldPassLevel(_pass, 1);
        stageDB.OnLastClearStageChanged.Subscribe(stageId =>
        {
            SetWorldPassLevel(_pass, 1);
        });

        List<PassNodeData> world2PassNodeDataList = TableManager.Get<PassNodeData>("Table/stage_pass_world2");
        Pass.SaveData saveDataWorld2 = _saveDataManager.Get<Pass.SaveData>("stage_pass_world2");

        List<PassNode> passNodesWorld2 = new List<PassNode>();
        foreach (var node in world2PassNodeDataList)
        {
            passNodesWorld2.Add(new PassNode(node));
        }
        _world2Pass = _passFactory.Create(52, 1, passNodesWorld2, saveDataWorld2);
        _world2Pass.LinkRedDot("World2Pass");
            SetWorldPassLevel(_world2Pass, 2);
        stageDB.OnLastClearStageChanged.Subscribe(stageId =>
        {
            SetWorldPassLevel(_world2Pass, 2);
        });

        List<PassNodeData> world3PassNodeDataList = TableManager.Get<PassNodeData>("Table/stage_pass_world3");
        Pass.SaveData saveDataWorld3 = _saveDataManager.Get<Pass.SaveData>("stage_pass_world3");

        List<PassNode> passNodesWorld3 = new List<PassNode>();
        foreach (var node in world3PassNodeDataList)
        {
            passNodesWorld3.Add(new PassNode(node));
        }
        _world3Pass = _passFactory.Create(53, 1, passNodesWorld3, saveDataWorld3);
        _world3Pass.LinkRedDot("World3Pass");
            SetWorldPassLevel(_world3Pass, 3);
        stageDB.OnLastClearStageChanged.Subscribe(stageId =>
        {
            SetWorldPassLevel(_world3Pass, 3);
        });

        ParseWorld3();

        List<PassNodeData> world4PassNodeDataList = TableManager.Get<PassNodeData>("Table/stage_pass_world4");
        Pass.SaveData saveDataWorld4 = _saveDataManager.Get<Pass.SaveData>("stage_pass_world4");

        List<PassNode> passNodesWorld4 = new List<PassNode>();
        foreach (var node in world4PassNodeDataList)
        {
            passNodesWorld4.Add(new PassNode(node));
        }
        _world4Pass = _passFactory.Create(54, 1, passNodesWorld4, saveDataWorld4);
        _world4Pass.LinkRedDot("World4Pass");
            SetWorldPassLevel(_world4Pass, 4);
        stageDB.OnLastClearStageChanged.Subscribe(stageId =>
        {
            SetWorldPassLevel(_world4Pass, 4);
        });

        ParseWorld4();
    }

    public void ParseWorld3()
    {
        PassSaveData passSaveData = SaveDataManager.Instance.Get<PassSaveData>("W3Pass");
        if(passSaveData.isWorld3 == false)
        {
            if(_world3Pass.IsAdvancedActivated)
            {
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                ItemArgs cost = GetWorld3PassCost();
                itemsDB.AddItem(cost.id, -cost.value);
                Param param = new Param();
                param.Add("purchase_world3_pass_login");
                Backend.GameLog.InsertLogV2("purchase_other", param);
            }

            passSaveData.isWorld3 = true;
        }
    }

    public void ParseWorld4()
    {
        PassSaveDataWorld4 passSaveData = SaveDataManager.Instance.Get<PassSaveDataWorld4>("W4Pass");
        if(passSaveData.isWorld4 == false)
        {
            if(_world4Pass.IsAdvancedActivated)
            {
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                ItemArgs cost = GetWorld4PassCost();
                itemsDB.AddItem(cost.id, -cost.value);
                Param param = new Param();
                param.Add("purchase_world4_pass_login");
                Backend.GameLog.InsertLogV2("purchase_other", param);
            }

            passSaveData.isWorld4 = true;
        }
    }

    public void SetWorldPassLevel(Pass pass, int world)
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        (int world, int stage) stageData = stageDB.GetLastClearWorldAndStage();

        float ratio = 1f;

        if(world <= 2)
        {
            ratio = 3.3f;
        }

        if(stageData.world == world)
        {
            if(world <= 2)
            {
                int maxStage = StageDB.MAX_STAGE_PER_WORLD[world - 1];
                if(stageData.stage >= maxStage)
                {
                    pass.SetLevel(100);
                }
                else
                {
                    pass.SetLevel((int)(stageData.stage * ratio));
                }
            }
            else
            {
                pass.SetLevel(stageData.stage);
            }
        }
        else if (stageData.world > world)
        {
            pass.SetLevel(100);
        }
        else
        {
            pass.SetLevel(0);
        }
    }
    
    public void InitExp(Pass targetPass, int targetLevel)
    {
        int expDiscount = targetLevel - targetPass.CurrentLevel;
        if (expDiscount > 0)
        {
            targetPass.AddExp(expDiscount);
        }
    }

    public void BuyPass(PassType passType)
    {
        _pass.ActivateAdvanced();
        _pass.ActivatePremium();
    }

    public void BuyPassWorld2(PassType passType)
    {
        _world2Pass.ActivateAdvanced();
        _world2Pass.ActivatePremium();
    }

    public void BuyPassWorld3()
    {
        _world3Pass.ActivateAdvanced();
        _world3Pass.ActivatePremium();
    }

    public ItemArgs GetWorld3PassCost()
    {
        return new ItemArgs(28, 20000);
    }

    public ItemArgs GetGetDeficientCostWorld3()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs cost = GetWorld3PassCost();
        BigInteger currentAmount = itemsDB.GetItem(cost.id).value;
        if(currentAmount >= cost.value)
        {
            return new ItemArgs(cost.id, 0);
        }
        else
        {
            return new ItemArgs(cost.id, (int)(cost.value - currentAmount));
        }
    }

    public bool IsCanPurchaseWorld3Pass()
    {
        if(_world3Pass.IsAdvancedActivated)
        {
            return false;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs cost = GetWorld3PassCost();
        BigInteger currentAmount = itemsDB.GetItem(cost.id).value;

        return currentAmount >= cost.value;
    }

    public void PurchaseWorld3Pass()
    {
        if(!IsCanPurchaseWorld3Pass())
        {
            return;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs cost = GetWorld3PassCost();
        itemsDB.AddItem(cost.id, -cost.value);

        Param param = new Param();
        param.Add("purchase_world3_pass");
        Backend.GameLog.InsertLogV2("purchase_other", param);

        BuyPassWorld3();
    }

    public void BuyPassWorld4()
    {
        _world4Pass.ActivateAdvanced();
        _world4Pass.ActivatePremium();
    }

    public ItemArgs GetWorld4PassCost()
    {
        return new ItemArgs(28, 20000);
    }

    public ItemArgs GetGetDeficientCostWorld4()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs cost = GetWorld4PassCost();
        BigInteger currentAmount = itemsDB.GetItem(cost.id).value;
        if(currentAmount >= cost.value)
        {
            return new ItemArgs(cost.id, 0);
        }
        else
        {
            return new ItemArgs(cost.id, (int)(cost.value - currentAmount));
        }
    }

    public bool IsCanPurchaseWorld4Pass()
    {
        if(_world4Pass.IsAdvancedActivated)
        {
            return false;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs cost = GetWorld4PassCost();
        BigInteger currentAmount = itemsDB.GetItem(cost.id).value;

        return currentAmount >= cost.value;
    }

    public void PurchaseWorld4Pass()
    {
        if(!IsCanPurchaseWorld4Pass())
        {
            return;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs cost = GetWorld4PassCost();
        itemsDB.AddItem(cost.id, -cost.value);

        Param param = new Param();
        param.Add("purchase_world4_pass");
        Backend.GameLog.InsertLogV2("purchase_other", param);

        BuyPassWorld4();
    }
}
