using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static SteamText;

// 스팀판 판 결과 창(docs/steam/PLAN.md 4-9). 모바일 결과 창(StageResultPanel)은 세로 화면용이라 투명하게 숨기고 그 위에 그린다.
// 숨긴 창은 그대로 두어야 로비로 돌아가는 길(StageResultPanel.OnLobby)과 자동 테스트가 같은 물건을 쓴다.
// 내용: 승리 · 패배 깃발(모바일 창 것을 복제), 판 번호 · 지역, 웨이브, 원정 훈장, 유닛별 피해량, 새로 열린 유닛.
public class SteamResult : MonoBehaviour
{
    private const float BANNER_SCALE = 0.75f;

    public static bool ShouldShow => SteamMode.Enabled && SteamDevRun.CurrentRunNo > 0 && SteamCampaign.LastEnd != null;

    public static void Show(StageResultPanel panel, StageResultPanel.ResultFormat format)
    {
        var group = panel.GetComponent<CanvasGroup>();
        if (group == null) group = panel.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0;
        group.blocksRaycasts = false;
        var canvas = SteamUi.Canvas("SteamResult", 150);
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(canvas.gameObject, panel.gameObject.scene);
        canvas.gameObject.AddComponent<SteamResult>().Build(panel, format);
    }

    private void Build(StageResultPanel panel, StageResultPanel.ResultFormat format)
    {
        var end = SteamCampaign.LastEnd;
        SteamUi.Image(SteamUi.Fill(transform, "Dim"), new Color(0, 0, 0, 0.8f));
        var root = SteamUi.Frame(transform);
        var gold = new Color(1f, 0.88f, 0.45f);

        var box = SteamUi.Box(root, "Box", 360, 340, 1200, end.newUnits.Length > 0 ? 560 : 400);
        SteamUi.Image(box, SteamUi.Panel);
        Banner(panel, root, SteamLobby.RunTitle(end.mode, end.runNo, end.grade));

        SteamUi.Text(SteamUi.Box(box, "Wave", 40, 70, 560, 60), end.mode == SteamMission.Mode.Endless ? T("result.wave_only", end.wave) : T("result.wave", end.wave, end.waves), 40).Fit();
        SteamUi.Text(SteamUi.Box(box, "Medals", 600, 70, 560, 60), T("result.medals", SteamMedals.RunEarned) + "  <size=70%><color=#C8D2E6>" + T("result.medals_have", DatabaseCenter.Get<SteamMetaDB>().Medals) + "</color></size>", 40, color: gold).Fit();

        // 유닛별 피해량
        SteamUi.Text(SteamUi.Box(box, "Damage head", 40, 140, 1120, 40), T("result.damage"), 26, color: new Color(0.75f, 0.85f, 1f));
        var units = format.unitFormats ?? new StageResultPanel.ResultFormat.UnitFormat[0];
        var names = DatabaseCenter.Get<NemoInfoDatabase>();
        int max = Mathf.Max(1, units.Select(u => u.totalDealt).DefaultIfEmpty(0).Max());
        const float w = 200;
        float x = (1200 - units.Length * w) / 2f;
        foreach (var u in units)
        {
            var cell = SteamUi.Box(box, "Unit " + u.unitID, x, 184, w, 190);
            SteamUi.UnitIcon(cell, u.unitID, (w - 80) / 2, 0, 80);
            SteamUi.Text(SteamUi.Box(cell, "Name", 4, 84, w - 8, 34), names.GetNemoInfo(u.unitID).name, 26).Fit();
            SteamUi.Image(SteamUi.Box(cell, "Bar back", 16, 124, w - 32, 16), new Color(0, 0, 0, 0.5f));
            SteamUi.Image(SteamUi.Box(cell, "Bar", 16, 124, (w - 32) * u.totalDealt / max, 16), new Color(0.95f, 0.45f, 0.3f));
            SteamUi.Text(SteamUi.Box(cell, "Damage", 4, 144, w - 8, 36), u.totalDealt.ToString("N0"), 26).Fit();
            x += w;
        }

        // 새로 열린 유닛
        if (end.newUnits.Length > 0)
        {
            SteamUi.Text(SteamUi.Box(box, "Unlock head", 40, 388, 1120, 40), T("result.unlock"), 26, color: gold);
            x = (1200 - end.newUnits.Length * w) / 2f;
            foreach (int id in end.newUnits)
            {
                SteamUi.UnitIcon(box, id, x + (w - 72) / 2, 430, 72);
                SteamUi.Text(SteamUi.Box(box, "New " + id, x + 4, 508, w - 8, 34), names.GetNemoInfo(id).name, 26).Fit();
                x += w;
            }
        }
        SteamUi.Button(root, T("result.lobby"), 780, end.newUnits.Length > 0 ? 930 : 780, 360, 100, panel.OnLobby, green: true, size: 44);
    }

    // 모바일 결과 창의 깃발(승리! · 패배)을 그대로 가져와 작게 놓고 "월드 1 - 1" 자리에 판 이름을 넣는다.
    private static void Banner(StageResultPanel panel, Transform root, string title)
    {
        var icon = panel.GetComponentInChildren<StageResultIcon>(true);
        if (icon == null) return;
        var banner = (RectTransform)Instantiate(icon.gameObject, root).transform;
        foreach (var a in banner.GetComponentsInChildren<Animation>(true)) Destroy(a);
        banner.gameObject.SetActive(true);
        banner.anchorMin = banner.anchorMax = new Vector2(0.5f, 1);
        banner.pivot = new Vector2(0.5f, 0.5f);
        banner.anchoredPosition = new Vector2(0, -185);
        banner.localScale = Vector3.one * BANNER_SCALE;
        var plate = banner.Find("Image/Text")?.GetComponent<TMP_Text>();
        if (plate == null) return;
        ((RectTransform)plate.transform.parent).sizeDelta += new Vector2(260, 0); // "3판 · 사막 · 원정 등급 2"가 들어가게 넓힌다
        plate.rectTransform.sizeDelta += new Vector2(260, 0);
        plate.text = title;
    }
}
