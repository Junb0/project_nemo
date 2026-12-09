#!/usr/bin/env bash
# Golden Master 자동 검증 보고서가 새로 생길 때까지 기다렸다가 요약만 출력한다.
# 자동 검증을 시작한 직후에 실행한다. 사용: tools/gm_wait.sh [최대 대기 초, 기본 330]
# 출력: 첫 줄(결과: 모두 차이 0 / 차이 있음 / 중단)과, 차이가 0이 아닌 줄만.
D="$(cd "$(dirname "$0")/.." && pwd)/GoldenMaster/dumps"
before=$(ls -t "$D"/autorun_*.txt 2>/dev/null | head -1)
limit=${1:-330}
for ((i = 0; i < limit; i += 3)); do
  f=$(ls -t "$D"/autorun_*.txt 2>/dev/null | head -1)
  if [ -n "$f" ] && [ "$f" != "$before" ]; then
    head -1 "$f"
    tail -n +2 "$f" | grep -v "차이 0개" | head -40
    exit 0
  fi
  sleep 3
done
echo "시간 초과: 자동 검증 보고서가 생기지 않았다"
exit 1
