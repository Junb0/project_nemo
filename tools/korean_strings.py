"""코드에 박힌 한국어 문자열을 센다(주석 · 로그 · 에디터 속성 제외). docs/steam/PLAN.md 3-3.
python tools/korean_strings.py            폴더별 개수
python tools/korean_strings.py Stage      경로에 그 말이 든 파일의 문자열을 모두 출력
"""
import collections, glob, os, re, sys

STR = re.compile(r'\$?@?"(?:[^"\\]|\\.)*"')
KO = re.compile('[가-힣]')
TOKEN = re.compile(r'"(?:[^"\\\n]|\\.)*"|//[^\n]*|/\*.*?\*/', re.S)
SKIP = re.compile(r'Debug\.Log|Header\(|Tooltip\(|MenuItem|Exception\(|CreateAssetMenu|Log\(')


def strip_comments(s):
    return TOKEN.sub(lambda m: m[0] if m[0][0] == '"' else re.sub(r'[^\n]', ' ', m[0]), s)


def hits(path):
    s = strip_comments(open(path, encoding='utf-8-sig', errors='replace').read())
    return [(i, m) for i, l in enumerate(s.split('\n'), 1) if not SKIP.search(l) for m in STR.findall(l) if KO.search(m)]


def scan():
    out = {}
    for f in glob.glob('Assets/Script/**/*.cs', recursive=True):
        if os.path.isfile(f):
            h = hits(f)
            if h: out[f.replace(os.sep, '/')] = h
    return out


if __name__ == '__main__':
    sys.stdout.reconfigure(encoding='utf-8')
    found = scan()
    if len(sys.argv) > 1:
        for f, h in found.items():
            if sys.argv[1] in f:
                for i, m in h: print(f'{f[14:]}:{i} {m}')
    else:
        d = collections.Counter()
        for f, h in found.items(): d[os.path.dirname(f)[14:]] += len(h)
        for k, v in d.most_common(): print(v, k)
        print('합계', sum(d.values()), '개, 파일', len(found))
