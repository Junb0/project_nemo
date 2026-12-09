using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public enum StageBlessingID
{
    SuperSale = 101,
    GoodSmell,
    GiftBox,
    StoreSale,
    TraitExplain,
    TraitUpgrade,
    DangerCost,
    SaveIsFirst,
    HeavenGift,
    HappyParty,
    BloodBus,
    SamchunpoTravel,
    CriticalAttack,
    DummySummon,
    EndlessSale,
    ArtifactRework,
    PowerInflation,
    HousePlant,
    GuardHand,
    ArrivalHero,
    Advantage,
    PracticeHealth,
    SuperSynergy,
    ThisIsButton,
    LastOne,
    SpeedRun,
    EndlessPower,
    ChoosePerson,
    RandomRoulette,
    WinnerOnly,
    AttackFirstGuard,
    Overdose,
    GoldBox, // 골드 상자
    GoldSuperBox, // 골드 금고
    GoldSuperBox2, // 골드 무더기기
    RevealTrue, // 진가 파악
    ThrowArtifact, // 마법의 쓰레기통
    ProliferatingCell, // 증식 세포
    OverTraining, // 과훈련
    Together, // 모여라
    PerfectPower, // 완벽한 힘
    Mysophobia, // 결벽증
    PerfectSurvival, // 완벽한 생존
    blessingPosion, // 축복 중독
    SmartConsumer, // 스마트 컨슈머
    IceBreak, // 얼음 깨기
    SelectTarget, // 선택 타겟
    SelfDefenseStudy, // 자기 방어 연구
    PowerBaptism, // 힘의 세례
    HpBaptism, // 체력의 세례
    CriticalUpgradeBless15,//치명타 강화 축복 15
    SkillDamageUpgradeBless10,//스킬 강화 축복 10
    CriticalUpgradeBless30,// 치명타 강화 축복 30
    SkillDamageUpgradeBless20,//스킬 강화 축복 20
    CriticalUpgradeBless40,// 치명타 강화 축복 40
    SkillDamageUpgradeBless30,//스킬 강화 축복 30
    PilgrimBlessing,//순례의 길
    DontControlPowerBless,//주체할 수 없는 힘
    PowerDeflationBless,//파워 디플레이션
    HumanWave,//인해전술
    SolidBody,//강철의 몸
    SageStone,//현자의 돌
    LegendFighterBless,//전설의 파이터
    DontLikeArtifactBless,//반아티팩트주의
    OxygenSupplyBless = 165,//산소 배급
    OrbitalSupplyLineBless,//궤도 보급선
    SpaceWandererBless,//우주의 방랑자
    TimeAccelerationGateBless,//시간 가속 관문

    // Add new blessings here

}

public interface IArtifactBlessing
{
    int ResolveArtifactEquip(int id);
}
public class BlessingList
{
    public static StageBlessing CreateBlessing(int id)
    {
        StageBlessingID stageBlessingID = (StageBlessingID)id;
        switch (stageBlessingID)
        {
            case StageBlessingID.SuperSale:
                return new SuperSaleBless(id);
            case StageBlessingID.GoodSmell:
                return new GoodSmellBless(id);
            case StageBlessingID.GiftBox:
                return new GiftBoxBless(id);
            case StageBlessingID.StoreSale:
                return new StoreSaleBless(id);
            case StageBlessingID.TraitExplain:
                return new TraitExplainBless(id);
            case StageBlessingID.TraitUpgrade:
                return new TraitUpgradeBless(id);
            case StageBlessingID.DangerCost:
                return new DangerCostBless(id);
            case StageBlessingID.SaveIsFirst:
                return new SaveIsFirstBless(id);
            case StageBlessingID.HeavenGift:
                return new HeavenGiftBless(id);
            case StageBlessingID.HappyParty:
                return new HappyPartyBless(id);
            case StageBlessingID.BloodBus:
                return new BloodBusBless(id);
            case StageBlessingID.SamchunpoTravel:
                return new SamchunpoTravelBless(id);
            case StageBlessingID.CriticalAttack:
                return new CriticalAttackBless(id);
            case StageBlessingID.DummySummon:
                return new DummySummonBless(id);
            case StageBlessingID.EndlessSale:
                return new EndlessSaleBless(id);
            case StageBlessingID.ArtifactRework:
                return new ArtifactReworkBless(id);
            case StageBlessingID.PowerInflation:
                return new PowerInflationBless(id);
            case StageBlessingID.HousePlant:
                return new HousePlantBless(id);
            case StageBlessingID.GuardHand:
                return new GuardHandBless(id);
            case StageBlessingID.ArrivalHero:
                return new ArrivalHeroBless(id);
            case StageBlessingID.Advantage:
                return new AdvantageBless(id);
            case StageBlessingID.PracticeHealth:
                return new PracticeHealthBless(id);
            case StageBlessingID.SuperSynergy:
                return new SuperSynergyBless(id);
            case StageBlessingID.ThisIsButton:
                return new ThisIsButtonBless(id);
            case StageBlessingID.LastOne:
                return new LastOneBless(id);
            case StageBlessingID.SpeedRun:
                return new SpeedRunBless(id);
            case StageBlessingID.EndlessPower:
                return new EndlessPowerBless(id);
            case StageBlessingID.ChoosePerson:
                return new ChoosePersonBless(id);
            case StageBlessingID.RandomRoulette:
                return new RandomRouletteBless(id);
            case StageBlessingID.WinnerOnly:
                return new WinnerOnlyBless(id);
            case StageBlessingID.AttackFirstGuard:
                return new AttackFirstGuardBless(id);
            case StageBlessingID.Overdose:
                return new OverdoseBless(id);
            case StageBlessingID.GoldBox:
                return new GoldBoxBless(id);
            case StageBlessingID.GoldSuperBox:
                return new GoldSuperBoxBless(id);
            case StageBlessingID.GoldSuperBox2:
                return new GoldSuperBox2Bless(id);
            case StageBlessingID.RevealTrue:
                return new RevealTrueBless(id);
            case StageBlessingID.ThrowArtifact:
                return new ThrowArtifactBless(id);
            case StageBlessingID.ProliferatingCell:
                return new ProliferatingCellBless(id);
            case StageBlessingID.OverTraining:
                return new OverTrainingBless(id);
            case StageBlessingID.Together:
                return new TogetherBless(id);
            case StageBlessingID.PerfectPower:
                return new PerfectPowerBless(id);
            case StageBlessingID.Mysophobia:
                return new MysophobiaBless(id);
            case StageBlessingID.PerfectSurvival:
                return new PerfectSurvivalBless(id);
            case StageBlessingID.blessingPosion:
                return new blessingPosionBless(id);
            case StageBlessingID.SmartConsumer:
                return new SmartConsumerBless(id);
            case StageBlessingID.IceBreak:
                return new IceBreakBless(id);
            case StageBlessingID.SelectTarget:
                return new SelectTargetBless(id);
            case StageBlessingID.SelfDefenseStudy:
                return new SelfDefenseStudyBless(id);
            case StageBlessingID.PowerBaptism:
                return new PowerBaptismBless(id);
            case StageBlessingID.HpBaptism:
                return new HpBaptismBless(id);
            case StageBlessingID.CriticalUpgradeBless15:
                return new CriticalUpgradeBless(id,15);
            case StageBlessingID.SkillDamageUpgradeBless10:
                return new SkillDamageUpgradeBless(id,10);
            case StageBlessingID.CriticalUpgradeBless30:
                return new CriticalUpgradeBless(id,30);
            case StageBlessingID.SkillDamageUpgradeBless20:
                return new SkillDamageUpgradeBless(id,20);
            case StageBlessingID.CriticalUpgradeBless40:
                return new CriticalUpgradeBless(id,40);
            case StageBlessingID.SkillDamageUpgradeBless30:
                return new SkillDamageUpgradeBless(id,30);
            case StageBlessingID.PilgrimBlessing:
                return new PilgrimBless(id);
            case StageBlessingID.DontControlPowerBless:
                return new DontControlPowerBless(id);
            case StageBlessingID.PowerDeflationBless:
                return new PowerDeflationBless(id);
            case StageBlessingID.HumanWave:
                return new HumanWaveBless(id);
            case StageBlessingID.SolidBody:
                return new SolidBodyBless(id);
            case StageBlessingID.SageStone:
                return new SageStoneBless(id);
            case StageBlessingID.LegendFighterBless:
                return new LegendFighterBless(id);
            case StageBlessingID.DontLikeArtifactBless:
                return new DontLikeArtifactBless(id);
            case StageBlessingID.OxygenSupplyBless:
                return new OxygenSupplyBless(id);
            case StageBlessingID.OrbitalSupplyLineBless:
                return new OrbitalSupplyLineBless(id);
            case StageBlessingID.SpaceWandererBless:
                return new SpaceWandererBless(id);
            case StageBlessingID.TimeAccelerationGateBless:
                return new TimeAccelerationGateBless(id);

            // Add new blessings here

            default:
                return null;
        }
    }
}

;

