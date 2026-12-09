"""밸런스 테스트 결과(results/run_*.jsonl)를 유닛별 표로 정리한다.
사용: python BalanceTest/analyze.py [결과 파일] → BalanceTest/results/summary.json 과 표 출력."""
import csv
import glob
import json
import os
import sys

ROOT = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(ROOT)
WEAPON = {5006: '롱소드', 5016: '카타나', 5026: '창', 5036: '리볼버', 5046: '스태프', 5056: '단검'}
OPTION = {1: '공격력', 2: '체력', 3: '치명확률', 4: '치명피해', 5: '쿨감', 6: '스킬피해', 7: '공속'}

path = sys.argv[1] if len(sys.argv) > 1 else max(glob.glob(os.path.join(ROOT, 'results', 'run_*.jsonl')), key=os.path.getmtime)
rows = [json.loads(l) for l in open(path, encoding='utf-8') if l.strip()]

names = {}
for r in csv.DictReader(open(os.path.join(REPO, 'Assets/Table/nemo_info.csv'), encoding='utf-8-sig')):
    names[int(r['id'])] = (r['name'], int(r['grade']))
types = {}
for r in csv.DictReader(open(os.path.join(REPO, 'Assets/Table/Nemo/nemo_type.csv'), encoding='utf-8-sig')):
    types[int(r['id'])] = (r['attackType'], r['roleType'])


def build_key(r):
    return (r['weaponA'], r['weaponB'], tuple(r['options']))


def build_text(wa, wb, options):
    w = WEAPON.get(wa, wa) + ('×2' if wa == wb else '+' + WEAPON.get(wb, wb))
    if not options:
        return w + ' / 잠재 없음'
    counts = {}
    for o in options:
        counts[o] = counts.get(o, 0) + 1
    return w + ' / ' + ' '.join(f'{OPTION[o]}{n}' for o, n in sorted(counts.items(), key=lambda p: -p[1]))


units = {}
for r in rows:
    if 'unit' not in r or r.get('tag') == 'probe':
        continue
    u = units.setdefault(r['unit'], {'sims': [], 'summary': None})
    if r.get('tag') == 'summary':
        u['summary'] = r
    else:
        u['sims'].append(r)

out = []
for uid in sorted(units):
    u = units[uid]
    s = u['summary']
    if s is None:
        continue
    sims = u['sims']
    objective = s['objective']
    obj = [r for r in sims if r['scenario'] == objective]
    weapon_scores = {r['weaponA']: r['score'] for r in obj if r['tag'] == 'weapon'}
    no_pot = max((r for r in obj if r['tag'] in ('weapon', 'weaponMix')), key=lambda r: r['score'])
    best = max((r for r in obj if r['tag'] in ('pure', 'mix')), key=lambda r: r['score'])
    pure = {r['options'][0]: r['score'] for r in obj if r['tag'] == 'pure'}

    def scenario_value(scenario, tag_pot, tag_best):
        if scenario == objective:
            return no_pot, best
        a = next(r for r in sims if r['scenario'] == scenario and r['tag'] == tag_pot)
        b = next(r for r in sims if r['scenario'] == scenario and r['tag'] == tag_best)
        return a, b

    result = {
        'id': uid, 'name': names.get(uid, ('?', 0))[0], 'rarity': names.get(uid, ('?', 0))[1],
        'attackType': types[uid][0], 'role': types[uid][1], 'objective': objective,
        'build': build_text(best['weaponA'], best['weaponB'], best['options']),
        'noPotentialBuild': build_text(no_pot['weaponA'], no_pot['weaponB'], []),
        'weaponScores': {WEAPON[w]: v for w, v in weapon_scores.items()},
        'pureGain': {OPTION[o]: (v / no_pot['score'] - 1) * 100 for o, v in pure.items()},
        'att': best['att'], 'hpm': best['hpm'], 'crit': best['crit'], 'critDmg': best['critDmg'], 'animSpeed': best['animSpeed'],
        'summonPeak': max(r['summonPeak'] for r in sims),
    }
    for scenario in ('single', 'multi', 'survive'):
        a, b = scenario_value(scenario, 'finalNoPotential', 'final')
        if scenario == 'survive':
            result[scenario] = {'noPotential': a['deathTime'] if a['deathTime'] >= 0 else 60, 'best': b['deathTime'] if b['deathTime'] >= 0 else 60,
                                'dpsWhileSurviving': b['dps']}
        else:
            result[scenario] = {'noPotential': a['dps'], 'best': b['dps']}
    out.append(result)

json.dump(out, open(os.path.join(ROOT, 'results', 'summary.json'), 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
print(f'{len(out)}명 정리 ({path})')
for r in sorted(out, key=lambda r: -r['single']['best']):
    print(f"{r['id']} {r['name']:<8} {r['role']:<7} 단일 {r['single']['best']/1e6:6.1f}M  다수 {r['multi']['best']/1e6:6.1f}M  생존 {r['survive']['best']:4.1f}s  | {r['build']}")
