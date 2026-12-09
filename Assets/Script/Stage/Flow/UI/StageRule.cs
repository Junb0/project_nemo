using UnityEngine;


public interface IStageRule
{
    bool UseWaveUI { get; }
    bool UseTrait { get; }
    bool UseRevive { get; }
    bool UseRandomSeed { get; }
    bool UseNormalStageSystem { get; }
    bool UseBattleWaveSystem { get; }
    bool UseAutoButton { get; }
    bool isFirstStart { get; }//중도 진입인지 아닌지
    bool UseLoadGame { get; }
    bool UseArtifact { get; }
}
public class InfinityStageRule : IStageRule
{
    public bool UseWaveUI => true;
    public bool UseTrait => true;
    public bool UseRevive => false;
    public bool UseRandomSeed => true;
    public bool UseAutoButton => true;
    public bool UseBattleWaveSystem => true;
    public bool UseNormalStageSystem => true;
    public bool isFirstStart => true;
    public bool UseLoadGame => false;
    public bool UseArtifact => true;
}
public class NormalStageRule : IStageRule
{
    public bool UseWaveUI => true;
    public bool UseTrait => true;
    public bool UseRevive => true;
    public bool UseRandomSeed => true;
    public bool UseAutoButton => true;
    public bool UseBattleWaveSystem => true;
    public bool UseNormalStageSystem => true;
    public bool isFirstStart => true;
    public bool UseLoadGame => true;
    public bool UseArtifact => true;
}
public class StageContinueRule : IStageRule
{
    public bool UseWaveUI => true;
    public bool UseTrait => true;
    public bool UseRevive => true;
    public bool UseRandomSeed => true;
    public bool UseAutoButton => true;
    public bool UseBattleWaveSystem => true;
    public bool UseNormalStageSystem => true;
    public bool isFirstStart => false;
    public bool UseLoadGame => true;
    public bool UseArtifact => true;
}
public class AnotherStageRule : IStageRule
{
    public bool UseWaveUI => true;
    public bool UseTrait => true;
    public bool UseRevive => true;
    public bool UseRandomSeed => true;
    public bool UseAutoButton => true;
    public bool UseBattleWaveSystem => true;
    public bool UseNormalStageSystem => true;
    public bool isFirstStart => true;
    public bool UseLoadGame => false;
    public bool UseArtifact => true;
}
public class RankPvpRule : IStageRule
{
    public bool UseWaveUI => false;
    public bool UseTrait => false;
    public bool UseRevive => false;
    public bool UseRandomSeed => true;
    public bool UseAutoButton => false;
    public bool UseBattleWaveSystem => false;
    public bool UseNormalStageSystem => false;
    public bool isFirstStart => true;
    public bool UseLoadGame => false;
    public bool UseArtifact => false;
}
public class EventStageRule : IStageRule
{
    public bool UseWaveUI => true;
    public bool UseTrait => true;
    public bool UseRevive => false;
    public bool UseRandomSeed => false;
    public bool UseAutoButton => true;
    public bool UseBattleWaveSystem => false;
    public bool UseNormalStageSystem => false;
    public bool isFirstStart => true;
    public bool UseLoadGame => false;
    public bool UseArtifact => true;
}

public class DungeonRule : IStageRule
{
    public bool UseWaveUI => false;
    public bool UseTrait => false;
    public bool UseRevive => false;
    public bool UseRandomSeed => false;
    public bool UseAutoButton => false;
    public bool UseBattleWaveSystem => false;
    public bool UseNormalStageSystem => false;
    public bool isFirstStart => true;
    public bool UseLoadGame => false;
    public bool UseArtifact => false;
}
public class GuildRaidRule : IStageRule
{
    public bool UseWaveUI => true;
    public bool UseTrait => false;
    public bool UseRevive => false;
    public bool UseRandomSeed => true;
    public bool UseAutoButton => true;
    public bool UseBattleWaveSystem => true;
    public bool UseNormalStageSystem => true;
    public bool isFirstStart => true;
    public bool UseLoadGame => false;
    public bool UseArtifact => false;
}

public class QuizRule : IStageRule
{
    public bool UseWaveUI => false;
    public bool UseTrait => false;
    public bool UseRevive => false;
    public bool UseRandomSeed => true;
    public bool UseAutoButton => false;
    public bool UseBattleWaveSystem => false;
    public bool UseNormalStageSystem => false;
    public bool isFirstStart => true;
    public bool UseLoadGame => false;
    public bool UseArtifact => false;
}

