using System;
using System.Collections.Generic;
using System.Linq;
using BackEnd;
using UniRx;

/// <summary>
/// 유닛 각성: 밸런스에서 떨어진 유닛의 스킬 하나를 크게 강화한다. 기획 docs/units/awakening.md.
/// - 각성할 수 있는 유닛·비용·바뀌는 스킬 이름과 설명: 표 Table/nemo_awakening(Table/Nemo/nemo_awakening.csv).
/// - 각성한 유닛 목록: 세이브 키 NemoAwakening1.
/// - 조건: 최대 등급. 재료: 그 유닛 조각 + 고대의 별(27). 화면은 유닛 정보의 진급 버튼(최대 등급이면 각성 버튼으로 바뀜, NemoGradeUpButton).
/// - 효과는 유닛 스크립트가 IsAwakened(namo)로 확인한다(악마 NamoDevil). 아군은 내 계정 저장, 아레나·길드 대전 상대는
///   방어 덱 업로드(PvpDeckConvert, 유닛 값 26번째)로 판단한다. 스테이지 적으로 나오는 같은 유닛은 각성 전.
/// - TestAwakened: 에디터 밸런스 테스트에서 저장 없이 켜 보는 용도.
/// </summary>
public static class NemoAwakening
{
    public const int STAR_ITEM_ID = 27;
    private const string SAVE_KEY = "NemoAwakening1";

    [Serializable]
    public class SaveData
    {
        public List<int> awakened = new List<int>();
    }

    [Serializable]
    public class Info
    {
        [CSVColumn] public int id;
        [CSVColumn] public int skill_index;
        [CSVColumn] public int piece_cost;
        [CSVColumn] public int star_cost;
        [CSVColumn] public string skill_name;
        [CSVColumn] public string description;
    }

    public static readonly HashSet<int> TestAwakened = new HashSet<int>();
    public static readonly Subject<int> OnAwakened = new Subject<int>();

    private static Dictionary<int, Info> infos;
    private static Dictionary<int, Info> Infos => infos ?? (infos = TableManager.Get<Info>("Table/nemo_awakening").ToDictionary(x => x.id));

    public static bool HasAwakening(int nemoId) => Infos.ContainsKey(nemoId);
    public static Info GetInfo(int nemoId) => Infos.TryGetValue(nemoId, out var info) ? info : null;

    private static SaveData Data => SaveDataManager.Instance != null ? SaveDataManager.Instance.Get<SaveData>(SAVE_KEY) : null;

    /// <summary>계정에서 이 유닛을 각성했는지(테스트로 켠 것 포함).</summary>
    public static bool IsAwakenedId(int nemoId)
    {
        if (TestAwakened.Contains(nemoId)) return true;
        if (!HasAwakening(nemoId)) return false;
        var data = Data;
        return data != null && data.awakened.Contains(nemoId);
    }

    /// <summary>전투 중 이 유닛에게 각성 효과를 적용할지. 아군은 내 계정 기준, 상대는 방어 덱에 올라온 각성 값(MarkEnemy).</summary>
    public static bool IsAwakened(Namo namo)
    {
        if (namo.GetMyTeam() == Team.White) return IsAwakenedId(namo.GetId());
        return markedEnemies.Contains(namo);
    }

    // 아레나·길드 대전 상대 중 방어 덱에 각성으로 올라온 유닛(PvpDeckNemo.awakened). 유닛은 풀에서 재사용되므로 상대를 소환할 때마다 비운다.
    private static readonly HashSet<Namo> markedEnemies = new HashSet<Namo>();
    public static void ClearEnemyMarks() => markedEnemies.Clear();
    public static void MarkEnemy(Namo namo, bool awakened)
    {
        if (namo == null) return;
        if (awakened && HasAwakening(namo.GetId())) markedEnemies.Add(namo);
        else markedEnemies.Remove(namo);
    }

    /// <summary>각성할 수 있으면 null, 아니면 막힌 이유.</summary>
    public static string CheckCanAwaken(int nemoId)
    {
        var info = GetInfo(nemoId);
        if (info == null) return "각성할 수 없는 유닛입니다.";
        if (IsAwakenedId(nemoId)) return "이미 각성했습니다.";
        var nemo = DatabaseCenter.Get<UserNemoDB>();
        if (!nemo.IsMaxGrade(nemoId)) return "최대 등급에서 각성할 수 있습니다.";
        if (nemo.GetNemoPiece(nemoId) < info.piece_cost) return "조각이 부족합니다.";
        if (DatabaseCenter.Get<ItemsDB>().GetItem(STAR_ITEM_ID).value < info.star_cost) return "고대의 별이 부족합니다.";
        return null;
    }

    public static bool Awaken(int nemoId)
    {
        if (CheckCanAwaken(nemoId) != null) return false;
        var info = GetInfo(nemoId);
        DatabaseCenter.Get<UserNemoDB>().AddPeice(nemoId, -info.piece_cost);
        DatabaseCenter.Get<ItemsDB>().AddItem(STAR_ITEM_ID, -info.star_cost);
        Data.awakened.Add(nemoId);
        SaveDataManager.Instance.Save();

        Param param = new Param();
        param.Add("nemoId", nemoId);
        param.Add("pieceCost", info.piece_cost);
        param.Add("starCost", info.star_cost);
        Backend.GameLog.InsertLogV2("NemoAwakening", param);

        OnAwakened.OnNext(nemoId);
        return true;
    }
}
