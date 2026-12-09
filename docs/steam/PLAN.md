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

## 2단계: F2P 시스템 제거 (전투 수치 변화 0, 경제는 바뀜)

상점·결제, 가챠, 스태미너, 광고 보상, 시즌 패스, 멤버십, 기간 이벤트, 출석. 무엇을 남기고 어떻게 대체할지(예: 가챠 → 스테이지 보상 해금)는 설계 문서를 따른다. 설계가 정해지지 않은 항목은 진입만 막고 코드는 남긴다.

## 3단계: 패키지 밸런스 (수치 변화 있음)

- 한 판 15~20웨이브. 1-8에서 꺼낸 웨이브 분모를 판의 총 웨이브 수에 맞춘다.
- 설계 문서: https://claude.ai/artifact/Ja1nxLVGSJoF44NYYPZURH

## 검증 환경

- Unity 6000.0.60f1, 로컬 경로 `C:\work\project_nemo`.
- 컴파일 확인 → `Tools > Golden Master > 5. 전체 자동 검증 (세 fixture)` → `GoldenMaster/dumps/autorun_*.txt` 첫 줄 확인.
