# 네모원정대 스팀판 (Unity, 오프라인 PC 패키지)

모바일 F2P 네모원정대를 오프라인 스팀 패키지로 바꾸는 저장소다. **전환 계획과 단계별 규칙은 `docs/steam/PLAN.md`를 먼저 본다.** 아래 내용 중 모바일 라이브 운영(뒤끝 콘솔, 공지, 과금)에 관한 것은 원본 저장소 시절 규칙이고, PLAN.md와 다르면 PLAN.md를 따른다.

원본은 라이브 서비스 중인 게임을 리팩토링하던 저장소다. 코드 구조는 `docs/ARCHITECTURE.md`(어디에 무엇이 있는지)를 먼저 보고, 규칙과 이력은 `docs/refactor/HANDOFF.md`를 읽는다. 구조를 바꾸면 ARCHITECTURE.md도 같이 고친다. 콘텐츠(유물, 축복, 특성, 이벤트, 스테이지, 유닛)를 추가할 때는 `docs/refactor/CONTENT_GUIDE.md`를 본다. 업데이트 공지(공식카페 사전공지)를 쓸 때는 `docs/NOTICE_GUIDE.md`, 과금·재화·고점을 고려할 때는 `docs/ECONOMY.md`, 뒤끝(서버) 기능·콘솔 설정이 필요할 때는 `docs/BACKEND.md`를 본다.

- 이 저장소의 기준 브랜치는 `main`(원본 `dipper1002/namorealwar` `claude/wizardly-johnson-i26x9t` 552e7298 스냅샷에서 시작, Unity 6000.0.60f1). 원본 저장소에는 쓰지 않는다.
- 라이브 유저의 체감 동작(특히 데미지, 공격 범위, 유닛 성능)을 바꾸지 않는다. 버그처럼 보여도 고치기 전에 사용자에게 묻고 `docs/refactor/decisions.md`에 기록한다.
- 뒤끝 콘솔은 조회만 한다. 테이블·리더보드·보상·차트·우편 등을 바꿔야 하면 무엇을 왜 어떤 값으로 할지 정리해 사용자에게 묻는다.
- 세이브 JSON 키는 C# public 필드 이름에서 나온다. 필드 이름, 직렬화 필드, 클래스 이름, 파일 위치(meta GUID)를 바꾸지 않는다. enum은 숫자로 저장되므로 멤버 순서를 바꾸지 않는다.
- 사용자에게 하는 답변·보고·진행 알림은 모두 한국어로 쓴다. 커밋 메시지도 한국어로 쓴다.

## 검증

- 코드를 바꾸면 Unity에서 `Tools > Golden Master > 5. 전체 자동 검증 (세 fixture)`를 실행한다. 1분쯤 걸리고 `GoldenMaster/dumps/autorun_*.txt` 첫 줄이 `결과: 모두 차이 0`이어야 한다(아웃게임 스탯, 아군·적 전투 수치, 세이브 왕복). 자세한 내용은 `GoldenMaster/README.md`.
- 빠른 확인은 EditMode 테스트(`Assets/Editor/Tests/`, Test Runner 또는 MCP `run_tests`)로 한다. 플레이 없이 1초 안에 끝난다: 세이브 스키마, 유물 등록 표, 배경 키, 세이브 왕복(fixture × `GoldenMaster/save_types.json`). 수치는 여전히 Golden Master 자동 검증으로 확인한다.
- 플랫폼 분기(`#if UNITY_ANDROID`/`UNITY_IOS`) 코드를 바꾸면 에디터 컴파일로는 확인되지 않는다. `PlayerBuildInterface.CompilePlayerScripts`로 안드로이드 스크립트를 따로 컴파일해 본다. iOS는 `TestLimitPackage.cs`의 기존 에러 때문에 지금 컴파일되지 않는다.

- **테스트는 늘 소리 없이 돌린다.** 에디터 자동 검증 · 자동 플레이는 `TestMute`가 Game 뷰 음소거를 켜고(끝나도 켜 둠), 확인용 빌드는 `-steambench` · `-steamsim`이 음량을 0으로 둔다. 새 테스트 도구도 소리를 끈 채 시작하게 만들고, 다른 방법으로 플레이하기 전에는 `tools/editor_cmd.sh "run TestMute.Mute"`를 먼저 부른다.

## 토큰을 아끼는 작업법

- **먼저 지도를 본다.** 파일을 뒤지기 전에 `docs/ARCHITECTURE.md` 0장 표(어디에 무엇이 있나)와 `docs/DB_CATALOG.md`(DB별 테이블·세이브 키·의존·사용 횟수)에서 위치를 찾고, 그 파일만 연다. 콘텐츠 추가는 `docs/refactor/CONTENT_GUIDE.md`의 해당 장만 읽는다.
- **큰 파일은 통째로 읽지 않는다.** `grep -n`으로 위치를 찾고 필요한 줄 범위만 읽는다. 큰 파일: `Namo.cs`(본체만, 역할별 `Namo.*.cs`로 나뉨), `StageFlowController.cs`, `NemoStageStatGetter.cs`, `ArtifactList.cs`(1회 효과 switch), `GachaRatioInfoDatabase.cs`, 이벤트 클래스(200~380줄).
- **읽지 말 것:** `*.prefab`, `*.unity`(수만 줄 YAML. 필요하면 `grep -n`으로 특정 GUID·필드만), `Default Local Group.asset`(Addressables, 주소는 `grep -n "m_Address: 주소"`), `Library/`, `GoldenMaster/fixtures/*.json`·`baseline/*.json`(수십만 자, python으로 필요한 값만 뽑는다), `docs/DB_CATALOG.md` 전체(해당 DB 줄만 grep).
- **검증 결과는 요약만 본다.** 자동 검증은 MCP로 시작한 뒤 `tools/gm_wait.sh`를 돌리면 첫 줄과 차이 있는 줄만 나온다. 보고서 파일 전체를 열지 않는다.
- **MCP 출력 줄이기.** `run_tests`/`get_test_job`은 `include_details` 없이 `include_failed_tests`만 켜고 `group_names`로 우리 테스트만 돌린다(전체는 패키지 테스트까지 400개). `read_console`은 `types`와 `filter_text`(예: `error CS`)로 거르고 스택트레이스는 필요할 때만. `execute_code`는 짧은 문자열 하나만 `return`한다.
- **반복 작업은 스크립트로.** 여러 파일을 같은 방식으로 바꿀 때는 python 스크립트를 스크래치에 만들어 `--dry`로 먼저 확인한 뒤 적용한다(이벤트 선택지, 클래스 분리, Namo 분리 때 그렇게 했다).
- **문서를 최신으로 유지한다.** 구조를 바꾼 커밋에 ARCHITECTURE.md 등 해당 문서 수정을 같이 넣어야 다음 작업에서 다시 뒤지지 않는다. DB를 추가·삭제하면 `Tools > Docs > DB 목록 갱신`.

자주 쓰는 MCP 코드(`execute_code`, 상태를 바꾸기 전에 인스턴스 확인):
```csharp
if (!Application.dataPath.StartsWith("C:/work/project_nemo")) return "WRONG INSTANCE " + Application.dataPath;
if (EditorUtility.scriptCompilationFailed) return "COMPILE FAILED";
if (EditorApplication.isPlaying) return "playing";
EditorApplication.ExecuteMenuItem("Tools/Golden Master/5. 전체 자동 검증 (세 fixture)");
return "started";
```
그다음 bash에서 `tools/gm_wait.sh`. 코드를 바꾼 뒤에는 `refresh_unity`(compile: request)를 먼저 한다.

**MCP가 없을 때**: 에디터(project_nemo)만 열려 있으면 `tools/editor_cmd.sh refresh`로 컴파일(성공 `loaded`, 실패면 에러 줄), `tools/editor_cmd.sh gm`으로 자동 검증을 돌린다. 창 포커스가 필요 없다. 플레이 중에는 refresh를 거부한다. 에디터가 반응하지 않으면 모달 창(예: Deprecated packages)이 막고 있는지 본다.

## Unity MCP로 작업할 때

- 다른 Unity 프로젝트가 같이 열려 있을 수 있다. `set_active_instance`로 project_nemo를 고정하고, 플레이 진입 직후처럼 연결이 잠깐 끊길 때 명령이 다른 에디터로 갈 수 있으니 상태를 바꾸는 코드는 `Application.dataPath`가 `C:/work/project_nemo`인지 먼저 확인한다.
- 에디터 창에 포커스가 없으면 플레이가 거의 멈춘다(`runInBackground` 꺼짐). 플레이 중에 `Application.runInBackground = true`를 실행한다(플레이를 멈추면 원래대로 돌아온다).
- MCP의 `execute_code`는 CodeDom(C# 6)이고 `AssetDatabase.DeleteAsset`은 막혀 있다. 파일 삭제는 `git rm`으로 한다.
- 스팀판은 로그인이 없다(오프라인). 에디터에서 그냥 플레이하면 이 PC의 `persistentDataPath/save.json`을 읽고 쓴다. fixture 모드는 그 파일 쓰기를 막는다.
