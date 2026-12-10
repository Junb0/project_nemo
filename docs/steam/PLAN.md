# 스팀판 전환 계획 (오프라인 PC 패키지)

모바일 F2P 네모원정대(라이브 v1.7.5 + 리팩토링)를 2~3시간 분량의 오프라인 스팀 패키지로 바꾼다.
이 저장소(`Junb0/project_nemo`)는 원본 `dipper1002/namorealwar`의 `claude/wizardly-johnson-i26x9t`(552e7298) 스냅샷에서 시작했다. 원본에는 쓰지 않는다.

## 원칙

- **1·2단계에서는 전투 수치를 바꾸지 않는다.** 단계(커밋 묶음)마다 Golden Master 자동 검증이 `결과: 모두 차이 0`이어야 한다. 서버 로그인 대신 로컬 세이브로 시작하도록 GM 자동 검증도 같이 고친다.
- 세이브 JSON 형식(필드 이름, enum 순서)은 그대로 둔다. GM fixture와 기준값을 계속 쓰기 위해서다.
- 3단계(밸런스 재해석)부터는 수치가 바뀐다. 바꾼 값은 `docs/refactor/decisions.md`에 적고 GM 기준값의 해당 항목만 고친다.

## 1단계: 온라인 의존 제거 (수치 변화 0)

| # | 작업 | 대상 |
|---|---|---|
| 1-1 ✅ | 로컬 세이브: 클라우드 "Player" JSON 대신 `persistentDataPath/save.json` (임시 파일 → 바꿔치기, 직전본 `save.json.bak`, 창 닫을 때 저장) | `LoginScene/PlayerDataManager.cs`, `BackEnd/AppPauseCheck.cs` |
| 1-2 ✅ | 로그인 생략: 뒤끝 초기화·게스트/구글/애플 로그인·닉네임 생성 없이 바로 System → Lobby. 서버를 부르던 DB·시스템(랭킹, 길드, 우편, 친구, ShowUserData, PVP·무한·이벤트 랭킹, 이벤트 차트)은 `OfflineMode.Enabled` 검사로 건너뜀 | `UI/MenuLoginClient.cs`, `Single/OfflineMode.cs` |
| 1-3 ✅ | 서버 시간 → 로컬 시간. `GetRealServerTime`이 PC 시계 UTC+9(예전과 같은 KST 기준)를 돌려준다 | `Single/BackEndManager.cs` |
| 1-4 ✅ | 로그·분석 no-op. 61곳을 `OfflineGameLog.InsertLogV2`(빈 함수)로 바꾸고 `AnalyticsLog`는 보내지 않음 | `Single/OfflineGameLog.cs`, `Firebase/AnalyticsLog.cs` |
| 1-5 ✅ | 온라인 전용 기능 제거: 길드, 아레나(PvpNew), 친구, 우편, 랭킹·리더보드, 퀴즈 랭킹, 공지, 쿠폰, 매치, 채팅 | 로비 진입 버튼 먼저 끄고 코드 삭제. 1차: 로비 씬 버튼 11개에 `OfflineHidden`(켜지면 바로 꺼짐)을 붙였다 — 우편, 친구, 랭킹, 아레나, 길드(하단 탭), 설정의 로그아웃·쿠폰·계정 삭제·1:1 문의·UUID·UID. `Tools/SteamOfflineButtons.Apply`로 다시 적용 가능. 2차: 랭킹 팝업을 여는 버튼 14곳(설정 랭킹, 이벤트 스테이지 6종, 퀴즈 3종, 콜로세움 2곳, 무한의 탑)에 같은 컴포넌트를 붙였다(`SteamOfflineButtons.ApplyPrefabs`). 3차: 공식 카페 버튼 2곳도 숨김(스팀 커뮤니티 주소가 생기면 바꾼다). 숨긴 기능의 서버 호출 코드는 1-6에서 지웠고, 씬이 참조하는 클래스는 빈 동작으로 남겼다 |
| 1-6 ✅ | SDK 삭제: Firebase, AppLovin MAX, Facebook, AppleAuth, Unity IAP(`com.unity.purchasing`), `com.unity.ads.ios-support`, ExternalDependencyManager, TheBackend(구글 로그인 · 1:1 문의 · 금칙어 툴킷 포함). LitJSON.dll만 `Plugins/LitJson`으로 옮겨 남김. 씬이 참조하는 클래스(`AdjustManager`, `FacebookLogin`, `ATTRequest`, `AppleLogin`, `IAPManager`, 길드 · 친구 UI 등)는 지우지 않고 빈 동작으로 남겼다 — 광고 보상은 광고 없이 바로 지급, 상점 가격 0 · 구매 항상 실패, 닉네임은 PlayerPrefs(`OfflinePlayer`) | `Assets/`, `Packages/manifest.json` |
| 1-7 ✅ | 빌드 대상 Standalone Windows(64bit), Windows 기본 창 가로 1920×1080(크기 조절 · 전체화면 전환 허용, `Tools/Steam/Windows 창 설정`), 안드로이드 매니페스트 · gradle 템플릿 삭제, Windows 플레이어 스크립트 컴파일 확인(`Tools/Steam/...`, `Assets/Editor/Tools/SteamBuildSettings.cs`). 화면 방향은 설계의 "가로 전장으로 재구성"을 따른다 | ProjectSettings |
| 1-8 ✅ | 적 체력 곡선의 웨이브 분모 60을 이름 있는 상수 `StageWaveEnemySpawn.WAVE_CURVE_DENOMINATOR`로 꺼냄(값은 60 유지) | `Stage/Flow/BattleSystem/StageWaveEnemySpawn.cs` |

1단계 진행 메모(2026-12-09)
- 1-1~1-4, 1-8 완료. GM 자동 검증은 서버 로그인 없이 fixture를 그대로 읽어 돈다(`PlayerDataManager.LoadAsync`의 fixture 분기, 쓰기는 fixture 모드에서 막힘). 세 fixture 모두 `결과: 모두 차이 0`.
- MCP 없이 에디터를 움직이는 `tools/editor_cmd.sh refresh|gm`(`Assets/Editor/GoldenMaster/EditorFileTrigger.cs`)을 추가했다. 창에 포커스가 없어도 컴파일·자동 검증을 돌린다.
- 씬의 버튼과 onClick 대상을 뽑는 `Tools > Docs > 버튼 목록 (로비 씬)`(`Assets/Editor/Tools/ButtonInventory.cs`, 결과 `Temp/button_inventory_*.txt`).
- 1-6 완료(커밋 c4771413, d8adf474, 086a4373 이후). 지운 SDK가 남긴 잠긴 DLL 등 git 밖 파일은 `C:\work\project_nemo_removed_20261209`로 옮겼다. 원래 자리로 되돌릴 필요는 없다.
- 시작 때 뜨던 "Deprecated packages" 창(쓰지 않는 `com.unity.ide.vscode`)이 에디터를 막아 패키지를 뺐다.

**1단계 완료(2026-12-09).** 모든 커밋에서 GM `결과: 모두 차이 0`. 남은 일:
- 로비 · 전투 UI의 가로 재배치. 지금 UI는 세로 그대로라 가로 창에서는 레이아웃이 맞지 않는다. 설계 문서의 가로 전장 구성에 맞춘 별도 작업이다.
- 2단계 F2P 제거(아래).

## 설계 요약 (기준: https://claude.ai/artifact/Ja1nxLVGSJoF44NYYPZURH)

- 5지역 9판 캠페인, 한 판 12~20웨이브. 재화는 "원정 훈장" 하나, 연구소 12노드, 유닛은 캠페인 해금 + 숙련 3단계.
- 빼는 것: 네모 가챠 · 등급/조각 · 레벨 · 잠재능력 · 승계, 장비 · 보물 · 마을 · 공장 · 정원 · 상자 도크 · 스태미너, PVP · 길드 · 패스 · 출석 · 상점 · 우편 · IAP · 광고 · VIP.
- 바꾸는 것: 일일 던전/콜로세움 → 보스 러시, 무한 모드 → 끝없는 원정, 퀘스트 · 업적 → 스팀 도전 과제(나중).
- 화면은 가로 전장으로 재구성(결정됨).

## 2단계: F2P 시스템 제거 (전투 수치 변화 0, 경제는 바뀜)

상점·결제, 가챠, 스태미너, 광고 보상, 시즌 패스, 멤버십, 기간 이벤트, 출석. 설계가 정해지지 않은 항목은 진입만 막고 코드는 남긴다. 전투 수치 · 아웃게임 스탯을 바꾸는 일(레벨 · 장비 제거로 기본 능력치 고정, 연구소 노드 교체, 훈장 재화)은 GM 기준값을 새로 떠야 해서 따로 한다.

### 2-1 ✅ 진입 숨김 (코드 · 세이브 필드는 남김)

스위치는 `Script/Single/F2PCut.cs`(`F2PCut.Enabled`), 숨기는 컴포넌트는 `F2PHidden`(켜지면 바로 꺼짐). 다시 붙이려면 `tools/editor_cmd.sh "run SteamF2PButtons.Apply"`, `"run SteamF2PButtons.ApplyPrefabs"`(`Assets/Editor/Tools/SteamF2PButtons.cs`).

| 위치 | 숨긴 것 |
|---|---|
| 로비 하단 탭 | 장비(FactoryButton), 상점 · 가챠(ShopButton), 네모 타워(마을 · 정원 · 보물 · 승계 · 상자 열기) |
| 로비 왼쪽 | 가이드 미션(유료 보상 패스), 패스, 멤버십(VIP), 출석, 검투사 패스 |
| 로비 오른쪽 | 오일맨 상점, 패스 버튼(원래 꺼짐) |
| 로비 기타 | 공장(월드 정보 줄), 상자 도크(상자 모두 열기), 패키지 배너, 상단 스태미너 표시, 빠른 시작 버튼의 스태미너 아이콘 · 비용 |
| `UI/Unit/UnitInfo.prefab` | 레벨업, 등급업, 잠재능력, 장비 칸 |
| `Deck/Info.prefab` | 장비 아이콘 2개 |
| 코드 | 스테이지 · 탑 입장의 스태미너 소모 · 부족 검사(`F2PCut.EntryCost`, 스태미너만 0 · 입장권 · 열쇠는 그대로), 로비 진입 때 뜨던 출석 · 기간 한정 패키지 · 스토어 리뷰 팝업(`AttendanceStartPopup`) |
| 튜토리얼 | 숨긴 기능을 안내하던 9개는 시작하지 않음: 002(가챠), 003_Equip, EquipmentGacha, EquipmentUpgrade, Factory, Garden, Village, TreasureGacha, LevelSuccession |

남긴 것(판단 보류, 설계 확정 뒤 처리): 네모 도감, 인벤토리(상단 상자 버튼), 퀘스트, 원정(어드벤처) · 탑 · 일일 던전, 기간 이벤트 버튼(1주년 · 콜로세움 등), 진행도에 따라 뜨는 기능 해금 안내 팝업. 새로 시작하면 가챠가 없어 처음 받는 유닛만으로 진행한다(캠페인 해금은 설계 작업).

### 2-2 ✅ 웨이브 분모를 판마다 (모바일 데이터는 60 그대로)

- 웨이브 txt에 `CurveWaves : N` 줄을 쓰면 그 판의 적 체력 · 공격 곡선 분모가 N이 된다. 줄이 없으면 60(`StageFlow.curveWaves`, `StageWaveEnemySpawn.CurveDenominator`). 판을 시작할 때 `NormalStageSystem`이 정하고, 전투 씬이 끝나면 60으로 돌아간다.
- 축복 157 순례의 길: "30웨이브부터" → "판의 절반부터"(`PilgrimBless.HalfWave`, 모바일 30). 등장 금지와 효과 전환 둘 다.
- 이어하기 저장은 웨이브 2를 넘길 때 한 번이라 판 길이와 상관없어 그대로 둔다(`NormalStageSystem`의 `actIndex == 2`).
- 60을 넘긴 뒤의 곡선(`StageSigmoid`의 `ratio * 60`)은 무한 모드용이라 그대로 둔다. 짧은 판에서는 ratio가 1을 넘지 않는다.

### 2-3 ✅ 1판 프로토타입 (12웨이브)

- 판: `Assets/Resources/SteamRuns/steam_run_1.txt`. 설계 문서 "런 구조"의 12웨이브 구성(전투 5 · 보스 1 · 이벤트 2 · 보상 4)을 1부 순서에서 덜어 냈다: 속성 → 전투 → 전투 → 하급 유물 → 이벤트 → 전투 → 축복 → 전투 → 이벤트 → 전투 → 상급 유물 70/속성 30 → 보스(2002). 적 배치는 `new_stage_1_1.txt`의 것, `CurveWaves : 12`.
- 진입(2-6에서 판 번호 선택으로 넓힘): `Tools > Dev > 스팀 캠페인 > 1판 켜기`를 켜 두면 노멀 스테이지에 들어갈 때 웨이브 txt가 이 판으로 바뀐다(`SteamDevRun`, PlayerPrefs `steam_dev_run`, 에디터 · 개발 빌드에서만). 로비에서 1-1을 고르면 된다. 이벤트 목록 · 특성은 그 스테이지 정보를 쓴다.
- 자동 확인: 2-6의 자동 플레이로 바뀜. fixture `mid_2-3` 세이브로 1-1에 들어가 자동 전투 · 자동 선택으로 끝까지 돈다. 2026-12-09 결과: 12웨이브 클리어, 4배속으로 약 12초(전투 웨이브가 금방 끝남, 난이도는 아직 안 봄).
- GM 자동 검증은 시작할 때 이 켜기를 끈다. Resources 폴더라 정식 빌드에도 파일은 들어가지만 읽지 않는다. 판이 늘면 Addressables로 옮긴다.

### 2-5 ✅ 캠페인 9판 웨이브 txt

- `Assets/Resources/SteamRuns/steam_run_1~9.txt`, 고정 데이터는 `Script/Single/SteamCampaign.cs`(`SteamCampaign.Runs`: 지역 · 웨이브 수 · 진입 월드 · 배경 키 · 중간/최종 보스 · 해금 유닛 · 덱 칸). 생성 스크립트 원본은 스크래치의 `gen_runs.py`라 txt를 직접 고쳐도 된다.
- 판 길이별 순서(설계 "런 구조"의 20웨이브 순서에서 전투 · 보상을 덜어 냄): 12 = 전5 보1 이2 상4, 15 = 6/2/2/5, 16 = 7/2/3/4, 17 = 7/2/3/5, 18 = 7/2/3/6, 20 = 8/2/3/7. 중간 보스 보상은 `reward : 5`, 최종 보스 10.
- 적 배치: 그 지역 라이브 스테이지(1판 1-1, 2판 1-20, 3판 2-10, 4판 2-30, 5판 3-10, 6판 3-30, 7판 4-10, 8판 4-30, 9판 4-90)의 전투 웨이브 26개에서 고르게 뽑음. 난이도는 아직 안 맞춤.
- 등장 속성: 새 줄 `SteamTrait : 1/8/9/5/7`(9판은 `random` = 10종 중 5종). 모바일 txt의 `Trait` 줄은 파서 뒤에서 stage_info 값으로 덮여 원래 안 쓰이는 줄이라 건드리지 않고 따로 뒀다.
- 배경: 개발용 판이 켜져 있으면 `SteamDevRun.ThemeKey`(판의 지역 키, 9판은 1000)를 쓴다(`StageBackgroundImage.GetThemeKey`).
- **9판 보스 3연전**: 기존 문법에 보스 웨이브를 연달아 세 개(아누비스 2011 · 얼음공주 2014 · 스페이스 위저드 2015) 놓는 것으로 표현된다. 그래서 9판 구성은 전투 7 · 보스 4 · 이벤트 3 · 보상 6. 자동 플레이에서 오류 없이 들어간다(3연전까지 가는 덱으로는 아직 못 봄). 중간 보스 흑화코스믹 3006(특수 적 id)도 보스 웨이브로 나온다.
- 설계의 "중간 보스 → 최상급 유물"은 보스 웨이브 문법에 보상을 붙일 칸이 없다. 보상 웨이브 `case : 101`(최상급 유물)을 보스 뒤에 넣으면 웨이브가 하나 늘어난다. 정할 일.

### 2-6 ✅ 판 번호 선택 진입 · 자동 플레이

- 손으로: `Tools > Dev > 스팀 캠페인 > N판 켜기`(체크 표시) → 플레이 → 로비에서 그 판의 월드 1스테이지(1·2판 1-1, 3·4판 2-1, 5·6판 3-1, 7~9판 4-1). `끄기`로 원래대로.
- 자동: `Tools > Dev > 스팀 캠페인 > 자동 플레이: 1~9판 전부` 또는 `tools/editor_cmd.sh "run SteamRunPrototype.StartAutoPlayAll"`(한 판만은 `StartAutoPlay1`~`9`) → `Temp/steam_runs.txt`. fixture `top_devil` 세이브, 자동 전투 · 자동 선택, 4배속. 덱이 전멸하면 부활 창에서 포기를 눌러 패배로 끝내고, 자동이 안 누르는 이벤트 버튼(40 사건의 지평선의 "여기까지 한다")은 30초 뒤 대신 누른다. 5분 넘게 웨이브가 안 바뀌면 화면을 `Temp/steam_run_N_stuck.png`로 남기고 넘어간다.

2026-12-09 결과(top_devil, 난이도 안 맞춘 상태):

| 판 | 결과 | 웨이브 | 걸린 시간(4배속) | 예외 |
|---|---|---|---|---|
| 1 | 클리어 | 12 | 13초 | 0 |
| 2 | 클리어 | 15 | 16초 | 0 |
| 3 | 클리어 | 15 | 22초 | 0 |
| 4 | 클리어 | 16 | 22초 | 0 |
| 5 | 클리어 | 17 | 32초 | 0 |
| 6 | 클리어 | 18 | 28초 | 0 |
| 7 | 실패(웨이브 12에서 전멸) | 18 | 43초 | 0 |
| 8 | 실패(웨이브 11에서 전멸) | 20 | 32초 | 0 |
| 9 | 실패(웨이브 13에서 전멸) | 20 | 44초 | 0 |

- 예외 0. 판마다 "Invalid AABB inAABB" 에러 로그가 50~90줄 나오지만 UI 메시 생성(`Graphic.DoMeshGeneration`)에서 나는 것이고 개발용 판을 켜기 전 모바일 플레이에서도 나온다.
- 4월드(7~9판)는 적 기본 스탯이 커서 곡선을 18~20웨이브로 압축하면 최상위 세이브도 중반에 전멸한다. 난이도 작업에서 적 기본 스탯 · 곡선을 맞춘다.
- 부활 창은 광고 부활(F2P)이다. 숨김 목록에 넣을 일(2-1 이후 발견).

### 2-7 ✅ 캠페인 진행 세이브 키 (화면 없음)

- 세이브 키 `SteamCampaign`(`Script/DB/Steam/SteamCampaignDB.cs`): `version`, `runs[] = { run, tries, clears, bestWave, firstClearUnix }`. 기존 세이브 필드는 그대로.
- 해금 유닛은 저장하지 않고 클리어 기록 + `SteamCampaign.Runs` 표로 계산한다(`SteamCampaign.UnlockedUnits`, 시작 6종 포함). 다음 판 열림은 `SteamCampaignDB.IsOpen`.
- 기록은 개발용 판이 켜진 판이 끝날 때만 남긴다(`SteamCampaign.OnStageStart`, `NormalStageSystem`에서 부름).
- 확인: GM 세이브 왕복 차이 0(fixture에는 이 키가 없음), 새 키 JSON 왕복은 `tools/editor_cmd.sh "run SteamCampaignCheck.RoundTrip"` → ok.

### 2-8 ✅ 판당 1번 무료 부활

- 덱이 전멸하면 뜨던 광고 부활 창의 "부활!"이 광고 없이 바로 부활한다(`StageRevivePopup`, `F2PCut.Enabled`). 효과는 그대로(원정대 공격력 · 체력 +100%). 두 번째 전멸에는 원래대로 창 없이 실패(`NormalStageSystem.isRevive`).
- 버튼의 광고(카메라) 아이콘은 숨기고 글은 "무료 부활!"(`StageRevivePopup.ShowFreeRevive`, 프리팹은 그대로).

### 2-4 가로 전장: 카메라 90도 회전 (2026-12-09 결정 "90도 회전", 1단계 ✅)

결정은 "적이 오른쪽에서 오는 진짜 가로 전장". 전투 좌표를 돌리는 대신 **전장 카메라를 z축 90도 돌려** 같은 화면을 만들었다. 전투 계산 · 좌표 · 사거리 · 범위는 한 줄도 바뀌지 않아 GM이 그대로 0이다(회전 전 autorun_20261209_215744, 회전 후 autorun_20261209_221035 둘 다 "모두 차이 0"). 그래서 "좌표 · 방향 때문에 바뀐 항목"도 "그 밖의 항목"도 0이고 기준값을 다시 뜰 일이 없다. 유닛은 위에서 내려다본 그림(정면 = 위)이라 돌려도 어색하지 않고, 아군은 오른쪽, 적은 왼쪽을 본다.

- 한 곳: `Script/Single/SteamLandscape.cs` — `Enabled`, `ROLL`(90), `ViewRotation`, `OrthoSize`(화면 높이에 전장 가로 4.5칸, 너비에 전장 세로 8칸; 16:9면 2.25). `CameraFocus.Start`가 부른다. 세워야 하는 그림은 `SteamUpright`(카메라와 같은 회전) 또는 직접 `ViewRotation`.
- 세운 것: 데미지 숫자(`DamageEffect.Awake`), 체력바 · 방패 바(`SteamHpBarUpright`, `Namo.InitializeReferences`가 붙임. 유닛 기준 오프셋을 화면 기준으로 다시 놓고 화면과 같은 회전).
- 게임 뷰를 1920×1080으로: `Tools > Dev > 게임 뷰 1920x1080`(`SteamGameView`).
- 스크린샷 `docs/steam/screens/`: `battle_run9_skills.png`(사신 낫 · 번개 · 화살 등 큰 스킬, 데미지 숫자), 전투 UI 전/후는 아래. 다시 찍기: `tools/editor_cmd.sh "run SteamRunPrototype.StartScreens1"`(9판 `StartScreens9`) → `docs/steam/screens/runN_wW.png`, 유물 선택 화면은 `runN_reward.png`.

어색한 것(남은 일):

| 항목 | 지금 | 할 일 |
|---|---|---|
| 체력바 | ✅ 가로로 세움(`SteamHpBarUpright`) | - |
| 배경 | 세로 배경이 통째로 누움: 위 · 아래 벽이 화면 오른쪽 · 왼쪽, 왼쪽에 아래 판넬(갈색)이 넓게 보임 | 가로 배경 5장을 새로 만들 때 교체. 그때까지는 그대로 |
| 전투 UI | ✅ 가로 배치(`SteamBattleLayout`, 아래) | 결과 창(`Default Canvas`)은 판이 끝난 뒤라 그대로 |
| 보스 | 이번 스크린샷에는 보스 장면이 안 잡힘(덱이 금방 끝내거나 그 전에 전멸) | 다음 스크린샷 때 보스 웨이브에서 더 기다려 찍기 |
| 이벤트 · 보상 창, 맵 밖 판정 · 벽 | 문제 없음(오버레이 UI, 좌표 그대로) | - |

전투 UI 가로 배치(`Script/Single/SteamBattleLayout.cs`, `CameraFocus.Start`가 부름). 씬 · 프리팹은 그대로 두고 시작할 때 위치만 옮긴다. 전투 캔버스는 16:9에서 3413×1920 단위(높이 맞춤)이고, 화면 왼쪽 약 780단위(440px)는 아군 뒤 판넬이라 비어 있다.

- 덱 패널(`SkillCanvas/Group`, 5칸 가로 줄): 가로 레이아웃을 2열 격자로 바꿔 왼쪽 판넬에(1 2 / 3 4 / 5). 유물 장착 화살표(`StageSelectUnitUI`)는 칸 위치를 따라가 그대로 맞는다.
- 원정대 배율 표시 · 자동 버튼: 왼쪽 아래.
- 보상 선택 · 이벤트 · 클리어 창(`RewardUI` · `EventUI` · `ClearCanvas`): 영역 왼쪽 끝을 1120단위 밀어 가운데가 오른쪽으로(덱 · 아군이 보이게, 어둡게 칠하는 판도 오른쪽만).
- 그대로: 웨이브 · 다음 웨이브 아이콘 · 보스 체력(위쪽 벽), 배속 · 일시정지 · 유물 버튼(오른쪽 끝), 속성 · 축복 줄 · 골드(왼쪽 위).
- 스크린샷: `ui_before_*.png`(전) · `ui_after_*.png`(후) — 전투, 이벤트, 보상 선택, 보스(후만).
- 남은 것: 보스 웨이브에서 카메라가 당겨지면(`CameraFocus.SetFocus`) 왼쪽 판넬 경계가 화면 가운데 쪽으로 오지만 가리지는 않는다. 로비 가로 배치는 메타 화면 설계 때.

좌표를 실제로 돌리는 방법(처음 지시)의 영향 목록. 카메라 방식으로 막히는 것이 생기면 이 목록으로 간다.

- 정면은 `transform.up`(아군 0도, 적 180도: `Namo.cs` 421/425, `Namo.Motion.cs` 210). 투사체 `Translate(Vector3.up)`, 조준 `LookRotation(forward, dir)` 약 25곳은 방향과 무관.
- 배치: `StageBattleWaveSystem.GetPos`(적 격자, 호출 12곳), `NamoDeckCreate` 157줄(아군), PVP · 길드 PVP 거울(100 - y), 보스 시작 `Vector3.up` 4곳, 탑 벽 줄, 소환 오프셋(우주 마법사 · 코스믹 드래곤 · 복제 · 얼음 골렘 · 더미 · 방패기사 · 빙결정령 벽), 속성 생성 위치(왕국 · 초왕국 · 차원 · 마법).
- 방향이 박힌 곳: 검투사 fallback, 우주 마법사 180도, 폭파범 절대 각도, 사이킥 볼 4방향 판정, 스크롤 배경(`StageBackGround`, 아래로 흐름).
- 긴 공격 범위: 신 · 피라미드(1.2×20, 위로 10), 우주검사(0.7×2), 관우(0.3×1.4), 어둠전사 · 아누비스(0.08×0.48), 초왕국(1×0.2). 공격 오브젝트가 유닛 회전을 따르면 같이 돈다.
- 경계: `NamoOutLine`(씬 표시 오브젝트) · `NamoMapOutCheck` · 고대병기, 위아래 벽 스프라이트.
- 카메라: `CameraFocus`(세로 비율 고정), `CameraStage`(씬에서 안 씀).

### 2-9 판 바깥 메타 성장 (설계 "판 바깥 메타 성장", 진행 중)

설계 요점: 재화는 원정 훈장 하나(웨이브 통과 1, 보스 5, 판 첫 클리어 20, 재클리어 10, 골드 축복 133 · 134 · 135 → 훈장 3 · 8 · 15, 유물 도감 10종마다 10, 축복 107 → 훈장 +30%). 연구소 12노드(총비용 700). 유닛은 캠페인 해금 + 숙련 1~3(덱에 넣고 끝낸 판 2 · 5판, 스킬 계수 a → b → c, 공 · 체 +10%씩). 기본 능력치는 레벨 30 · 장비 없음 고정. 덱 칸 3 → 4(1판 클리어) → 5(2판 클리어).

스위치와 검증:
- `SteamMode.Enabled`(`Single/SteamMode.cs`): 게임은 늘 켜짐. GM 기본 자동 검증(메뉴 5, `tools/editor_cmd.sh gm`)만 에디터에서 끄고 모바일 기준값 `baseline/`과 비교한다(기존 전투 코드 회귀 감시, 계속 차이 0).
- GM 메뉴 6 "스팀 모드 자동 검증"(`tools/editor_cmd.sh gmsteam`): 켠 채로 `baseline_steam/`과 비교. 기준값 파일이 없으면 그 덤프를 기준값으로 놓는다(다시 뜨려면 폴더를 지우고 돌린다). 바뀐 이유는 `docs/refactor/decisions.md`.

| 단계 | 내용 | 끈 GM | 스팀 기준값 |
|---|---|---|---|
| 1 ✅ | 기본 능력치 고정: 레벨 30 · 등급 3 · 장비 · 잠재 · 보물 없음, 라이브 아웃게임 출처 차단, 적 네모 등급 3 고정 (decisions 28) | 차이 0 | 모바일 대비 아웃게임 스탯 719 · 523 · 213개, 전투 1,948 · 1,685 · 2,747개 바뀜(공 · 체 · 치명 · 공속 · 등급 · 레벨 · 스킬 계수, 아웃게임 출처 0). 결과 처리는 중간 fixture 경험치 12개(레벨 고정 영향). 새로 뜬 뒤 재현 차이 0 |
| 2 ✅ | 원정 훈장(`SteamMedals`, 세이브 `SteamMeta.medals`): 웨이브 통과 1(이벤트 · 보상 웨이브 포함), 보스 +5, 첫 클리어 20, 재클리어 10, 축복 133 · 134 · 135 → 3 · 8 · 15(설명도 바꿈), 축복 107 → 전투 훈장 +30%, 연구소 "투자의 귀재" +10%. 소수점은 판 안에서 모아 정수만 지급. 지금은 캠페인 판(개발용 판 진입)에서만 | 차이 0 | 차이 0(1-1 진입 직후 덤프라 훈장이 안 생김). 1판 자동 플레이: 클리어 +37(웨이브 12 + 보스 5 + 첫 클리어 20) |
| 3 ✅ | 연구소 12노드: 표 `Assets/Table/Lab/steam_lab_tree_info.csv`(주소 `Table/steam_lab_tree_info`, 노드 id는 라이브 노드 자리를 그대로 써서 기존 연구소 프리팹 노드에 붙음, 표에 없는 노드는 숨기고 빈 행 없이 다시 놓음). 레벨은 `SteamMeta.labLevels`, 비용은 원정 훈장(총 700). 효과는 `SteamLab`이 직접 합함(공 · 체 · 치명 · 치피 · 스킬 피해 %, 훈장 +10%, 보상 재설정 +1). 선행 노드는 설계에 없어 라이브 순서를 따라 정함(아래 표). **아직 효과 없음 2개**: "여러 신 믿기"(축복 선택지 +1, 카드 4장 화면이 필요)와 "신소재 박스"(출발 선물 3 → 4, 출발 선물이 아직 없음). 연구소 화면으로 가는 버튼도 아직 안 연결(다음 묶음 메타 화면) | 차이 0 | 차이 0(fixture에 SteamMeta 키 없음 = 0레벨). 플레이 중 12노드 다 올리면 파이터 1001 공격 688.8 → 929.9 · 체력 28,700 → 38,745(+35%), 치명 10 → 13, 치피 50 → 58, 스킬 피해 0 → 9 |
| 4 ✅ | 유닛 해금 · 숙련: 스팀 모드에서 가진 유닛 = 시작 6종 + 클리어한 판의 해금 유닛(`SteamCampaign.IsUnlocked` → `UserNemoDB.HasNemo`, 덱 편성 · 유닛 목록이 이걸 씀). 숙련은 그 유닛이 나간 판 수(클리어든 실패든, `SteamMeta.unitRuns`) 2판 → 숙련 2, 5판 → 숙련 3. 숙련 = 전투 등급 3 · 4 · 5(스킬 계수 a · b · c) + 공 · 체 +0 · 10 · 20% | 차이 0 | 차이 0(GM은 캠페인 판이 아니라 덱을 안 건드림) |
| 5 ✅ | 덱 칸 3 → 4 → 5: 캠페인 판에 들어가 덱을 소환할 때(`SteamCampaign.FilterDeck`) 잠긴 유닛과 칸을 넘는 유닛을 세이브 덱에서 빼고, 남은 게 없으면 해금 유닛으로 자동 편성. 덱 편성 화면에서 칸 수를 막는 일은 아직(다음 묶음 판 선택 화면) | 차이 0 | 차이 0. 자동 플레이(mid_2-3 세이브, 해금은 시작 6종): 1판 3명(1003 · 1006 · 1024) 클리어 +37, 2판 4명(+1002) 클리어 +45, 나간 유닛마다 판 수 1 |

연구소 선행(스팀): 10 공격력 증강 → 20 체력증강 → 31 날카로운 조각(2) → 42 의문의 책(3) → 62 통찰력(3) → 71 특식 배급(5) · 91 덜 아프게 맞기(2). 20 → 51 투자의 귀재 → 70 여러 신 믿기 → 80 물류폭주. 100 신소재 박스는 80 · 91(2), 130 초월자 네모(10레벨)는 100 · 71(5).

### 2-10 ✅ 스팀 로비 · 출발 선물 · 축복 4장 · 유물 도감

모두 스팀 모드에서만 동작한다. 끈 GM 차이 0, 스팀 GM 차이 0(1-1 진입 직후 덤프라 이 묶음이 안 걸림).

- **스팀 로비**(`SteamLobby`, 1920×1080): 로비 씬이 열리면 모바일 로비 위를 덮는다. 지도(지역 5 · 판 9, 잠김 · 클리어 · 열림) → 덱 편성(칸 3 · 4 · 5, 해금 유닛만) → 입장. 위쪽 단추로 연구소 · 유닛(해금 · 숙련) · 유물 도감, 훈장 잔액. 새 그림 없이 기존 배경 · 단추 그림을 쓴다.
- 연구소는 모바일 세로 트리 프리팹을 가로 화면에 넣으면 노드가 겹쳐서, 같은 표 · DB를 쓰는 12칸 판으로 그린다.
- **출발 선물**(`SteamStartGift`): 이벤트 601 자리. 유물(3등급) · 전설 축복을 번갈아 3장 중 1장, 신소재 박스가 있으면 4장. 난수는 판 시드(`StageSeedSystem`).
- **여러 신 믿기**: 축복 보상 카드 3 → 4장(`SteamLab.BlessingChoices`, `StageRewardBlessing.EnsureCards`).
- **유물 도감**: 처음 얻은 유물을 `SteamMeta.artifactCodex`에 적고 10종마다 훈장 10 · 공 · 체 +1%.
- 9판 클리어 뒤에는 모든 판 자유 선택, "원정 등급: 준비 중" 자리.
- 새 세이브는 모바일 튜토리얼(1-1 자동 입장 · 안내)을 건너뛰고 스팀 로비로 온다.
- 확인: `SteamRunPrototype.StartMenuFlow1`(빈 세이브 `GoldenMaster/steam_fixtures/new_save.json` → 로비 화면들 → 1판 → 로비 → 2판 → 로비). 그림은 `docs/steam/screens/`의 `lobby_*` · `start_gift*` · `blessing_cards`.

### 2-11 ✅ 마우스 · 키보드 조작, 설정 화면

스팀 모드에서만 동작한다. 끈 GM 차이 0, 스팀 GM 차이 0.

- **드래그 배치**(`SteamDeckField`, `SteamLobby.DrawDeck`): 덱 편성 왼쪽 판에서 유닛을 끌어 옮기고, 판 밖에 놓으면 뺀다. 목록에서 끌면 그 자리에, 누르면 기본 자리(근접 · 탱커 앞줄)에 들어간다. 겹치면 두 유닛이 자리를 바꾼다. 좌표는 덱 세이브 `nemoPosition`(0~100) 그대로이고, 카메라가 90도 돌아가 있어 세이브 y가 화면 오른쪽(적 쪽), x가 화면 아래쪽.
- **단축키**(`SteamHotkeys`): 1 · 2 · 3 = ×1 · ×1.5 · ×2, Space = 일시정지 · 이어하기, R = 보상 새로고침(단추가 떠 있고 누를 수 있을 때). Space가 마지막에 누른 단추를 다시 누르지 않게 UI 키보드 이동은 껐다. 스팀판은 ×2가 VIP 없이 열린다. 일시정지 창만 Esc로 닫아 시간이 멈춘 채 남던 경우는 이어서 간다.
- **설정**(`SteamSettings`): 해상도, 창 모드 3가지, 전체 · 배경음 · 효과음 음량, 배속 기본값(캠페인 판 시작 때 적용), 데미지 숫자, 화면 흔들림(이펙트 흔들림 + 보스 때 카메라 당김). 로비 위쪽 "설정"과 판 안 일시정지 중 "설정"에서 연다. PC마다 다른 값이라 세이브가 아니라 PlayerPrefs.
- 확인: `SteamRunPrototype.StartMenuFlow1`이 끌기 이벤트와 단축키 함수를 불러 본다. 실제 키 입력과 해상도 바꾸기는 에디터에서 자동으로 확인하지 못해 빌드에서 본다.

### 2-12 ✅ 배속 고정 간격

스팀 모드에서만 동작한다. 끈 GM 차이 0, 스팀 GM 차이 0(×1은 그대로라 기준값 갱신 없음). 이유 · 측정값은 decisions 30.

- `SteamFixedStep`: 스테이지 씬에서 `Time.captureDeltaTime = 1 / (60 × 배속)`, `targetFrameRate = 60 × 배속`, vSync 끔. 프레임마다 게임 시간이 늘 1/60초라 ×1 · ×1.5 · ×2의 공격 · 쿨타임 · 투사체 계산이 같다. ×2에서는 두 프레임에 한 번만 그린다. 로비와 일시정지(배속 0)에서는 풀린다.
- 측정: `tools/editor_cmd.sh "run BalanceTestRunner.RunSpeedProbe"`(`BalanceTest/config_speed.json`, 고정 간격 끔 · 켬 × 배속 3가지).
- 실제 속도: 에디터는 초당 60프레임쯤에 막혀 ×2가 제 속도로 안 난다. 빌드에서 재야 한다. `Tools/Steam/확인용 개발 빌드`(`Builds/SteamBench`, 이름이 NemoBench라 세이브가 본 게임과 따로) → `NemoBench.exe -steambench` → `LocalLow/FlowDot/NemoBench/steam_bench.txt`. i7-10700K · RTX 3080에서 ×1 0.98~1.00, ×1.5 1.44~1.47, ×2 1.96~2.00. 낮은 사양 PC에서는 아직 안 쟀다.
- 자동 플레이(`SteamRunPrototype`)의 ×4도 이 간격을 지키므로 에디터에서 한 판이 20초 → 80초쯤으로 늘었다.

### 2-13 ✅ 플레이테스트 지표 기록

스팀 모드에서만 쓴다. 끈 GM · 스팀 GM 차이 0. 설계 문서 "플레이테스트 지표 이벤트" 15종을 `SteamMetrics`가 이 PC의 파일로만 남긴다(보내기 · 테스터 동의는 아직 없음).

- 위치: `%USERPROFILE%/AppData/LocalLow/FlowDot/네모원정대/metrics/<날짜_시각>_<session_id>.jsonl`, 실행 1번에 파일 하나. 에디터에서 돌린 것은 `metrics/editor/`.
- 모든 줄: `event`, `player_id`(무작위 설치 id, PlayerPrefs), `build`, `session_id`, `t`(실행 뒤 실제 초), `run_id`(판 안에서만).
- 이벤트: session_start · session_end · tutorial_step · run_start · wave_end · reward_offer · reward_pick · event_choice · revive_used · run_end · meta_spend · unlock · speed_change · pause · quit_mid_run. 자동 전투로 나온 기록은 `auto: true`라 사람 선택과 가를 수 있다.
- 값 읽는 법: `damage`는 유닛 본인 피해(소환수 제외). `wave_end.sec`은 실제 초, `game_sec`은 게임 시간. `max_hp_lost_percent`는 이벤트로 줄어든 최대 체력 %의 덱 평균(체력은 웨이브마다 가득 찬다). `reward_pick.id` 0은 받지 않음. `quit_mid_run`은 창을 닫을 때 남고, 강제 종료(작업 관리자 · 튕김)에는 남지 않아 `run_start`만 있고 끝이 없는 판으로 보인다.
- 아직 비는 값: `run_start.grade`(원정 등급)는 기능이 없어 늘 0, `tutorial_step`은 3-2 안내를 끝낼 때 나온다.
- 확인: 1 · 2판 자동 플레이, 퇴각(`SteamRunPrototype.PlayGiveUp`), 도중 종료(`PlayStop`). 부활 · 전멸 · 연구소 찍기 · 지역 해금 줄은 아직 실제로 나오는 것을 못 봤다.

## 3단계: 패키지 밸런스 (수치 변화 있음)

- 한 판 15~20웨이브. 1-8에서 꺼낸 웨이브 분모를 판의 총 웨이브 수에 맞춘다.
- 설계 문서: https://claude.ai/artifact/Ja1nxLVGSJoF44NYYPZURH

### 3-2 ✅ 첫 판 안내

스팀 모드에서만 동작한다. 모바일 튜토리얼(`TutorialDB`)은 꺼 둔 채 말풍선(`TutorialCanvas`)만 다시 쓴다.

- `SteamTutorial`: 화면이 처음 나오는 순간에 한 번씩 말한다. 배치(로비 덱) → 출발 선물 → 속성 → 전투 · 단축키 → 유물 → 이벤트 → 축복 → 연구소(첫 판 뒤 로비). 1판에 안 나온 보상의 안내는 다음 판에서 처음 나올 때 뜬다.
- 글은 문자열 표의 `tutorial.<이름>.<번호>`. 본 안내는 `SteamMetaDB`의 `guides`(새 필드)에 저장하고, 끝낼 때 지표 `tutorial_step`을 남긴다.
- 자동 전투 중에는 말하지 않는다(자동 플레이 · 측정이 안 막힌다). 말풍선이 떠 있는 동안 단축키는 쉰다. 전투는 멈추지 않는다.
- 확인: `tools/editor_cmd.sh "run SteamGuideCheck.Start"`(영어 `StartEnglish`) → `Temp/steam_guides.txt`, `Temp/guide_*.png`.

### 3-3 ✅ 현지화 기반

- 표: `Assets/Resources/SteamText/steam_text.csv`(`key,ko,en,en_status`). 코드는 `SteamText.T("키", 값…)`. 영어가 비면 한국어가 나온다. 영어는 모두 `초벌`이고, 사람이 보면 `en_status`를 바꾼다.
- 옮긴 화면: 로비 · 덱 · 연구소 · 유닛 · 도감 틀, 설정, 출발 선물, 첫 판 안내. 설정에 언어 칸(한국어 · English (draft))이 있고 기본은 한국어다.
- 아직 한국어인 것: 유닛 · 유물 · 축복 · 속성 · 이벤트 이름과 설명(게임 표), 전투 화면과 결과 창(프리팹 · 기존 코드), 말하는 네모의 이름표.
- 검사: `python tools/steam_text_check.py`(없는 키, 빠진 번역, `{0}` 자리, 화면 코드에 남은 한국어).

### 3-4 스팀 연동 (틀 ✅, Steamworks.NET 패키지는 아직 안 받음)

- `SteamPlatform`: `STEAMWORKS_NET`이 정의되면 켜진다. 개발용 App ID 480으로 시작하고, 실제 번호는 `SteamPlatform.APP_ID`와 빌드 폴더 `steam_appid.txt`만 바꾼다. 스팀이 꺼져 있거나 라이브러리가 없으면 조용히 쉰다. 자동 검증 · 측정(`-batchmode`)에서는 붙지 않는다. **패키지가 없어 스팀 쪽 코드(`#if STEAMWORKS_NET`)는 아직 컴파일도 실행도 못 해 봤다.**
- 오버레이: 초기화되면 스팀이 그린다. 열리면 판을 멈춘다.
- 클라우드 세이브: 코드 없이 Auto-Cloud를 쓴다. Steamworks 사이트 설정값 — 루트 `WinAppDataLocalLow`, 하위 폴더 `FlowDot/네모원정대`, 패턴 `save.json`, 재귀 끔. 해상도 · 음량은 PC마다 달라서 PlayerPrefs에 두었으므로 올리지 않는다. 실제 App ID가 있어야 확인할 수 있다.
- 업적: `SteamAchievements`. 조건을 모두 세이브 값으로 판단해 로비로 돌아올 때 맞춘다. 스팀 없이 하다 나중에 켜도 빠진 것이 열린다.

업적 초안 40개(설계 "판 클리어 9, 지역 4, 원정 등급 10, 유닛 해금 11, 도감 · 기타 6"). 이름은 초벌.

| id | 이름 | 조건 | 상태 |
|---|---|---|---|
| RUN_1 ~ RUN_9 | 첫걸음 · 초원의 주인 · 모래바람 · 사막의 끝 · 첫눈 · 얼음을 넘어 · 별바다로 · 우주의 끝 · 차원의 끝 | 1~9판 클리어(하나씩) | 동작 |
| REGION_1 ~ REGION_4 | 초원 · 사막 · 설원 · 우주 정복 | 그 지역의 두 판을 모두 클리어 | 동작 |
| GRADE_1 ~ GRADE_10 | 원정 등급 1 ~ 10 | 그 등급으로 클리어 | 자리만(등급 기능 없음) |
| UNIT_1014 악마 | 속삭임에 응하다 | 악마 속성 3레벨로 판 클리어 | 자리만(엔딩 뒤 유닛 해금 없음, 아래 UNIT 전부) |
| UNIT_1033 관우 | 왕국의 깃발 | 왕국 유닛만으로 판 클리어 | 자리만 |
| UNIT_1043 조자룡 | 의형제의 부름 | 관우를 덱에 넣고 원정 등급 3 클리어 | 자리만 |
| UNIT_1032 수박검사 | 과일 공학 | 과학 속성 3레벨로 판 클리어 | 자리만 |
| UNIT_1031 코코넛 | 운도 실력 | 이벤트 10회 성공 | 자리만 |
| UNIT_1041 신성거너 | 아무도 잃지 않고 | 천계 속성으로 아군이 죽지 않고 클리어 | 자리만 |
| UNIT_1044 환영술사 | 어느 쪽이 진짜? | 분신 · 소환체 20마리 이상으로 보스 처치 | 자리만 |
| UNIT_1045 브로커 | 축복 수집가 | 한 판에서 축복 6개 이상 | 자리만 |
| UNIT_1042 전격법사 | 번개처럼 | 원정 등급 5 클리어 | 자리만 |
| UNIT_1046 빙결정령 | 영하의 원정 | 설원을 원정 등급 7로 클리어 | 자리만 |
| UNIT_1048 보석술사 | 가장 빛나는 것 | 원정 등급 10 클리어 | 자리만 |
| CODEX_50 · CODEX_100 | 유물 수집가 · 유물 박사 | 도감 50 · 100종 | 동작 |
| MASTERY_FIRST · MASTERY_10 | 손에 익은 동료 · 정예 원정대 | 숙련 3 유닛 1 · 10명 | 동작 |
| LAB_ALL | 연구 완료 | 연구소 노드 전부 최대 | 동작 |
| MEDALS_1000 | 훈장 부자 | 원정 훈장 누적 1000 | 동작 |

## 검증 환경

- Unity 6000.0.60f1, 로컬 경로 `C:\work\project_nemo`.
- 컴파일 확인 → `Tools > Golden Master > 5. 전체 자동 검증 (세 fixture)` → `GoldenMaster/dumps/autorun_*.txt` 첫 줄 확인.
