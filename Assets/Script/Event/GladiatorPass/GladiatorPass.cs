using System.Collections.Generic;
using BackEnd;

/// <summary>
/// 검투사 패스(표 Table/gladiator_pass = gladiator_pass.csv, 18단계). 레벨 = 이벤트 기간에 접속한 날 수.
/// 무료 줄: 1단계 검투사 지급 + 검투사 조각 70개(등급 3→5). 유료 줄: 루비 20,000, 검투사 조각 360개(등급 5→10, 합계 430).
/// 구조는 ColosseumPass와 같다(화면은 PassPopup_Ruby). 기획 docs/events/gladiator_pass.md.
/// </summary>
public class GladiatorPass : IRubyPassSystem
{
    public const int PASS_ID = 1300;
    public const string RED_DOT = "GladiatorPass";
    public Pass CurrentPass { get; }

    public GladiatorPass(Pass.Factory passFactory, int saveVersion)
    {
        var nodes = new List<PassNode>();
        foreach (var node in TableManager.Get<PassNodeData>("Table/gladiator_pass")) nodes.Add(new PassNode(node));
        Pass.SaveData saveData = SaveDataManager.Instance.Get<Pass.SaveData>("gladiator_pass" + saveVersion);
        CurrentPass = passFactory.Create(PASS_ID, 1, nodes, saveData);
    }

    public void SetLoginDays(int loginDays)
    {
        CurrentPass.SetLevel(System.Math.Max(1, loginDays));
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
        Backend.GameLog.InsertLogV2("GladiatorPass_PurchasePass", param);
        return null;
    }
}
