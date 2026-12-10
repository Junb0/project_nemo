"""스팀판 난이도 측정(docs/steam/PLAN.md 3-1). 개발 빌드(Builds/SteamBench/NemoBench.exe)를 여러 개 동시에 띄워 캠페인 판을 자동 플레이한다.

  python BalanceTest/steam/sim.py <이름> --runs 1,2,3 --n 20 --hp 50,60,70 --atk 5,6,7 [--jobs 8]

판마다 '평균 플레이어' 세이브를 만든다: 그 판을 처음 여는 시점의 해금 유닛 · 연구소 · 숙련 · 도감(아래 player()).
덱은 해금 유닛에서 무작위(앞줄 1명 이상, 딜러 1명 이상, 서포터 1명까지). 선택은 게임의 자동 전투(첫 후보, 유물은 공격력 · 체력이 가장 높은 유닛)가 한다.
결과: BalanceTest/results/steam_<이름>/ 에 판별 SteamMetrics jsonl, 화면에 요약 표.
"""
import argparse, csv, glob, json, math, os, random, re, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor
sys.stdout.reconfigure(encoding='utf-8')
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
EXE = os.path.join(ROOT, 'Builds', 'SteamBench', 'NemoBench.exe')

src = open(os.path.join(ROOT, 'Assets/Script/Single/SteamCampaign.cs'), encoding='utf-8-sig').read()
START = [1001, 1002, 1003, 1004, 1006, 1024]
RUNS = {}
for m in re.finditer(r'new Run \{ no = (\d+),.*?waves = (\d+),.*?midBoss = (\d+), finalBosses = new\[\] \{([^}]*)\}, unlockUnits = new\[\] \{([^}]*)\}, deckSlots = (\d)', src):
    RUNS[int(m[1])] = dict(waves=int(m[2]), bosses=(m[3] != '0') + len(m[4].split(',')), unlock=[int(x) for x in m[5].split(',')], slots=int(m[6]))
RUNS[101] = dict(waves=420, bosses=0, unlock=[], slots=5); RUNS[102] = dict(waves=33, bosses=15, unlock=[], slots=5)  # 엔딩 뒤 모드(SteamMission)
MODE = {101: 'Endless', 102: 'BossRush'}
GRADE, DAILY, TIME = 0, False, 1500  # --grade · --daily · --timeout
ROLE = {int(r['id']): r['roleType'] for r in csv.DictReader(open(os.path.join(ROOT, 'Assets/Table/Nemo/nemo_type.csv'), encoding='utf-8-sig'))}
LAB = {int(r['id']): r for r in csv.DictReader(open(os.path.join(ROOT, 'Assets/Table/Lab/steam_lab_tree_info.csv'), encoding='utf-8-sig'))}
TRIES = [1.0, 1.1, 1.3, 1.3, 1.4, 1.5, 1.7, 1.8, 2.0]  # 설계 문서의 예상 도전 횟수

def player(no, rng):
    """no판을 처음 여는 평균 플레이어의 세이브와 덱."""
    medals, attempts, since = 0.0, 0, {u: 0 for u in START}
    last = 10 if no > 100 or GRADE or DAILY else no  # 엔딩 뒤면 9판을 다 깬 세이브
    for k in range(1, last):
        r, t = RUNS[k], int(TRIES[k - 1]) + (rng.random() < TRIES[k - 1] % 1)
        medals += r['waves'] + 5 * r['bosses'] + 20 + (t - 1) * r['waves'] * 0.6 + 10
        attempts += t
        for u in since: since[u] += t
        for u in r['unlock']: since[u] = 0
    lab = {}
    while True:  # 살 수 있는 것 중 싼 것부터
        can = []
        for i, r in LAB.items():
            lv, cost = lab.get(i, 0), int(r['level_up_cost'])
            need = [p.split(':') for p in r['prerequisites'].split(',') if p]
            if lv < int(r['max_level']) and cost <= medals and all(lab.get(int(a), 0) >= int(b) for a, b in need): can.append((cost, rng.random(), i))
        if not can: break
        c, _, i = min(can); medals -= c; lab[i] = lab.get(i, 0) + 1
    while True:
        deck = rng.sample(sorted(since), RUNS[no]['slots'])
        roles = [ROLE[u] for u in deck]
        if 'Tank' in roles and 'Dealer' in roles and roles.count('Support') <= 1: break
    runs = {u: sum(rng.random() < 0.6 for _ in range(n)) for u, n in since.items()}
    codex = list(range(514, 514 + int(112 * (1 - math.exp(-8 * attempts / 112)))))
    save = {'SteamMeta': dict(version=1, medals=int(medals), medalsEarnedTotal=0, labLevels=lab, unitRuns=runs, artifactCodex=codex),
            'SteamCampaign': dict(version=1, runs=[dict(run=k, tries=1, clears=1, bestWave=RUNS[k]['waves'], firstClearUnix=1) for k in range(1, last)])}
    if GRADE: save['SteamMeta']['runGrades'] = {str(no): GRADE - 1}
    return save, deck

def one(job):
    no, i, hp, atk, out, seed = job
    rng = random.Random(seed * 1000 + no * 100 + i)
    save, deck = player(no, rng)
    d = os.path.join(out, f'r{no}_{i:03d}'); os.makedirs(d, exist_ok=True)
    sp = os.path.join(d, 'save.json'); json.dump(save, open(sp, 'w'))
    args = [EXE, '-batchmode', '-nographics', '-steamsim', '-simrun', str(no), '-simsave', sp, '-simdeck', ','.join(map(str, deck)), '-simout', d, '-logFile', os.path.join(d, 'player.log')]
    if GRADE: args += ['-simgrade', str(GRADE)]
    if no in MODE or DAILY: args += ['-simmode', MODE.get(no, 'Daily')]
    if hp: args += ['-simhp', str(hp)]
    if atk: args += ['-simatk', str(atk)]
    t = time.time()
    try: code = subprocess.run(args, timeout=TIME, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL).returncode
    except subprocess.TimeoutExpired: code = -1
    r = dict(no=no, i=i, hp=hp, atk=atk, deck=deck, lab=sum(save['SteamMeta']['labLevels'].values()), code=code, real=time.time() - t, result='?')
    rows = [json.loads(l) for f in glob.glob(os.path.join(d, '*.jsonl')) for l in open(f, encoding='utf-8')]
    ends = [x for x in rows if x['event'] == 'run_end']
    waves = [x for x in rows if x['event'] == 'wave_end' and x['type'] in ('battle', 'boss')]
    r.update(waves=[(x['wave'], x['type'], x['result'], x['game_sec'], x['hp_percent'], x['damage']) for x in waves], revived=any(x['event'] == 'revive_used' for x in rows))
    if ends: r.update(result=ends[0]['result'], wave=ends[0]['wave'], auto=True)
    return r

def summary(res):
    print('| 판 | 체력/공격 | 횟수 | 클리어 | 부활 없이 | 전투 1웨이브(초) | 보스(초) | 전투 합(분) | 예상 판 길이(분) | 진 웨이브 |\n|---|---|---|---|---|---|---|---|---|---|')
    avg = lambda l: sum(l) / len(l) if l else 0
    for key in sorted({(r['no'], r['hp'], r['atk']) for r in res}):
        g = [r for r in res if (r['no'], r['hp'], r['atk']) == key]; ok = [r for r in g if r['result'] in ('clear', 'wipe')]
        c = [r for r in ok if r['result'] == 'clear']
        b = [w[3] for r in c for w in r['waves'] if w[1] == 'battle']; s = [w[3] for r in c for w in r['waves'] if w[1] == 'boss']
        fight = avg([sum(w[3] for w in r['waves']) for r in c]) / 60
        n = RUNS[key[0]]; nb = len([w for w in c[0]['waves']]) if c else 0
        choose = (n['waves'] - nb) * 29 / 60 + 3  # 이벤트 35초 · 보상 25초, 덱 편성 · 결과 3분(설계 가정)
        print(f"| {key[0]} | {key[1]}/{key[2]} | {len(ok)}/{len(g)} | {len(c)/max(1,len(ok)):.0%} | {sum(not r['revived'] for r in c)/max(1,len(ok)):.0%} | {avg(b):.0f} | {avg(s):.0f} | {fight:.1f} | {fight+choose:.1f} | {' '.join(str(r['wave']) for r in ok if r['result']=='wipe')} |")

if __name__ == '__main__':
    ap = argparse.ArgumentParser(); ap.add_argument('name'); ap.add_argument('--runs', default='1'); ap.add_argument('--n', type=int, default=8)
    ap.add_argument('--hp', default=''); ap.add_argument('--atk', default=''); ap.add_argument('--jobs', type=int, default=8); ap.add_argument('--seed', type=int, default=1)
    ap.add_argument('--grade', type=int, default=0); ap.add_argument('--daily', action='store_true'); ap.add_argument('--timeout', type=int, default=1500)
    a = ap.parse_args(); GRADE, DAILY, TIME = a.grade, a.daily, a.timeout; out = os.path.join(ROOT, 'BalanceTest', 'results', 'steam_' + a.name); os.makedirs(out, exist_ok=True)
    runs = [int(x) for x in a.runs.split(',')]
    hp = [float(x) for x in a.hp.split(',')] if a.hp else [0] * len(runs); atk = [float(x) for x in a.atk.split(',')] if a.atk else [h / 10 for h in hp]
    jobs = [(no, i, h, k, os.path.join(out, f'{no}_{h:g}_{k:g}'), a.seed) for no, h, k in zip(runs, hp, atk) for i in range(a.n)]
    t = time.time()
    with ThreadPoolExecutor(a.jobs) as ex: res = list(ex.map(one, jobs))
    with open(os.path.join(out, 'result.jsonl'), 'a', encoding='utf-8') as f:
        for r in res: f.write(json.dumps(r) + '\n')
    summary(res); print(f'{len(res)}판, {time.time()-t:.0f}초')
