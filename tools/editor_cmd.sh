#!/usr/bin/env bash
# MCP 없이 열린 Unity 에디터(project_nemo)에 명령을 보낸다(Assets/Editor/GoldenMaster/EditorFileTrigger.cs).
# 사용: tools/editor_cmd.sh refresh   → 컴파일까지 기다렸다가 "loaded"(성공) 또는 "compile error ..."를 출력
#       tools/editor_cmd.sh gm        → 자동 검증을 시작하고 tools/gm_wait.sh로 결과 첫 줄을 기다린다
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
T="$ROOT/Temp/editor_trigger.txt"
S="$ROOT/Temp/editor_trigger_status.txt"
cmd="${1:-status}"
rm -f "$S"
printf '%s' "$cmd" > "$T"
for ((i = 0; i < 300; i++)); do
  sleep 1
  [ -f "$S" ] || continue
  first=$(head -1 "$S")
  case "$cmd:$first" in
    refresh:compiling) idle=0; continue ;;
    refresh:"done refresh")   # 컴파일 후 도메인 리로드("loaded")나 에러를 더 기다린다. 바뀐 게 없으면 2분 뒤 끝
      idle=$((idle + 1)); [ "$idle" -lt 120 ] && continue; cat "$S"; exit 0 ;;
    refresh:loaded|refresh:compile*) cat "$S"; exit 0 ;;
    gm:"done gm"|gmsteam:"done gmsteam") exec "$ROOT/tools/gm_wait.sh" ;;
    *:done*|*:error*|*:gm*|*:compile*|*:refresh*) cat "$S"; exit 0 ;;
  esac
done
# 바뀐 스크립트가 없으면 도메인 리로드가 없어 "done refresh"에서 멈춘다.
[ -f "$S" ] && cat "$S" || echo "시간 초과: 에디터가 트리거를 읽지 않음(에디터가 열려 있나?)"
