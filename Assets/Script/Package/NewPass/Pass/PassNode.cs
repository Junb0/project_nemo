using System.Numerics;
using UniRx;
using BigNumber;
using System.Numerics;

public class PassNode
{
    public enum State
    {
        Locked, Claimable, Claimed
    }

    public int PassLevel { get; }
    public int VisualLevel { get; }
    public ItemArgs FreeReward { get; }
    public ItemArgs AdvancedReward { get; }
    public ItemArgs PremiumReward { get; }

    public State FreeRewardState { get; internal set; }
    public State AdvancedRewardState { get; internal set; }
    public State PremiumRewardState { get; internal set; }
    public bool IsAdvancedActivated { get; internal set; }
    public bool IsPremiumActivated { get; internal set; }
    
    public string FreeRewardRedDotPath { get; private set; }
    public string AdvancedRewardRedDotPath { get; private set; }
    public string PremiumRewardRedDotPath { get; private set; }

    public PassNode(PassNodeData passNodeData)
    {
        PassLevel = passNodeData.passLevel;
        if(passNodeData.visualLevel > 0)
        {
            VisualLevel = passNodeData.visualLevel;
        }
        else
        {
            VisualLevel = passNodeData.passLevel;
        }
        FreeRewardState = State.Locked;
        AdvancedRewardState = State.Locked;
        PremiumRewardState = State.Locked;
        
        FreeReward = new ItemArgs(passNodeData.reward1Id, passNodeData.reward1Amount);
        if (passNodeData.reward2Amount > 0)
        {
            AdvancedReward = new ItemArgs(passNodeData.reward2Id, passNodeData.reward2Amount);   
        }
        if (passNodeData.reward3Amount > 0)
        {
            PremiumReward = new ItemArgs(passNodeData.reward3Id, passNodeData.reward3Amount);
        }
    }
    
    internal void LinkRedDot(string redDotPath)
    {
        FreeRewardRedDotPath = $"{redDotPath}/Free";
        AdvancedRewardRedDotPath = $"{redDotPath}/Advanced";
        PremiumRewardRedDotPath = $"{redDotPath}/Premium";
    }

    internal void UpdateRedDot()
    {
        if(FreeRewardState == State.Claimable)
        {
            RedDotController.ActiveRedDot(FreeRewardRedDotPath);
        }
        else
        {
            RedDotController.DisableRedDot(FreeRewardRedDotPath);
        }

        if (AdvancedRewardState == State.Claimable && IsAdvancedActivated)
        {
            RedDotController.ActiveRedDot(AdvancedRewardRedDotPath);
        }
        else
        {
            RedDotController.DisableRedDot(AdvancedRewardRedDotPath);
        }

        if (PremiumRewardState == State.Claimable && IsPremiumActivated)
        {
            RedDotController.ActiveRedDot(PremiumRewardRedDotPath);
        }
        else
        {
            RedDotController.DisableRedDot(PremiumRewardRedDotPath);
        }

        // RedDot.SetNotified(FreeRewardRedDotPath, FreeRewardState == State.Claimable);
        // RedDot.SetNotified(AdvancedRewardRedDotPath, IsAdvancedActivated && AdvancedRewardState == State.Claimable);
        // RedDot.SetNotified(PremiumRewardRedDotPath, IsPremiumActivated && PremiumRewardState == State.Claimable);
    }
}

public struct PassNodeData
{
    [CSVColumn] public int passLevel;
    [CSVColumn] public int reward1Id;
    [CSVColumn] public BigInteger reward1Amount;
    [CSVColumn] public int reward2Id;
    [CSVColumn] public BigInteger reward2Amount;
    [CSVColumn] public int reward3Id;
    [CSVColumn] public BigInteger reward3Amount;
    [CSVColumn] public int visualLevel;
}