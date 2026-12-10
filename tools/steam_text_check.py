"""스팀판 문자열 표 검사: 코드가 쓰는 키가 표에 있는지, {n} 자리가 두 언어에서 같은지, Single/ 화면 코드에 한국어가 남았는지."""
import csv, glob, re, sys
sys.stdout.reconfigure(encoding='utf-8')
rows = list(csv.DictReader(open('Assets/Resources/SteamText/steam_text.csv', encoding='utf-8-sig')))
keys = {r['key'] for r in rows}; bad = 0
if len(keys) != len(rows): bad += 1; print('겹치는 키가 있음')
src = {f: open(f, encoding='utf-8-sig').read() for f in glob.glob('Assets/Script/**/*.cs', recursive=True) if not f.endswith('SteamCs.cs') and __import__('os').path.isfile(f)}
used = set()
for f, s in src.items():
    if 'SteamText' not in s: continue
    used |= set(re.findall(r'\bT\(\s*"([\w.]+)"', s))
    if 'SteamTutorial' in f: used |= {k for k in keys if k.startswith('tutorial.')}
    for pre in re.findall(r'\bT\("([\w.]+\.)" \+', s): used |= {k for k in keys if k.startswith(pre)}
    used |= set(re.findall(r'"(tutorial\.[\w.]+)"', s))
for k in sorted(u for u in used if not u.endswith('.') and u not in keys): bad += 1; print('표에 없는 키:', k)
for r in rows:
    if not r['en']: bad += 1; print('영어 빔:', r['key'])
    if set(re.findall(r'\{\d\}', r['ko'])) != set(re.findall(r'\{\d\}', r['en'])): bad += 1; print('{n} 다름:', r['key'])
for r in sorted(keys - used):
    if not r.startswith('region.'): print('안 쓰는 키(참고):', r)
for f, s in src.items():
    if 'Single' not in f or re.search(r'Dev|SelfTest|Metrics|SteamText|Campaign|SteamLog|SteamMission', f): continue
    for i, l in enumerate(s.splitlines(), 1):
        c = re.sub(r'//.*', '', l)
        if re.search(r'"[^"]*[가-힣]', c) and 'Debug.Log' not in c: bad += 1; print(f'한국어 남음: {f}:{i} {c.strip()[:90]}')
# 게임 표 · 프리팹에서 뽑은 글자(tools/steam_text_extract.py)
db = list(csv.DictReader(open('Assets/Resources/SteamText/db_text.csv', encoding='utf-8-sig')))
MARK = r'\[\d+|\(skill[^)]*\)|\{\d\}|<[^>]+>'
for r in db:
    if not r['en']: bad += 1; print('영어 빔:', r['key'])
    elif sorted(re.findall(MARK, r['ko'])) != sorted(re.findall(MARK, r['en'])): bad += 1; print('표시 글자 다름:', r['key'])
print(f'표 · 프리팹 글자 {len(db)}줄, 초벌 {sum(r["en_status"] == "초벌" for r in db)}줄 (원본 표를 고쳤으면 steam_text_extract.py를 다시 돌린다)')
print(f'키 {len(keys)}개, 초벌 {sum(r["en_status"] == "초벌" for r in rows)}개, 문제 {bad}개')
sys.exit(bad > 0)
