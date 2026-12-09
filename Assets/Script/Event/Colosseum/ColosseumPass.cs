using System.Collections.Generic;
using BackEnd;

/// <summary>
/// 차원 콜로세움 패스(표 Table/colosseum_pass = colosseum_pass.csv, 18단계). 레벨 = 플레이한 날 수.
/// 유료 줄은 루비 20,000(노블 패스 ArtifactCollectEventPass와 같은 가격·구조, 화면은 PassPopup_Ruby).
/// </summary>
public class ColosseumPass : IRubyPassSystem
{
    public const int PASS_ID = 1200;
    public Pass CurrentPass { get; }

    public ColosseumPass(Pass.Factory passFactory, int saveVersion)
    {
        var nodes = new List<PassNode>();
        foreach (var node in TableManager.Get<PassNodeData>("Table/colosseum_pass")) nodes.Add(new PassNode(node));
        Pass.SaveData saveData = SaveDataManager.Instance.Get<Pass.SaveData>("colosseum_pass" + saveVersion);
        CurrentPass = passFactory.Create(PASS_ID, 1, nodes, saveData);
    }

    public void SetPlayDays(int playDays)
    {
        CurrentPass.SetLevel(System.Math.Max(1, playDays));
    }

    public ItemArgs GetActiveCost()
    {
        return new ItemArgs(28, 20000);
    }

    public bool IsCostEnoughForPass()
    {
        ItemArgs cost = GetActiveCost();
        return DatabaseCenter.Get<ItemsDB>().GetItem(cost.id).value >= cost.value;
    }

    public List<ItemArgs> OnPurchasePass()
    {
        ItemArgs cost = GetActiveCost();
        DatabaseCenter.Get<ItemsDB>().AddItem(cost.id, -cost.value);

        CurrentPass.ActivatePremium();
        CurrentPass.ActivateAdvanced();

        Param param = new Param();
        param.Add("costId", cost.id);
        param.Add("costValue", cost.value);
        Backend.GameLog.InsertLogV2("Colosseum_PurchasePass", param);
        return null;
    }
}
