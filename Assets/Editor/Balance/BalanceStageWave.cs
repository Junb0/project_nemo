using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UniRx;
using UnityEngine;

/// <summary>
/// 모의 스테이지: 노멀 1-1 안에서 실제 스테이지 웨이브 구성(stage_*.txt의 battle 웨이브 EID 목록)을 차례로 소환해,
/// 아군 덱이 전멸할 때까지 몇 웨이브를 버티는지 잰다. 스테이지를 클리어하지 않는다(진행·랭킹 기록 없음).
/// 적 스탯은 실제 스폰과 같은 식: 유닛 기본 계수 × NormalEnemyStatDatabase.GetEnemyStat(월드, 단계).
/// 웨이브마다 단계를 levelStep씩 올린다. 아군 체력은 웨이브 사이에 이어진다(회복·생존 가치가 드러나게).
/// 스테이지 안 성장(유물·축복·특성·스테이지 포인트)은 없다.
/// </summary>
public static class BalanceStageWave
{
    public class Result
    {
        public int wavesCleared;
        public float elapsed;
        public int kills;
        public float allyHealed, allyMaxHpSum;
        public Dictionary<int, float> damageByUnit = new Dictionary<int, float>();
        public List<float> waveTimes = new List<float>();
    }

    /// <summary>stage txt의 battle 웨이브마다 (적 id, 배치 프리셋) 목록.</summary>
    public static List<List<(int id, int preset)>> LoadWaves(string path)
    {
        var waves = new List<List<(int, int)>>();
        foreach (var line in File.ReadAllLines(path))
        {
            var m = Regex.Match(line.Trim(), @"^EID\s+(.*)$");
            if (!m.Success) continue;
            var wave = new List<(int, int)>();
            foreach (var token in m.Groups[1].Value.Split('/'))
            {
                var p = token.Trim().Split('-');
                if (p.Length == 2 && int.TryParse(p[0], out int id) && int.TryParse(p[1], out int preset)) wave.Add((id, preset));
            }
            if (wave.Count > 0) waves.Add(wave);
        }
        return waves;
    }

    private static NamoDeckCreate DeckCreate => BalanceArena.DeckCreate;

    public static IEnumerator Run(List<BalanceArenaPvp.UnitSpec> ally, List<List<(int id, int preset)>> waves, int world, int startLevel, int levelStep,
        int maxWaves, float waveTimeout, int seed, Result result)
    {
        BalanceArena.ClearArena();
        float settle = Time.time + 0.5f;
        while (Time.time < settle) yield return null;
        Random.InitState(seed);
        DeckCreate.SetNotLose();

        var center = (Transform)typeof(NamoDeckCreate).GetField("centerPos", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(DeckCreate);
        var allies = new List<Namo>();
        foreach (var u in ally)
        {
            Vector3 pos = (Vector3)((u.pos / 100f - new Vector2(0.5f, 0.5f)) * 5f) + center.position + new Vector3(0, -1.5f, 0);
            allies.Add(DeckCreate.Spawn(u.id, pos, u.stat, NemoStageStatGetter.GetNull(), true, u.skill2, u.skill3, Team.White));
        }
        result.allyMaxHpSum = allies.Sum(n => n.GetHpm());
        var lastHp = allies.ToDictionary(n => n, n => n.GetHp());
        var disposables = new CompositeDisposable();
        var enemyStatDb = DatabaseCenter.Get<NormalEnemyStatDatabase>();
        var nemoInfo = DatabaseCenter.Get<NemoInfoDatabase>();
        float start = Time.time;

        for (int w = 0; w < maxWaves; w++)
        {
            var spec = waves[w % waves.Count];
            int level = Mathf.Min(startLevel + w * levelStep, 100);
            EnemyStat es = enemyStatDb.GetEnemyStat(world, level);
            var enemies = new List<Namo>();
            foreach (var (id, preset) in spec)
            {
                var stat = nemoInfo.GetNemoDefaultStat(id);
                stat.hp = stat.hpFactor * es.hp;
                stat.damage = stat.attFactor * es.attack;
                Vector2 p = StageFlowInfoDatabase.POSITION_PRESET.TryGetValue(preset, out var pp) ? pp : (Vector2)center.position;
                var e = DeckCreate.Spawn(id, p, stat, NemoStageStatGetter.GetNull(), false, false, false, Team.Black);
                enemies.Add(e);
                disposables.Add(e.OnHitDamage.Subscribe(hit =>
                {
                    if (hit.Item1 == null) return;
                    int aid = hit.Item1.GetId();
                    result.damageByUnit.TryGetValue(aid, out float sum);
                    result.damageByUnit[aid] = sum + hit.Item2;
                }));
            }
            float waveStart = Time.time;
            bool wiped = false;
            while (true)
            {
                foreach (var n in allies)
                {
                    float hp = n.gameObject.activeSelf ? n.GetHp() : 0;
                    if (hp > lastHp[n] && lastHp[n] > 0) result.allyHealed += hp - lastHp[n];
                    lastHp[n] = hp;
                }
                int alive = enemies.Count(e => e.gameObject.activeSelf && e.GetHp() > 0);
                if (alive == 0) break;
                if (allies.All(n => !n.gameObject.activeSelf || n.GetHp() <= 0)) { wiped = true; break; }
                if (Time.time - waveStart > waveTimeout) { wiped = true; break; }
                yield return null;
            }
            result.kills += enemies.Count(e => !e.gameObject.activeSelf || e.GetHp() <= 0);
            if (wiped) break;
            result.wavesCleared++;
            result.waveTimes.Add(Time.time - waveStart);
            // 남은 소환물·투사체 정리 시간
            float gap = Time.time + 0.5f;
            while (Time.time < gap) yield return null;
        }
        result.elapsed = Time.time - start;
        disposables.Dispose();
        BalanceArena.ClearArena();
    }
}
