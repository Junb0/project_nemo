"""측정한 기본 DPS와 스탯 민감도로 모든 장비 조합의 DPS를 계산한다.
사용: python BalanceTest/model.py <측정 jsonl ...> [--check 검증용 jsonl ...]
- 공격력: DPS가 아웃게임 공격력에 비례한다고 본다.
- 치명: 기대 배율 1 + min(확률,100)/100 × 치명피해/100. 치명이 적용되는 피해 비율 f는 치명확률·치명피해 6줄 전투로 유닛별로 구한다.
- 공속·스킬피해·쿨감: 잠재 6줄로 잰 전투 결과에서 유닛별 민감도를 구해 선형으로 적용(쿨감은 1/(1-쿨감) 기준).
결과: BalanceTest/results/model.json, 표 출력."""
import csv
import itertools
import json
import os
import sys

ROOT = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(ROOT)
WEAPON = {5006: '롱소드', 5016: '카타나', 5026: '창', 5036: '리볼버', 5046: '스태프', 5056: '단검'}
OPTION = {1: '공격력', 2: '체력', 3: '치명확률', 4: '치명피해', 5: '쿨감', 6: '스킬피해', 7: '공속'}

args = sys.argv[1:]
data_files = args[:args.index('--check')] if '--check' in args else args
check_files = args[args.index('--check') + 1:] if '--check' in args else []
rows = [json.loads(l) for path in data_files for l in open(path, encoding='utf-8') if l.strip()]
names = {int(r['id']): r['name'] for r in csv.DictReader(open(os.path.join(REPO, 'Assets/Table/nemo_info.csv'), encoding='utf-8-sig'))}
types = {int(r['id']): r['roleType'] for r in csv.DictReader(open(os.path.join(REPO, 'Assets/Table/Nemo/nemo_type.csv'), encoding='utf-8-sig'))}

stat = {}   # (unit, wa, wb, option) -> row
base = {}
sens = {}
for r in rows:
    if r.get('tag') == 'stat':
        stat[(r['unit'], r['weaponA'], r['weaponB'], r['option'])] = r
    elif r.get('tag') == 'base' and r['unit'] not in base:
        base[r['unit']] = r['dps']
    elif r.get('tag') == 'sens':
        sens[(r['unit'], r['options'][0])] = r['dps']


def vec(r):
    return {
        'dmg': r['damage'], 'cr': r['crit'], 'cd': r['critDmg'], 'as': r['attackSpeed'],
        'sd': r['skillDamage'][0], 'cdr': r['skillCoolTime'][0],
    }


def stats_of(unit, wa, wb, options):
    """무기 조합 + 잠재 줄들의 스탯. 잠재 한 줄의 효과는 같은 무기 조합의 (옵션 o 한 줄 - 없음)이고 줄 수에 선형."""
    wa, wb = min(wa, wb), max(wa, wb)
    s = vec(stat[(unit, wa, wb, 0)])
    for o in options:
        d = vec(stat[(unit, wa, wb, o)])
        z = vec(stat[(unit, wa, wb, 0)])
        for k in s:
            s[k] += d[k] - z[k]
    return s


def crit(s):
    return 1 + min(s['cr'], 100) / 100 * s['cd'] / 100


def cdr_x(s):
    return 100 / max(1e-6, 100 - s['cdr'])


def coefficients(unit):
    s0 = stats_of(unit, 5006, 5006, [])
    d0 = base[unit]
    k = {}
    for o, key, f in ((7, 'as', lambda s: s['as']), (6, 'sd', lambda s: s['sd']), (5, 'cdr', cdr_x)):
        s6 = stats_of(unit, 5006, 5006, [o] * 6)
        span = f(s6) - f(s0)
        k[key] = (sens[(unit, o)] / d0 - 1) / span if span else 0
    # 치명이 적용되는 비율 f: D ∝ (1-f) + f·C. 치명확률 6줄과 치명피해 6줄에서 각각 풀어 평균, 0~1로 자른다.
    fs = []
    for o in (3, 4):
        if (unit, o) not in sens:
            continue
        c0, c6 = crit(s0), crit(stats_of(unit, 5006, 5006, [o] * 6))
        g = sens[(unit, o)] / d0
        if abs(c6 - c0) > 1e-6:
            fs.append((g - 1) / ((c6 - 1) - g * (c0 - 1)))
    k['critFraction'] = min(1.0, max(0.0, sum(fs) / len(fs))) if fs else 1.0
    return s0, d0, k


def predict(unit, wa, wb, options, coef=None):
    s0, d0, k = coef or coefficients(unit)
    s = stats_of(unit, wa, wb, options)
    f = k['critFraction']
    v = d0 * (s['dmg'] / s0['dmg']) * ((1 - f) + f * crit(s)) / ((1 - f) + f * crit(s0))
    v *= max(0.0, 1 + k['as'] * (s['as'] - s0['as']))
    v *= max(0.0, 1 + k['sd'] * (s['sd'] - s0['sd']))
    v *= max(0.0, 1 + k['cdr'] * (cdr_x(s) - cdr_x(s0)))
    return v


units = sorted(u for u in base if all((u, o) in sens for o in (5, 6, 7)))
pairs = [(a, b) for i, a in enumerate(WEAPON) for b in list(WEAPON)[i:]]
combos = list(itertools.combinations_with_replacement(range(1, 8), 6))
out = []
for u in units:
    coef = coefficients(u)
    best = max(((predict(u, a, b, list(c), coef), a, b, c) for a, b in pairs for c in combos), key=lambda t: t[0])
    no_pot = max(((predict(u, a, b, [], coef), a, b) for a, b in pairs), key=lambda t: t[0])
    pure = {OPTION[o]: predict(u, best[1], best[2], [o] * 6, coef) / predict(u, best[1], best[2], [], coef) - 1 for o in range(1, 8)}
    out.append({
        'id': u, 'name': names[u], 'role': types[u],
        'baseDps': coef[1], 'sensitivity': coef[2],
        'noPotential': {'dps': no_pot[0], 'weapons': [no_pot[1], no_pot[2]]},
        'best': {'dps': best[0], 'weapons': [best[1], best[2]], 'options': list(best[3])},
        'pureGain': pure,
    })

json.dump(out, open(os.path.join(ROOT, 'results', 'model.json'), 'w', encoding='utf-8'), ensure_ascii=False, indent=1)


def text(a, b, opts):
    w = WEAPON[a] + ('×2' if a == b else '+' + WEAPON[b])
    cnt = {}
    for o in opts:
        cnt[OPTION[o]] = cnt.get(OPTION[o], 0) + 1
    return w + ' / ' + (' '.join(f'{k}{v}' for k, v in sorted(cnt.items(), key=lambda p: -p[1])) or '잠재 없음')


for r in sorted(out, key=lambda r: -r['best']['dps']):
    k = r['sensitivity']
    print(f"{r['id']} {r['name']:<7} {r['role']:<7} 기본 {r['baseDps']/1e6:5.1f}M  최적 {r['best']['dps']/1e6:6.1f}M  "
          f"| {text(*r['best']['weapons'], r['best']['options'])}  (공속k {k['as']:.2f} 스피k {k['sd']*100:.2f} 쿨k {k['cdr']:.2f} 치명f {k['critFraction']:.2f})")

# 검증: 다른 결과 파일의 실제 전투값과 계산값 비교
for path in check_files:
    errs = []
    for l in open(path, encoding='utf-8'):
        r = json.loads(l)
        if r.get('scenario') != 'single' or r.get('unit') not in units or 'weaponA' not in r:
            continue
        p = predict(r['unit'], r['weaponA'], r['weaponB'], r['options'])
        errs.append((r['unit'], r['tag'], text(r['weaponA'], r['weaponB'], r['options']), r['dps'], p, p / r['dps'] - 1))
    for e in errs:
        print(f"검증 {e[0]} {e[1]:<9} {e[2]:<28} 실제 {e[3]/1e6:6.2f}M 계산 {e[4]/1e6:6.2f}M 오차 {e[5]*100:+.0f}%")
    if errs:
        print('평균 절대 오차', sum(abs(e[5]) for e in errs) / len(errs) * 100, '%')
