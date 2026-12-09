using UnityEditor;
using UnityEngine;

/// <summary>
/// 에디터에서 출시 전 콘텐츠를 직접 플레이해 보기 위한 메뉴. 빌드와 무관하다.
/// - 미리보기 모드: 차원 콜로세움·검투사 패스 기간을 표 수정 없이 연다(DevPreview, fixture 모드에서는 꺼짐).
/// - 테스트 지급: 플레이 중 로그인한 계정에 실제로 지급하고 저장한다(에디터 테스트 계정 전용으로 쓴다).
/// </summary>
public static class DevPreviewMenu
{
    private const string ToggleMenu = "Tools/Dev/미리보기 모드 (출시 전 이벤트 열기)";

    [MenuItem(ToggleMenu)]
    private static void Toggle()
    {
        DevPreview.IsOn = !DevPreview.IsOn;
        Debug.Log("[Dev] 미리보기 모드 " + (DevPreview.IsOn ? "켬" : "끔") + " (다음 플레이부터 적용)");
    }

    [MenuItem(ToggleMenu, true)]
    private static bool ToggleValidate()
    {
        Menu.SetChecked(ToggleMenu, DevPreview.IsOn);
        return true;
    }

    private static bool Ready()
    {
        if (!EditorApplication.isPlaying) { Debug.LogError("[Dev] 플레이 중(로비)에 실행하세요."); return false; }
        if (GoldenMasterFixture.IsActive) { Debug.LogError("[Dev] fixture 모드에서는 지급하지 않습니다(저장이 막혀 있음)."); return false; }
        if (!DatabaseCenter.IsRegistered(typeof(UserNemoDB))) { Debug.LogError("[Dev] 아직 로비 데이터가 없습니다."); return false; }
        return true;
    }

    [MenuItem("Tools/Dev/테스트 지급: 검투사·보석술사")]
    public static void GrantNewUnits()
    {
        if (!Ready()) return;
        var items = DatabaseCenter.Get<ItemsDB>();
        var nemo = DatabaseCenter.Get<UserNemoDB>();
        foreach (int id in new[] { 1047, 1048 })
            if (!nemo.HasNemo(id)) items.AddItem(id, 1);
        SaveDataManager.Instance.Save();
        Debug.Log("[Dev] 검투사(1047)·보석술사(1048) 지급 완료");
    }

    [MenuItem("Tools/Dev/테스트 지급: 악마 각성 준비 (최대 등급 + 조각 100 + 고대의 별 100)")]
    public static void PrepareDevilAwakening()
    {
        if (!Ready()) return;
        const int devil = 1014;
        var nemo = DatabaseCenter.Get<UserNemoDB>();
        if (!nemo.HasNemo(devil)) DatabaseCenter.Get<ItemsDB>().AddItem(devil, 1);
        int baseGrade = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(devil).grade;
        nemo.SetAddGrade(devil, UserNemoDB.MAX_GRADE - baseGrade);
        var info = NemoAwakening.GetInfo(devil);
        if (nemo.GetNemoPiece(devil) < info.piece_cost) nemo.AddPeice(devil, info.piece_cost - nemo.GetNemoPiece(devil));
        var items = DatabaseCenter.Get<ItemsDB>();
        System.Numerics.BigInteger star = items.GetItem(NemoAwakening.STAR_ITEM_ID).value;
        if (star < info.star_cost) items.AddItem(NemoAwakening.STAR_ITEM_ID, info.star_cost - star);
        SaveDataManager.Instance.Save();
        Debug.Log("[Dev] 악마 각성 준비 완료: 등급 " + nemo.GetNemoGrade(devil) + ", 조각 " + nemo.GetNemoPiece(devil) + ", 고대의 별 " + items.GetItem(NemoAwakening.STAR_ITEM_ID).value);
    }
}
