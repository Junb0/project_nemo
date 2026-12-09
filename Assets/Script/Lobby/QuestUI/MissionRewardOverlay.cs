using UnityEngine;
using Zenject;

public class MissionRewardOverlay : MonoBehaviour
{
    public class Args
    {
        public RectTransform targetRect;
        public PeriodicQuestReward reward;
        
        public Args(RectTransform targetRect, PeriodicQuestReward reward)
        {
            this.targetRect = targetRect;
            this.reward = reward;
        }
    }

    [SerializeField] private RectTransform moveRect;
    [SerializeField] private ItemIconUI propertyIcon;

    public void Open(Args openArgs)
    {
        // base.Open(openArgs);

        if(openArgs is Args args)
        {
            moveRect.position = args.targetRect.position;
        
            // propertyIcon.LinkPool(propertyIconPool);
            // propertyIcon.Set(new Aloha.Coconut.Property(args.reward.rewardTypeGroup, args.reward.rewardTypeId, args.reward.rewardAmount));
        }
    }
}