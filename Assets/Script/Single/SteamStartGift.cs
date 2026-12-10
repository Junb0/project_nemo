using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static SteamText;
using UniRx;

// 스팀판 출발 선물(설계 "각 판의 시작에는 '보물의 힘'(601) 자리에 출발 선물 선택", docs/steam/PLAN.md 2-10).
// 유물(3등급 = 보물의 힘과 같은 등급) 또는 전설 축복 중 하나를 고른다. 기본 3장(유물 · 축복 · 유물), 연구소 "신소재 박스"면 4장(+ 축복).
// 유물은 받을 유닛을 기존 유닛 선택 창(StageSelectUnitUI)으로 고른다. 자동 전투면 1초 뒤 첫 카드 · 첫 유닛을 고른다.
public class SteamStartGift : MonoBehaviour
{
    private struct Choice { public bool artifact; public int id; }

    public static bool ShouldShow => SteamMode.Enabled && SteamCampaign.Get(SteamDevRun.CurrentRunNo) != null;

    public static int ChoiceCount => 3 + SteamLab.IntValue(OutGameValueDatabase.OutGameValueType.DockBoxRarityUp);

    private Action onDone;
    private List<Choice> choices;
    private bool picked;
    private float autoAt;

    public static void Show(Action onDone)
    {
        var canvas = SteamUi.Canvas("SteamStartGift", 300);
        var gift = canvas.gameObject.AddComponent<SteamStartGift>();
        gift.onDone = onDone;
        gift.Build();
    }

    private void Build()
    {
        int n = ChoiceCount;
        var artifacts = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(3).ToList();
        var blessings = StageBinder.stageBlessingController.GetBlessingsToRarity(BlessingRarity.Legendary, true).ToList();
        choices = new List<Choice>();
        for (int i = 0; i < n; i++)
        {
            bool art = i % 2 == 0 ? artifacts.Count > 0 : blessings.Count == 0;
            if (art && artifacts.Count > 0)
            {
                int k = StageSeedSystem.RandomInt(0, artifacts.Count);
                choices.Add(new Choice { artifact = true, id = artifacts[k].id });
                artifacts.RemoveAt(k);
            }
            else if (blessings.Count > 0)
            {
                int k = StageSeedSystem.RandomInt(0, blessings.Count);
                choices.Add(new Choice { artifact = false, id = blessings[k].Id });
                blessings.RemoveAt(k);
            }
        }

        SteamMetrics.OfferReward("start_gift", choices.Select(c => c.id).ToArray(), choices.Select(c => c.artifact ? "artifact" : "blessing").ToArray());
        var root = SteamUi.Fill(transform, "Dim");
        SteamUi.Image(root, new Color(0, 0, 0, 0.75f));
        var title = SteamUi.Box(root, "Title", 0, 120, 1920, 90);
        SteamUi.Text(title, T("gift.title"), 64);
        var sub = SteamUi.Box(root, "Sub", 0, 205, 1920, 50);
        SteamUi.Text(sub, T("gift.sub"), 32, color: new Color(0.85f, 0.88f, 0.95f));

        float w = 360, h = 560, gap = 40;
        float x0 = (1920 - (choices.Count * w + (choices.Count - 1) * gap)) / 2f;
        var artifactDb = DatabaseCenter.Get<ArtifactInfoDB>();
        var blessingDb = DatabaseCenter.Get<BlessingInfoDB>();
        for (int i = 0; i < choices.Count; i++)
        {
            int idx = i;
            var c = choices[i];
            var card = SteamUi.Box(root, "Card" + i, x0 + i * (w + gap), 300, w, h);
            var img = SteamUi.Image(card, Color.white, c.artifact ? SteamUi.Blue : SteamUi.Green);
            var btn = card.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => Pick(idx));
            string kind = c.artifact ? T("common.artifact") : T("common.blessing");
            string name, desc;
            Sprite icon = null;
            if (c.artifact)
            {
                var a = artifactDb.ArtifactDic[c.id];
                name = a.name; desc = string.IsNullOrEmpty(a.effectDesc) ? a.desc : a.effectDesc.Replace("n", "\n"); // 표의 줄바꿈 표기가 n(ArtifactPopupText와 같음)
                icon = SteamUi.ArtifactSprite(c.id);
            }
            else
            {
                var b = blessingDb.BlessingDic[c.id];
                name = b.name; desc = b.desc; icon = AddressableLoader.GetSprite("Blessing/Sprite" + b.id);
            }
            var k1 = SteamUi.Box(card, "Kind", 0, 24, w, 44); SteamUi.Text(k1, kind, 30, color: new Color(1, 0.93f, 0.6f));
            if (icon != null) SteamUi.Icon(card, icon, (w - 150) / 2, 80, 150);
            var n1 = SteamUi.Box(card, "Name", 16, icon != null ? 245 : 110, w - 32, 60); SteamUi.Text(n1, name, 36);
            var d1 = SteamUi.Box(card, "Desc", 24, icon != null ? 310 : 180, w - 48, h - (icon != null ? 330 : 200));
            SteamUi.Image(d1, new Color(0.08f, 0.1f, 0.16f, 0.85f)); // 키워드 색 글자가 카드 색에 묻히지 않게
            SteamUi.Text(d1, SteamUi.Keywords(desc), 26, TextAlignmentOptions.Center).margin = new Vector4(12, 8, 12, 8);
        }
        autoAt = Time.unscaledTime + 2.5f;
    }

    private void Update()
    {
        if (!picked && AutoSystem.IsAuto() && Time.unscaledTime > autoAt) Pick(0);
    }

    private void Pick(int index)
    {
        if (picked || index >= choices.Count) return;
        picked = true;
        var c = choices[index];
        gameObject.SetActive(false);
        if (!c.artifact)
        {
            StageBinder.stageBlessingController.UseBlessing(c.id);
            SteamMetrics.PickReward(c.id);
            Finish();
            return;
        }
        var select = StageSelectUnitUI.Instance;
        select.SelectUnitArtifact(c.id, T("gift.who"));
        select.OnClickSubject.Subscribe(pos =>
        {
            NemoStageStatGetter.AddArtifactTry(pos, c.id, EnchantType.None);
            SteamMetrics.PickReward(c.id, pos);
            Finish();
        });
        if (AutoSystem.IsAuto()) Timer.AddTimer(1f, () => select.OnClick(0));
    }

    private void Finish()
    {
        Destroy(gameObject);
        onDone?.Invoke();
    }
}
