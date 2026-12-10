"""스팀판 현지화 원문 모으기(docs/steam/PLAN.md 3-3).
표(유닛 · 유물 · 축복 · 속성 · 이벤트 · 키워드 · 스킬)와 전투 화면 프리팹 글자를 모아 Assets/Resources/SteamText/db_text.csv를 갱신한다.
이미 있는 번역은 한국어 원문이 그대로면 남기고, 원문이 바뀌면 영어를 비우고 en_status를 '원문 바뀜'으로 둔다.
python tools/steam_text_extract.py          갱신
python tools/steam_text_extract.py --todo   영어가 빈 줄만 '키<TAB>원문'으로 출력
"""
import csv, glob, io, os, re, sys

OUT = 'Assets/Resources/SteamText/db_text.csv'
KO = re.compile('[가-힣]')
T = 'Assets/Table/'
# (접두사, 파일, id 열, 열 이름들). 게임이 읽는 방식(<br>, <c>)은 그대로 두고 SteamText가 읽을 때 바꾼다.
TABLES = [
    ('unit', 'nemo_info.csv', 'id', ['name']),
    ('enemy', 'nemo_info_enemy.csv', 'id', ['name']),
    ('artifact', 'Artifact/stage_artifact.csv', 'id', ['name', 'description', 'effect_name', 'effect_desc']),
    ('blessing', 'Artifact/stage_blessing.csv', 'id', ['name', 'description']),
    ('trait', 'Artifact/stage_typebonus.csv', 'id', ['name'] + [f'desc{i}' for i in range(1, 16)]),
    ('event', 'Event/stage_event.csv', 'id', ['name', 'desc']),  # 선택지 글자는 프리팹에, 결과 문구는 코드에 있다
    ('keyword', 'stage/keyword.csv', 'id', ['name', 'desc', 'category']),
    ('skill', 'Nemo/nemo_skill.csv', 'unit_id', [f'unit_skill{i}_{k}' for i in (1, 2, 3) for k in ('name', 'effect')]),
]
# 전투 씬과, 씬이 GUID로 부르는 프리팹 · 전투 중 주소로 부르는 프리팹(이벤트 화면 등)
ROOTS = ['Assets/Scenes/StageTest.unity', 'Assets/Scenes/LoginScene.unity'] + sorted(glob.glob('Assets/Prefab/**/*.prefab', recursive=True))
STAGE_PREFAB = re.compile(r'/(Stage|EventList)/', re.I)


def prefabs():
    guid = {}
    for m in glob.glob('Assets/**/*.prefab.meta', recursive=True):
        guid[re.search('guid: ([0-9a-f]+)', open(m, encoding='utf-8').read())[1]] = m[:-5].replace(os.sep, '/')
    todo = [p.replace(os.sep, '/') for p in ROOTS if p.endswith('.unity') or STAGE_PREFAB.search(p.replace(os.sep, '/'))]
    done = []
    while todo:
        p = todo.pop()
        if p in done or not os.path.isfile(p): continue
        done.append(p)
        todo += [guid[g] for g in set(re.findall('guid: ([0-9a-f]+)', open(p, encoding='utf-8', errors='ignore').read())) if g in guid]
    return sorted(done)


# 스팀판에서 설명이 다른 축복(골드 → 원정 훈장)은 코드에 있다
STEAM_BLESSING = dict(re.findall(r'\{ (\d+), "([^"]+)" \}', open('Assets/Script/DB/Stage/Artifact/BlessingInfoDB.cs', encoding='utf-8-sig').read()))


def tables():
    for prefix, f, idc, cols in TABLES:
        for r in csv.DictReader(open(T + f, encoding='utf-8-sig')):
            for c in cols:
                v = (r.get(c) or '').strip()
                v = STEAM_BLESSING.get(r[idc].strip(), v) if prefix == 'blessing' and c == 'description' else v
                if v and KO.search(v): yield f'{prefix}.{r[idc].strip()}.{c}', v


def unity_text(v):
    v = v.strip()
    if v.startswith('"') and v.endswith('"'):
        v = re.sub(r'\s*\n\s*', ' ', v[1:-1])
        return re.sub(r'\\(u[0-9A-Fa-f]{4}|x[0-9A-Fa-f]{2}|.)', lambda m: chr(int(m[1][1:], 16)) if len(m[1]) > 1 else {'n': '\n', 'r': '', 't': '\t'}.get(m[1], m[1]), v)
    return v.strip("'")


def labels():
    """프리팹 · 씬에 박힌 글자. 키는 원문 그대로 찾으므로 번호만 붙인다."""
    seen = {}
    for p in prefabs():
        s = open(p, encoding='utf-8', errors='ignore').read()
        # 프리팹 값과, 프리팹 변형 · 씬에서 덮어쓴 값(propertyPath: m_text)
        for m in re.finditer(r'^ +(?:m_[tT]ext|propertyPath: m_text\n +value): ("(?:[^"\\]|\\.)*"|[^\n]*)', s, re.M | re.S):
            v = unity_text(m[1]).strip()
            if KO.search(v): seen.setdefault(v, p)
    return seen


def main():
    sys.stdout.reconfigure(encoding='utf-8')
    old = {r['key']: r for r in csv.DictReader(open(OUT, encoding='utf-8-sig'))} if os.path.exists(OUT) else {}
    if '--todo' in sys.argv:
        for r in old.values():
            if not r['en']: print(r['key'] + '\t' + r['ko'].replace('\n', '\\n'))
        return
    rows = dict(tables())
    byko = {r['ko']: k for k, r in old.items() if k.startswith('label.')}
    n = max([int(k.split('.')[1]) for k in byko.values()] or [0])
    for v in labels():
        v = v.replace('\n', '\\n')
        if v not in byko: n += 1; byko[v] = f'label.{n}'
        rows[byko[v]] = v
    out = io.StringIO(); w = csv.writer(out, lineterminator='\n'); w.writerow(['key', 'ko', 'en', 'en_status'])
    for k, ko in rows.items():
        r = old.get(k)
        if r and r['ko'] == ko: w.writerow([k, ko, r['en'], r['en_status']])
        else: w.writerow([k, ko, '', '원문 바뀜' if r else ''])
    open(OUT, 'w', encoding='utf-8-sig', newline='').write(out.getvalue())
    print(len(rows), '줄, 영어 빈 줄', sum(1 for k, v in rows.items() if not (old.get(k) and old[k]['ko'] == v and old[k]['en'])))


if __name__ == '__main__': main()
