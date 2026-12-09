using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

/// <summary>세이브 스키마 버전 처리(SaveSchemaMigration) 단위 테스트. 플레이 없이 Test Runner의 EditMode에서 돈다.</summary>
public class SaveSchemaMigrationTests
{
    [Test, Description("버전이 없는 세이브는 0으로 보고 현재 버전으로 올린다. 기존 키는 건드리지 않는다.")]
    public void Migrate_NoVersion_SetsCurrentAndKeepsData()
    {
        var save = new JObject { ["UserDeckDB"] = new JObject { ["a"] = 1 } };
        Assert.AreEqual(0, SaveSchemaMigration.GetVersion(save));

        SaveSchemaMigration.Migrate(save);

        Assert.AreEqual(SaveSchemaMigration.CURRENT_VERSION, SaveSchemaMigration.GetVersion(save));
        Assert.AreEqual(1, (int)save["UserDeckDB"]["a"]);
    }

    [Test, Description("더 새로운 앱이 저장한 높은 버전은 낮추지 않는다.")]
    public void Migrate_NewerVersion_IsNotDowngraded()
    {
        int newer = SaveSchemaMigration.CURRENT_VERSION + 5;
        var save = new JObject { [SaveSchemaMigration.KEY] = new JObject { ["version"] = newer } };

        SaveSchemaMigration.Migrate(save);
        SaveSchemaMigration.EnsureVersion(save);

        Assert.AreEqual(newer, SaveSchemaMigration.GetVersion(save));
    }

    [Test, Description("저장 직전에 버전이 없으면 채우고, 최상위 값은 객체로 둔다(업로드 코드와 맞춤).")]
    public void EnsureVersion_Missing_AddsObject()
    {
        var save = new JObject();
        SaveSchemaMigration.EnsureVersion(save);
        Assert.AreEqual(SaveSchemaMigration.CURRENT_VERSION, SaveSchemaMigration.GetVersion(save));
        Assert.IsInstanceOf<JObject>(save[SaveSchemaMigration.KEY]);
    }

    [Test, Description("세이브를 아직 못 받은 상태(null)에서도 예외가 나지 않는다.")]
    public void NullSave_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => SaveSchemaMigration.Migrate(null));
        Assert.DoesNotThrow(() => SaveSchemaMigration.EnsureVersion(null));
    }

    private static JObject SaveWithEquipment(int version, string gold, params (int id, int level)[] equipments)
    {
        var list = new JArray(equipments.Select(e => new JObject { ["equipmentId"] = e.id, ["level"] = e.level }));
        return new JObject
        {
            [SaveSchemaMigration.KEY] = new JObject { ["version"] = version },
            ["Equipment"] = new JObject { ["equipmentDatas"] = list },
            ["ItemsDB"] = new JObject { ["dataDic"] = new JObject { ["11"] = new JObject { ["value"] = gold } } },
        };
    }

    [Test, Description("1→2: Lv80을 넘긴 신화 장비만 예전 비용 - 새 비용만큼 골드를 돌려받는다. 장비 레벨은 그대로.")]
    public void Migrate_V1_RefundsMythicGold()
    {
        SaveSchemaMigration.PendingNotices.Clear();
        var save = SaveWithEquipment(1, "1000", (5056, 100), (5016, 90), (5055, 80), (5006, 70));

        SaveSchemaMigration.Migrate(save);

        long expected = 1000 + SaveSchemaMigration.MythicGoldRefund(100) + SaveSchemaMigration.MythicGoldRefund(90);
        Assert.AreEqual(expected.ToString(), save["ItemsDB"]["dataDic"]["11"]["value"].ToString());
        Assert.AreEqual(100, (int)save["Equipment"]["equipmentDatas"][0]["level"]);
        Assert.AreEqual(2, SaveSchemaMigration.GetVersion(save));
        Assert.AreEqual(1, SaveSchemaMigration.PendingNotices.Count);
        SaveSchemaMigration.PendingNotices.Clear();
    }

    [Test, Description("이미 2 이상인 세이브는 다시 환급하지 않는다.")]
    public void Migrate_V2_DoesNotRefundTwice()
    {
        var save = SaveWithEquipment(2, "1000", (5056, 100));
        SaveSchemaMigration.Migrate(save);
        Assert.AreEqual("1000", save["ItemsDB"]["dataDic"]["11"]["value"].ToString());
    }

    [Test, Description("환급표 + 새 테이블의 Lv80→100 골드 합이 개편 전 합계(2억 8,390만)와 같다. 테이블을 다시 바꾸면 환급표도 맞춘다.")]
    public void RefundTable_MatchesLevelingTable()
    {
        string[] lines = File.ReadAllLines("Assets/Table/Equipment/equipment_leveling.csv");
        string[] header = lines[0].TrimStart('\uFEFF').Split(',');
        int levelColumn = System.Array.IndexOf(header, "equipment_level");
        int goldColumn = System.Array.IndexOf(header, "equiment_upgradecost_6_1");
        long newTotal = lines.Skip(1).Select(l => l.Split(','))
            .Where(c => c.Length > goldColumn && int.TryParse(c[levelColumn], out int lv) && lv >= 80 && lv < 100)
            .Sum(c => long.Parse(c[goldColumn]));
        Assert.AreEqual(283900000L, newTotal + SaveSchemaMigration.MythicGoldRefund(100));
    }
}
