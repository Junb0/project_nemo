
public class NormalStageRuleFactory
{
    public static IStageRule CreateStageRule(StageType stageType)
    {
        switch (stageType)
        {
            case StageType.STAGE:
                return new NormalStageRule();
            case StageType.ANOTHER_STAGE:
                return new AnotherStageRule();
            case StageType.RANKPVP:
                return new RankPvpRule();
            case StageType.PVP:
                return new RankPvpRule();
            case StageType.EVENT:
                return new EventStageRule();
            case StageType.STAGE_CONTINUE:
                return new StageContinueRule();
            case StageType.GUILDRAID:
                return new GuildRaidRule();
            case StageType.DUNGEON:
                return new DungeonRule();
            case StageType.TOWER:
                return new DungeonRule();
            case StageType.QUIZ:
                return new QuizRule();
            case StageType.INFINITY_STAGE:
                return new InfinityStageRule();
            default:
                return new NormalStageRule();
        }
    }
}