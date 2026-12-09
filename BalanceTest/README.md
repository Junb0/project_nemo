# 밸런스 테스트

유닛을 최대 강화한 상태로 실제 전투 코드에서 싸우게 해 DPS를 잰다. 게임 코드는 바꾸지 않는다.

- 에디터 도구: `Assets/Editor/Balance/BalanceTestRunner.cs`(단계 진행·모드), `BalanceArena.cs`(전투장, 최대 강화, 장비 적용).
- 실행: `config.json`을 고친 뒤 `Tools > Balance > 유닛 밸런스 테스트 실행`. 플레이를 멈춘 상태에서 시작한다. 중단은 `Tools > Balance > 중단`.
- 결과: `results/run_*.jsonl`(git 제외). 한 줄에 전투 하나, 마지막 줄 `{"done":true}`.

## 무엇을 하나

1. top_devil fixture로 로그인 → 노멀 1-1 입장(GM 자동 검증과 같은 경로). fixture 모드라 저장·업로드가 막힌다. 스테이지는 클리어하지 않고 웨이브 적을 끄기만 한다.
2. 메모리에서만 모든 네모를 레벨 100, 등급 10, 잠재능력 5개로 만든다. 테스트용 신화 무기 두 개(레벨 100, 제련 9)를 만들어 대상 유닛에 낀다. 아웃게임 수치(연구소·보물 등)는 top_devil 값 그대로.
3. 대상 유닛 하나를 덱 생성 경로(`Resurrection`)로 소환하고 `SetNotLose()`로 패배 처리를 막는다. 허수아비(1001, 이동·사거리 0, 공격 0, 체력 10억)를 앞에 두고 30초 싸운다. 적이 받은 피해(`OnHitDamage` 합, 소환수·도트 포함) ÷ 시간 = DPS.
4. 시간: `Time.captureDeltaTime = 1/fps`로 프레임마다 게임 시간을 고정 간격으로 진행한다. 실제 게임과 같은 간격이라 정확하고, 같은 시드면 결과가 재현된다. 에디터에서 실시간의 약 2.4배 속도(전투 하나 약 13초).

**timeScale을 올려 빠르게 돌리면 안 된다.** 프레임 간격이 커지면 공격이 빠져 결과가 크게 달라진다(x10에서 궁수 DPS 7.5M → 4.5M). 같은 이유로 인게임 배속 x1.5·x2에서도 유닛별로 −29%~+32% 차이가 난다(decisions 참고).

## 모드 (`config.json`의 `mode`)

| 모드 | 내용 |
|---|---|
| `probe` | `units`를 기본 빌드로 `probeScenarios`마다 `repeat`번. `probeFps`가 있으면 프레임 간격별로 |
| `dps` | 1단계: 전 유닛 기본 빌드(롱소드×2, 잠재 없음) 1번. 2단계: 무기·잠재 탐색(느림) |
| `sens` | 계산 방식용: 유닛 × 무기 조합(21) × 잠재 한 줄의 아웃게임 스탯 기록 + 기본·공속6·스킬피해6·쿨감6 전투 |
| `builds` | `builds` 목록 `[{unit, weaponA, weaponB, options, tag, repeat}]`을 그대로 전투 |
| `full` | 생존·다수 대상까지 포함한 예전 탐색(유닛당 약 21전투, 느림) |
| `arena` | 모의 아레나(`BalanceArenaPvp.cs`). 노멀 1-1 안에서 두 덱을 맞붙인다(실제 PVP에 안 들어가 레이팅·랭킹 기록 없음). PVP 규칙 재현: 양쪽 체력 ×2, 10초 뒤 1초마다 피해 +5%, 상대 위아래 뒤집기. 양쪽 모두 `NemoStatGetter.GetNemoStatData`로 계정의 실제 성장·장비를 쓴다(이 모드는 `MaxOutAll`을 하지 않고 후보만 최대로 키운다). `arena = { allyDeck, enemyDeck, replaceList(바꿀 자리), candidates(넣어 볼 유닛), baseline, repeat, duration }`, 빠진 유닛의 장비는 들어온 유닛에게 옮긴다. 기록: 승패·시간·양쪽 남은 체력·유닛별 피해·소환수 피해·상대 유닛별 사망 시각·회복량 |
| `arenaRanker` | 랭커 실제 덱으로 모의 아레나. `results/arena_ranker_decks.json`(플레이 중 `Backend.Leaderboard.User.GetLeaderboard(아레나 UUID)` → `UserDataDB.GetPlayerPvpDeck(inDate)`로 받은 방어 덱, 읽기 전용 조회)을 쓴다. 업로드 스탯(장비·성장 반영) 그대로, 바꾼 자리는 같은 투자에 유닛 고유 계수만 교체. `arenaRanker = { decksFile, allyRank, enemyRanks, replaceList, candidates, baseline, repeat, duration }` |
| `stageWave` | 모의 스테이지(`BalanceStageWave.cs`). 1-1 안에서 실제 스테이지 battle 웨이브 구성(`stage_*.txt`의 EID, 16마리·배치 프리셋)을 차례로 소환하고 웨이브마다 단계를 올린다. 적 스탯은 실제 스폰과 같은 식(유닛 계수 × `stage_enemy_stat.csv`). 아군 체력은 웨이브 사이에 이어진다. 기록: 깬 웨이브 수·처치 수·웨이브별 시간·회복량·유닛별 피해. 판 안 성장(유물·축복·특성)이 없어서 4월드는 너무 세다 → 3월드 3-1부터 4단계씩(기준 덱이 17웨이브, 3-65 수준에서 전멸). `stageWave = { deck, stageFile, world, startLevel, levelStep, maxWaves, waveTimeout, replaceList, candidates, baseline, repeat }` |

전투 화면 캡처(이펙트 확인용): 설정 최상위(또는 `stageWave` 안)에 `captures`(장 수), `captureInterval`(초), `captureStart`(초)를 넣고 `noRender: false`로 돌리면 `results/capture_*.png`가 생긴다. 스테이지 시작 이벤트 창은 캡처할 때 숨긴다. 스킬 연출을 보려면 `invokeMethod`(예: `OnSkill1`)와 `invokeOffsetY`를 넣으면 captureStart 시각에 아군 유닛에게 그 함수를 부른 뒤 찍는다.

시나리오(`scenarios`): `single`(허수아비 1), `multi`(8마리, 체력 1천만, 죽으면 다시 생성), `survive`(공격하는 적 5마리, 아군이 죽을 때까지).

## 계산 방식 (권장, 전체 1시간쯤)

모든 조합(유닛당 무기 21 × 잠재 924)을 전투로 돌리면 수백 시간이 걸린다. 대신:

1. `sens` 모드 → 기본 DPS와 스탯 기록, 공속·스킬피해·쿨감 민감도.
2. `builds` 모드로 치명확률6·치명피해6(롱소드×2) 전투 → 치명이 적용되는 피해 비율.
3. `python BalanceTest/model.py <sens jsonl> <치명 jsonl> [--check 검증 jsonl]` → `results/model.json`(유닛별 최적 빌드와 계산 DPS).
   - 공격력: 아웃게임 공격력에 비례. 치명: 기대 배율 1 + min(확률,100)/100 × 치명피해/100에 적용 비율 f. 공속·스킬피해: 민감도로 선형. 쿨감: 1/(1−쿨감) 기준 선형.
   - 궁수 1002 실측 22개 대비 평균 오차 3.4%.
4. 계산상 최적 빌드를 `builds` 모드로 다시 전투해 확정한다.

같은 설정을 다른 시드로 돌리면 유닛에 따라 ±5~10% 흔들린다. 10% 안쪽 차이는 순위로 보지 않는다.

## 한계

- 혼자 싸우는 단일 대상 DPS다. 서포터의 버프·힐, 탱커의 생존 가치는 담기지 않는다.
- 스테이지 안 강화(유물·축복·특성·스테이지 포인트)는 없다.
- 스택이 쌓이는 유닛(예: 수박검사 1032)은 전투 시간이 길수록 유리하다. 30초 기준.
