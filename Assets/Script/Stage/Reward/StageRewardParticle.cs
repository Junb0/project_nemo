using UnityEngine;
using UnityEngine.ParticleSystemJobs;
using UniRx;
using Coffee.UIExtensions;
public class StageRewardParticle : MonoBehaviour
{
    [SerializeField] private GameObject[] rewardTiers;
    private IRewardTier[] rewardTierComponents;
    [SerializeField] private UIParticle[] uiParticles;
    private void Start()
    {
        rewardTierComponents = new IRewardTier[rewardTiers.Length];
        for (int i = 0; i < rewardTiers.Length; i++)
        {
            rewardTierComponents[i] = rewardTiers[i].GetComponent<IRewardTier>();
        }
        foreach (var rewardTierComponent in rewardTierComponents)
        {
            rewardTierComponent.OnSummonLegend.Subscribe(_ => PlayParticle(0)).AddTo(this);
            rewardTierComponent.OnSummonSuperLegend.Subscribe(_ => PlayParticle(1)).AddTo(this);
        }
    }
    private void PlayParticle(int index)
    {
        if (index < 0 || index >= uiParticles.Length) return;
        uiParticles[index].Play();
    }
}