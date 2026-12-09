using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageInitManager  : MonoBehaviour
{
    private void Awake()
    {
        NormalStageSystem.STAGE_RULE = NormalStageRuleFactory.CreateStageRule(NormalStageSystem.STAGE_TYPE);
        InitializeComponentsInOrder();
    }

    private void InitializeComponentsInOrder()
    {
        // 순차적으로 초기화할 각 타입별 컴포넌트를 전부 찾음
        var stageSkillIcons = FindObjectsOfType<StageSkillIconGroup>();
        var deckHpBars = FindObjectsOfType<DeckHpBar>();
        var normalStageSystems = FindObjectsOfType<NormalStageSystem>();
        var stageRewardUI = FindObjectsOfType<StageRewardUI>();
        var traitUI = FindObjectsOfType<TraitUI>();
        var stageTraitController = FindObjectsOfType<StageTraitController>();
        var PvpSystem = FindObjectsOfType<PvpSystem>();
        var dailySystem = FindObjectsOfType<DailySystem>();
        var stageSelectUnitUI = FindObjectsOfType<StageSelectUnitUI>();
        var dealGraph = FindObjectsOfType<DealGraph>();
        var guildRade = FindObjectsOfType<GuildRade>();
        var stagePlusStatUI = FindObjectsOfType<StagePlusStatUI>();
        var TowerSystems = FindObjectsOfType<TowerSystem>();
        // 순서대로 모두 실행

        foreach (var component in stagePlusStatUI)
            (component as Iinit)?.AwakeInit();

        foreach (var component in dealGraph)
            (component as Iinit)?.AwakeInit();

        foreach (var component in stageSelectUnitUI)
            (component as Iinit)?.AwakeInit();
            
        foreach (var component in stageSkillIcons)
            (component as Iinit)?.AwakeInit();

        foreach (var component in deckHpBars)
            (component as Iinit)?.AwakeInit();

        foreach (var component in stageRewardUI)
            (component as Iinit)?.AwakeInit();

        foreach (var component in traitUI)
            (component as Iinit)?.AwakeInit();
            
        foreach (var component in guildRade)
            (component as Iinit)?.AwakeInit();

        foreach (var component in normalStageSystems)
            (component as Iinit)?.AwakeInit();

        foreach (var component in dailySystem)
                (component as Iinit)?.AwakeInit();

        foreach (var component in PvpSystem)
            (component as Iinit)?.AwakeInit();
        
        foreach (var component in TowerSystems)
            (component as Iinit)?.AwakeInit();

        foreach (var component in stageTraitController)
            (component as Iinit)?.AwakeInit();

}
}
public interface Iinit
{
    void AwakeInit();
}