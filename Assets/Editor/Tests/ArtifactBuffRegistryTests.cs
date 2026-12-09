using NUnit.Framework;

/// <summary>유물 버프 등록 표(ArtifactBuffRegistry) 테스트.</summary>
public class ArtifactBuffRegistryTests
{
    private const int MAX_ARTIFACT_ID = 2000;

    [Test, Description("등록된 유물 id마다 버프가 만들어지고, 그 버프 클래스로 같은 id를 다시 찾을 수 있다.")]
    public void EveryRegisteredId_CreatesBuff_AndMapsBack()
    {
        int count = 0;
        for (int id = 0; id < MAX_ARTIFACT_ID; id++)
        {
            if (!ArtifactBuffRegistry.IsRegistered(id)) continue;
            count++;
            // 생성자는 필드만 저장하고 효과는 Init에서 적용하므로 namo 없이 만들어 볼 수 있다.
            BufBase buff = ArtifactList.ArtifactFactory(null, id, new BuffData { pos = 0 });
            Assert.IsNotNull(buff, $"유물 {id}");
            Assert.AreEqual(id, ArtifactList.GetArtifactId(buff.GetType()), $"유물 {id}의 클래스 {buff.GetType().Name}");
        }
        Assert.Greater(count, 0, "등록된 유물이 없다");
    }

    [Test, Description("등록되지 않은 id와 클래스는 null / -1을 돌려준다(기존 switch의 default와 같다).")]
    public void Unknown_ReturnsNullAndMinusOne()
    {
        Assert.IsNull(ArtifactList.ArtifactFactory(null, -12345, new BuffData()));
        Assert.AreEqual(-1, ArtifactList.GetArtifactId(typeof(string)));
    }
}
