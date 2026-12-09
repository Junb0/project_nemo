using System.Numerics;

public class PeriodicQuestReward
{
    public enum State
    {
        Locked,
        Claimable,
        Claimed
    }
    
    [CSVColumn] public int requiredPoint;
    public ItemArgs Reward => new (rewardTypeId, rewardAmount);
    [CSVColumn] public int rewardTypeId;
    [CSVColumn] public BigInteger rewardAmount;

    public State RewardState { get; internal set; }
}