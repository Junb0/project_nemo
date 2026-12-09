using System.Reflection;
using NUnit.Framework;

/// <summary>스테이지 배경·벽 스프라이트 주소 키(StageBackgroundImage.GetThemeKey) 테스트. 현재 라이브 규칙을 고정한다.</summary>
public class StageBackgroundThemeTests
{
    private StageType savedType;
    private string savedKey;
    private bool savedHard;

    [SetUp]
    public void SaveStatics()
    {
        savedType = NormalStageSystem.STAGE_TYPE;
        savedKey = NormalStageSystem.STAGE_KEY;
        savedHard = NormalStageSystem.stageInfo.isHardMode;
    }

    [TearDown]
    public void RestoreStatics()
    {
        NormalStageSystem.STAGE_TYPE = savedType;
        NormalStageSystem.STAGE_KEY = savedKey;
        NormalStageSystem.stageInfo.isHardMode = savedHard;
    }

    private static string ThemeKey(StageType type, string stageKey, bool hard)
    {
        NormalStageSystem.STAGE_TYPE = type;
        NormalStageSystem.STAGE_KEY = stageKey;
        NormalStageSystem.stageInfo.isHardMode = hard;
        return (string)typeof(StageBackgroundImage)
            .GetMethod("GetThemeKey", BindingFlags.NonPublic | BindingFlags.Static)
            .Invoke(null, null);
    }

    [TestCase(StageType.STAGE, "2-5", false, "2")]
    [TestCase(StageType.STAGE, "2-5", true, "2h")]
    [TestCase(StageType.STAGE, "4-10", true, "4")]
    [TestCase(StageType.STAGE, "1000-3", false, "1000")]
    [TestCase(StageType.STAGE_CONTINUE, "3-1", false, "3")]
    [TestCase(StageType.STAGE_CONTINUE, "3-1", true, "3h")]
    [TestCase(StageType.RANKPVP, "1-1", false, "arena")]
    [TestCase(StageType.TOWER, "1-1", false, "TOWER")]
    [TestCase(StageType.QUIZ, "1-1", false, "1000")]
    [TestCase(StageType.INFINITY_STAGE, "1-1", false, "Inf")]
    [TestCase(StageType.DUNGEON, "1-1", false, "1")]
    [TestCase(StageType.ANOTHER_STAGE, "2-3", false, "1")]
    [TestCase(StageType.GUILDRAID, "1-1", false, "1")]
    public void ThemeKey_FollowsLiveRules(StageType type, string stageKey, bool hard, string expected)
    {
        Assert.AreEqual(expected, ThemeKey(type, stageKey, hard));
    }
}
