# 리팩토링 인수인계서

다음 작업자(로컬 PC에서 Unity를 쓸 수 있는 Claude)를 위한 문서. 2026-10-16 클라우드 세션에서 코드를 분석한 결과를 정리했다.
이 문서, [README.md](README.md)(계획 요약), [decisions.md](decisions.md)(동작 보존 결정), [../../GoldenMaster/README.md](../../GoldenMaster/README.md)(검증 도구)를 먼저 읽는다.

## 1. 상황

- 게임: 네모원정대 (Unity 모바일, 패키지 `com.dipper.namokiugi`). 4명이 1년 넘게 서비스했고 지금은 업데이트를 멈춘 상태. 서버와 스토어는 운영 중이고 동접은 10명 이하.
- 목표: 리팩토링을 끝낸 뒤 콘텐츠 업데이트를 다시 시작한다. 그 전에 **콘텐츠를 쉽게 추가할 수 있는 구조**로 다듬는다. 유저에게는 깜짝 업데이트로 공개할 예정이다.
- 작업자: 개발자 1명 + Claude. 다른 사람이 동시에 씬이나 프리팹을 수정하지 않는다.
- **가장 중요한 제약: 라이브 유저의 체감 동작을 바꾸지 않는다.** 특히 데미지, 공격 범위, 유닛 성능에 유저가 매우 민감하다. 최고 과금 유저(fixture `top_devil`) 기준으로 확인한다.
- 서버 권한 이전(가챠, PVP, 결제 보상)은 이번 범위에서 제외한다.

## 2. 브랜치

- `ReworkStage`: 스토어 라이브 버전 (v1.7.5, Unity 6000.0.60f1). `main`은 2025-08에 버려진 옛 버전이니 보지 않는다.
- `claude/wizardly-johnson-i26x9t`: 이 세션의 작업 브랜치. ReworkStage 위에 아래 커밋이 올라가 있다.
  - 리팩토링 문서 (`docs/refactor/`)
  - 네모 승계 쿨타임을 서버 보정 시간 기준으로 변경 (`DB/Nemo/NemoLevelSuccessionDB.cs`)
  - Golden Master 검증 도구 (`Assets/Editor/GoldenMaster/`, `Assets/Script/Debug/GoldenMaster/`, `GoldenMaster/`)
  - 세이브 fixture를 `GoldenMaster/fixtures/`로 이동
- ReworkStage에는 쿨타임 수정과 도구 일부가 이미 들어가 있고, `Assets/` 바로 아래에 세이브 txt와 덤프 json이 남아 있다. 작업 브랜치를 ReworkStage에 합치면 정리된다.
- 커밋 메시지는 한국어로 쓴다. 기존 저장소 관례를 따른다.

## 3. 코드 규모와 구조

- C# 1,296개 파일, 약 13만 줄 (`Assets/Script`). 게임 코드에 asmdef가 없어서 전부 Assembly-CSharp로 컴파일된다. 테스트와 CI는 없다.
- 라이브러리: Zenject 9.2, UniRx, UniTask 2.5, DOTween, CodeStage ACTk(Obscured 타입), Newtonsoft(Unity 패키지), TheBackend(뒤끝) SDK 5.18, Firebase Analytics, AppLovin MAX(`Adjust/AdjustManager.cs`라는 잘못된 이름으로 들어 있음), Unity IAP 5.0.0-pre.8, Addressables 1.22.
- Zenject 설치자: `LoginScene/LoginSceneInstaller.cs`(Login), `System/SystemSceneInstaller.cs`(System, 각종 시스템 바인딩), `Lobby/LobbySceneInstaller.cs`, `Stage/StageZenject/StageInstaller.cs`.
- 전역 접근이 많다.
  - `DatabaseCenter.Get<T>()`: 약 1,700곳. 정적 테이블과 유저 데이터를 담은 `Database`/`WritableDatabase` 하위 클래스 약 80개를 `Utility/CSVReader/DatabaseLoader.cs`가 리플렉션으로 등록한다(`[DatabaseDependency]` 순서). `WritableDatabase`는 등록될 때 `Load()`가 불린다.
  - `SaveDataManager.Instance`: 약 200곳.
  - `StageBinder`: `GameObject.Find`로 채우는 정적 필드 15개.
  - `EventBroadcaster`(전역 타입 기반 이벤트), UniRx `Subject` 다수.
- 정적 데이터: `Assets/Table/`의 CSV를 Addressables로 로드한다(`CSVReader`, `TableManager`). 원격 카탈로그는 꺼져 있어서 테이블은 빌드에 포함된다. 뒤끝 차트는 이벤트 키 하나(`194357`)만 쓴다.
- 빌드 씬 인덱스: 0 LoginScene, 1 System, 2 `LobbyScene_Lobby_back_back`(실제 로비), 3 `StageTest`(실제 전투). (2026-10-18 옛 씬 4~12번 삭제) 코드에 `LoadScene(2/3, Additive)`처럼 인덱스가 하드코딩되어 있다.
- 가장 큰 파일: `Stage/Artifact/Artifac/ArtifactList.cs` 3,577줄(switch 115 case), `Charater/NamoBaseCode/Namo.cs` 2,132줄, `Stage/Blessing/BlessingList.cs` 1,648줄, `TraitList.cs` 924줄.

## 4. 절대 깨면 안 되는 것

### 4-1. 세이브 형식
- 모든 진행 데이터는 뒤끝 CloudSave의 `"Player"` JSON 하나다(`LoginScene/PlayerDataManager.cs`, `LoginScene/SaveDataManager.cs`). 기능마다 최상위 키 하나를 쓴다.
- Newtonsoft로 직렬화하고 ACTk 변환기를 붙인다. **public 필드 이름이 그대로 JSON 키**이므로 이름을 바꾸면 유저 데이터가 사라진다. 바꿔야 하면 `[JsonProperty("기존이름")]`으로 고정한다.
- 그대로 유지해야 하는 특이한 형식:
  - 오타 키: `SuccecsionData`, `StagePrograssDB`, `NamoCount`, `GuildRadeScore`, `sm_event_roullet_`
  - ValueTuple 필드는 `Item1`, `Item2`로 저장된다(`StageDB.lastClearStage` 등).
  - `PresetDatabase`에는 UniRx Subject 상태(`"OnNemoIdChanged": {"HasObservers": false}`)까지 저장되어 있다.
  - enum은 숫자로 저장된다. enum 멤버 순서를 바꾸면 안 된다. enum을 키로 쓰는 Dictionary는 이름으로 저장된다(`DeckType`).
  - 미션 진행도는 문자열(`"Value": "5"`)로 저장된다.
  - 상품 ID 자체가 키로 쓰인다(`dia_300` 등).
- 스키마 버전과 마이그레이션 계층이 없다. 없는 키는 `Activator.CreateInstance<T>()`로 기본값이 된다.
- 뒤끝 GameData 테이블: `ShowUserData`(공개 프로필, PVP 방어덱), `Stage`, `HardStage`, `Tower`, `InfinityMode`, `GuildRadeScore`, `PvpScore`, `SummerEventStage`, `QuizModeTable`, `QuizModeDailyTable`.

### 4-2. 인스펙터 직렬화
- `[SerializeField]` 약 3,700개, 버튼 등 UnityEvent에 메서드 이름 문자열로 연결된 곳 504개. `[FormerlySerializedAs]`는 하나도 없다.
- MonoBehaviour의 필드 이름, public 메서드 이름, 클래스 이름, 파일 위치(meta GUID)를 바꾸면 프리팹 연결이 조용히 끊긴다. 이름을 바꿀 때는 반드시 `[FormerlySerializedAs]`를 붙이고 UnityEvent 연결을 검색한다.
- `GameObject.Find`, `transform.Find`로 찾는 하이어라키 이름("NamoBattleManager", "Popup Menu" 등)도 바꾸지 않는다.

### 4-3. 밸런스 동작
[decisions.md](decisions.md)에 항목별로 정리되어 있다. 요약하면 **지금 라이브 동작은 버그처럼 보여도 보존한다.** 대표적인 것:
- 아웃게임 최종 데미지 `/100 + 1`, 정수 치명타 판정, 적 생성 경로의 최종 데미지 계산, 디버프 선형 차감, 스테이지 스탯 포인트 상한 없음.
- 스킬 데미지가 두 번 곱해지는 유닛: 마법사(1003) 스킬1 폭발, 귀인(1018) 스킬3 폭발, 인페르노(1011) 스킬2 폭발.

## 5. 스탯과 데미지 구조 (리팩토링 1순위 대상)

### 아웃게임 스탯: `DB/Nemo/NemoStat/NemoStatGetter.cs`
- `GetNemoStatData(id)` → `GetNemoHapStat` → 보물 % → `finalDamage = finalDamage/100 + 1`.
- `GetNemoHapStat`: `nemoStat`(기본값 + 레벨/등급/장비 공격력·체력)에 아래 보너스를 **모두 같은 원본(`nemoStat`) 기준 %로** 더한다. 순서: 아웃게임 합계(연구소, 정원, 멤버십, 마을, 보물, 수집 → `OutGameValueDatabase`), 잠재능력, 장비 등급, 장비 옵션, 타입 보너스. float 덧셈 순서까지 결과에 영향을 준다.
- `NemoInfoDatabase.NemoStatData.operator+`는 `attFactor`, `hpFactor`를 버린다.
- 레벨 비율(`LoadLevelRatio`)은 주석 처리되어 항상 1이다. 장비 체력은 `stat * (1 - attFactor) * 42`.
- 전투력: `GetTotalPower` (같은 공식이 오버로드 두 개에 복사되어 있음).

### 스테이지 스탯: `DB/Nemo/NemoStatOutSystem.cs/NemoStageStatGetter.cs`
- 전역 하나(`nemoStatData`)를 덱 전체가 공유한다. 아티팩트, 수정자, 키워드만 슬롯(5개)별 배열이다.
- 포인트 하나당 +20%, 0 아래로는 7씩. 상한과 하한은 의도적으로 없앴다.

### 전투 유닛: `Charater/NamoBaseCode/Namo.cs`
- 스탯 레이어 시스템(`NamoStat.cs`): StatType(Damage, Hp, MoveSpeed, AttackSpeed, TimeScale, HitDamageScale, Guard, k_* 키워드), 레이어 Base/Multiply/FinalMultiply/Additive/DeBuff/RFinalMultiply. 레이어 안에서는 합산(DeBuff는 곱), 레이어끼리는 곱(Additive는 더함).
- **스탯 조합 코드가 3벌 복사되어 있고 이미 서로 다르다.** 합칠 때 각 경로의 결과가 그대로 나와야 한다.
  - `SetStatData`(약 1984줄): 아군 덱 생성 경로. `plusStatData.damage/100`을 Multiply 레이어에 넣고, `statData.finalDamage`는 쓰지 않는다.
  - `UpdateStatData`(약 1924줄): 적 생성 경로(`StageWaveEnemySpawn.SpawnEnemy`). `statData.finalDamage + plusStatData.finalDamage`를 Multiply 레이어에 넣는다.
  - `SetChangePlusStatData`(약 1876줄): 스테이지 중 스탯 변경. 수정자가 하나라도 있으면 바로 끝나서 사실상 동작하지 않는다(보존).
- `GetStat`은 호출할 때마다 Dictionary를 만들고 매 프레임 `GetTimeScale`에서 불린다. 성능 개선 후보지만 결과가 같아야 한다.
- 데미지: `AttObject.HitDamage` → `Namo.GetDamage`. 방어 → 공격 타입 저항 → guard → 피격 체인(`damageChains`) → 공격자 체인(`damageAttackerChains`) → 상태 → 배율 × 치명타. 여러 유닛이 `GetDamage`를 오버라이드한다(DefKnight, SpaceSpear, Devil, HalfMoonBear, DarkMatter, CosmicNemo, GodFighter, SpaceSwordMan, Fighter).
- 덱 생성: `NamoDeckCreate.SpawnDeck` (`stat.hp`, `stat.damage`를 int로 자름, 슬롯 수정자, `NemoOtherStat` 키워드 추가).

## 6. 확인된 문제 (결정 전, 승인 받고 고칠 것)

동작이 바뀌는 수정은 하나씩 사용자 승인을 받고 [decisions.md](decisions.md)에 기록한다.

| 문제 | 위치 | 비고 |
|---|---|---|
| 업로드 중에 들어온 저장 요청을 버림 | `PlayerDataManager.RequestUpload` (`if(_isUploading) return;`) | 대기열에 넣고 끝난 뒤 다시 올리기 |
| 일시정지/종료 시 저장하지 않음. `AppPauseCheck`는 오히려 저장을 막음 | `BackEnd/AppPauseCheck.cs`, `BackEndManager.OnApplicationQuit`(MonoBehaviour가 아니라 호출 안 됨) | |
| 최상위 값이 JObject가 아니면 저장 전체가 실패 | `PlayerDataManager` `(JObject)o.Value` | |
| 우편 보상을 서버 확인 전에 지급하고 결과를 무시 | `DB/Post/PostDB.cs` `ReceivePost` | 중복 수령 가능 |
| 결제 영수증 검증이 실패해도 구매를 확정해서 아무것도 못 받고 소모됨 | `IAP/IAPManager.cs` | 네트워크 실패 포함 |
| `receipt.Substring(IndexOf("GPA"), 24)` 크래시 위험, 결과도 안 씀 | `IAP/IAPManager.cs` | |
| 가챠 재시도 20회 실패 시 id 0 반환 | `DB/Gacha/GachaRatioInfoDatabase.cs` | |
| `OnActiveNoAds`가 접근할 때마다 새 Subject를 돌려줘서 구독이 동작 안 함 | `DB/Ads/AdsDB.cs` | |
| 광고 제거 유저는 도크 부스트를 광고 없이 무제한으로 받음 | `Factory/Docker/DockerBoostAdsButton.cs` | |
| 지역 설정에 따라 달라지는 float 파싱 | `PvpNew/PvpDeckConvert.cs`, `PvpDB.cs`, `ArtifactInfoDB.cs`, `NemoStageStatGetter.SetSpecialStatFromString`, `CSVReader.Read` | 로그인 시 InvariantCulture를 설정하긴 함 |
| 덱 슬롯 인덱스 불일치 (키 0을 건너뛴 인덱스 vs 리스트 위치) | `NamoDeckCreate.SpawnDeck` vs `ArtifactList` | 키 0이 없으면 증상 없음 |
| 적 소환마다 `Debug.Log` | `Stage/Flow/BattleSystem/StageSigmoid.cs` | 성능 |
| 런타임 코드의 `using NUnit.Framework;` | `Charater/42_LightningWizard/NamoLightningWizard.cs`, `Quiz/QuizUI/QuizNemoStatBubble.cs` | test-framework를 빼면 빌드 깨짐 |
| 스테이지 이어하기 때 고른 축복의 효과를 다시 실행 → 골드 지급 같은 1회성 축복이 중복될 수 있음 | `Stage/Flow/PrograssSaveLoad.cs`, `StageBlessingController.UseBlessing` | 보존 결정(decisions 21): 이어하기는 1웨이브에서만 되고 골드 영향이 작음 |
| 특성 `LevelUp` 경계 체크가 한 칸 어긋남(`id > traitList.Count+1`), `RandomLevelDown`이 `stageTraits[0]` 접근·범위 어긋남 | `StageTraitController.cs` | 등록 안 된 id면 KeyNotFound. 2026-10-18 조사로 발견 |
| 적으로 나온 유닛의 스킬 사용표가 1040번까지만 있어 1041번 이후 유닛은 적일 때 스킬을 안 씀 | `StageEnemySkillUse.cs` | 의도(decisions 22): 강한 유닛이라 일부러 끔 |
| 이벤트 28이 CSV에는 있지만 프리팹·Addressables 주소가 없음 | `Table/Event/stage_event.csv` | 지금은 어떤 풀에도 없어서 증상 없음. 풀에 넣으면 NRE |

## 7. 죽은 코드 후보 (참조 확인 후 삭제)

- `IAP/IAPManager_2.cs`: 전부 주석.
- ~~`Pvp/` 폴더(옛 PVP)~~ 2026-10-18 삭제. 로비 탭(`Popup Pvp`, `Button Versus`), `canvas_pvp`/`PvpRow`/`PvpDefenseRow` 프리팹, `Pvp`/`PvpStage` 씬(빌드 10·11번), Addressables 주소 `Pvp`도 함께 정리했다.
- 씬: ~~`LobbyScene_Lobby_back`, `Title`, `StageJunbo`, `StageResult`, `Shop`, `ShopDraw`, `NemoFactory`~~ 2026-10-18 삭제. 빌드 4~9번(`SampleScene`, `Lobby`, `PunchEarn`, `Deck`, `Lab`, `Equipment`)도 옛 `Lobby` 씬의 버튼으로만 서로 이동하던 옛 흐름이라 삭제했고, `Namo.OnEnable`의 `"SampleScene"` 분기도 지웠다. 지금 빌드 목록은 0 LoginScene, 1 System, 2 LobbyScene_Lobby_back_back, 3 StageTest 네 개뿐이다.
- ~~공장 도크(상자 슬롯, 광고 부스트)~~ 2026-10-18 삭제. 화면(`Popup Docker.prefab`)이 어디서도 열리지 않는 더미였다. `DockerDatabase`는 세이브를 읽고 쓰지 않았고, 이 기능을 목표로 하는 메인 퀘스트도 없다. 상자 열기(`DockItem`, `DockInfoDatabase`, `dock_info.csv`)는 인벤토리에서 쓰는 라이브 기능이라 남겼다. 퀘스트 enum `RegistNemoInDocker = 8`도 숫자 저장이라 남겼다.
- ~~아무도 쓰지 않는 DB 7개~~ 2026-10-18 삭제: `AnotherStoryDB`, `DockDatabase`, `EquipmentOptionInfoDatabase`, `EquipmentPresetDB`, `EquipmentSmeltingDB`, `NemoTowerDatabase`, `RewardDB`. 이름 참조가 없고 세이브를 읽지 않았다(왕복 검사 키 수 그대로). `LoginTimeDatabase`도 참조는 없지만 생성될 때 세이브 `LoginTime`을 갱신해서(운영에서 마지막 접속 확인용일 수 있음) 남겼다.
- 참고: 로비의 `Chat Obj`에 붙은 `ChatManager`는 클래스 전체가 주석이라 빈 컴포넌트(Missing Script)로 남아 있다. 기존부터 그랬다.
- `Debug/DebugInstaller.cs` 등 주석만 남은 디버그 코드.
- `TestCode.cs`는 죽은 코드가 아니다(`hpBar.prefab` 등에서 참조).
- 저장소 루트의 `*_BurstDebugInformation_DoNotShip`, `testnamo_BackUpThisFolder...` 폴더.

## 8. 검증 도구 (Golden Master)

사용법은 [GoldenMaster/README.md](../../GoldenMaster/README.md). 요약:
- `Tools > Golden Master` 메뉴. fixture 세이브로 게임을 띄우고(클라우드 업로드와 ShowUserData 쓰기 차단) 값을 덤프하고 비교한다. float는 비트까지 비교한다.
- fixture: `GoldenMaster/fixtures/top_devil.json`(최고 과금, 4-50, Lv110), `mid_2-3.json`(Lv55), `beginner_1-5.json`(Lv4).
- 기준값 상태:
  - 아웃게임 네모 스탯 덤프(메뉴 2): **완료.** `GoldenMaster/baseline/*.json`. 세 세이브 모두 네모 46마리, 에러 없음.
  - 전투 유닛 덤프(메뉴 4): **완료 (2026-10-18).** `GoldenMaster/baseline/battle_*.json`. 스테이지 진입 방법은 GoldenMaster/README.md에 고정했다. 세 fixture 모두 새 플레이로 다시 떠서 차이 0을 확인했다.
- 이 도구가 못 잡는 것: 전투 중 쌓이는 효과(타격당 최종 데미지 증가, 시간 경과 오라·버프), 유닛 스킬 코드 안의 배율(마법사 폭발 등). 유닛 스킬 코드를 건드리기 전에 "전투 중 타격 로그" 도구를 추가로 만든다.

## 9. 작업 순서

각 단계는 작은 커밋으로 나누고, 단계가 끝날 때마다 Golden Master 비교 결과가 **차이 0**이어야 다음으로 넘어간다.

### 0단계. 환경 확인
**2026-10-18 완료.** 컴파일 에러는 전투 덤프 도구의 잘못된 함수 호출 하나였고 고쳤다. 메뉴 2 재덤프는 세 fixture 모두 차이 0이었고, 메뉴 4 기준값을 추가했다.

1. 작업 브랜치를 Unity 6000.0.60f1로 열고 컴파일 에러가 없는지 확인한다. Golden Master 도구는 클라우드에서 가짜 클래스로만 컴파일 확인을 했다.
2. 메뉴 2로 세 fixture를 다시 덤프해서 `baseline/`과 비교한다. 차이가 0이어야 도구 자체가 결정적이라는 뜻이다. 차이가 있으면 원인(날짜 의존 값 등)부터 찾는다.
3. 메뉴 4(전투 유닛 덤프)를 실행해서 에러를 고치고, 세 fixture의 전투 기준값을 `GoldenMaster/baseline/battle_*.json`으로 커밋한다. 스테이지 진입 방법(예: 1-1 새로 시작, 첫 웨이브)을 README에 고정한다.

### 1단계. 저위험 정리 (동작 변화 없음)
**2026-10-18 진행 상황.** 완료: 적 소환 로그 제거, 런타임 `using NUnit` 제거, `IAPManager_2.cs`·`DebugInstaller.cs` 삭제, 빌드에 없는 씬 6개와 `LobbyScene_Lobby_back`(빌드 12번, 마지막이라 다른 인덱스는 그대로) 삭제, 루트의 빌드 부산물 폴더 정리. Golden Master는 메뉴 2·4 모두 세 fixture에서 차이 0이었고, 로비/스테이지/상점/PVP 진입도 확인했다.
`Substring("GPA")`는 승인을 받아 삭제했다(decisions.md 14번). 옛 `Pvp/` 폴더도 정리했다. 옛 PVP 화면은 로비 `TabSwitch`의 6번째 탭이었는데, 여는 버튼(`Button Versus`)이 꺼져 있고 켜는 코드가 없어서 유저가 열 수 없었다. 탭 배열 두 개(`tabObjects`, `tabButtons`)를 5개로 같이 줄였고, 하단 탭 5개 전환과 PVP 진입을 확인했다. `Debug/`의 나머지 디버거(Level/Gold/Pet/Stage)는 아무도 쓰지 않지만 개발용 치트 도구라 남겨 두었다.

- 6장의 문제 중 동작 변화가 없는 것: `Substring("GPA")` 제거, 적 소환 로그 제거, 런타임 `using NUnit` 제거, 미사용 변수 정리.
- 7장의 죽은 코드 삭제. 하나씩 참조를 확인한다(GUID 검색, UnityEvent 메서드 이름 검색).
- 확인: 컴파일, Golden Master 차이 0, 로비/스테이지/상점/PVP를 직접 한 번씩 진입.

### 2단계. 저장 안정성 (동작 변화 있음, 승인 필요)
- 업로드 대기열, 일시정지 시 저장, `(JObject)` 캐스트 방어, 우편 지급 순서, 결제 검증 실패 처리.
- 세이브 스키마 버전 필드와 마이그레이션 진입점을 추가한다. 기존 키는 하나도 바꾸지 않는다.
- 세이브 왕복 테스트: fixture를 불러와서 다시 저장했을 때 JSON이 원본과 같은지(키 순서 제외) 확인하는 에디터 도구 또는 EditMode 테스트를 만든다.

### 3단계. 스탯 계산 통합 (리팩토링 핵심)
- 아웃게임 스탯 계산을 순수 C# 클래스로 모은다. `DatabaseCenter`에서 값을 받아 계산만 하는 형태로 만들어 테스트할 수 있게 한다. float 연산 순서를 그대로 유지한다.
- `Namo.cs`의 스탯 조합 3벌을 한 곳으로 모으되, 아군·적·변경 경로의 차이는 명시적인 옵션으로 남긴다. 합쳐서 결과가 달라지면 안 된다.
- 확인: 메뉴 2와 메뉴 4 모두 세 fixture에서 차이 0.

### 4단계. 콘텐츠 확장 구조
- 아티팩트(`ArtifactList.cs` switch), 축복(`BlessingList.cs`), 특성(`StageTraitController`), 스테이지 이벤트(`Stage/Event/UI/List/` 35개 클래스, 버튼 연결과 확률 굴림 복붙), 스테이지 타입 분기(`STAGE_TYPE ==` 68곳)를 등록 방식으로 바꾼다. 목표: 새 콘텐츠 = CSV 한 줄 + 효과 클래스 하나.
- 이 단계 전에 "전투 중 타격 로그" 도구를 만들어 아티팩트·축복 효과를 검증할 수 있게 한다.

### 5단계. 구조 정리
**2026-10-18 진행 상황.** 게임 코드 asmdef 분리는 하지 않기로 했다. 프리팹·씬의 UnityEvent 419곳이 `m_TargetAssemblyTypeName: 클래스, Assembly-CSharp`처럼 어셈블리 이름을 문자열로 들고 있어서, 클래스를 다른 어셈블리로 옮기면 버튼 연결이 조용히 깨질 수 있다. 또 asmdef는 Assembly-CSharp를 참조할 수 없어서 일부만 떼려면 의존을 먼저 풀어야 한다. 대신 EditMode 테스트를 asmdef 없이 `Assets/Editor/Tests/`(Assembly-CSharp-Editor)에 두었다: 세이브 스키마, 유물 등록 표, 배경 키, 세이브 왕복(키→타입 표 `GoldenMaster/save_types.json`은 Golden Master 자동 검증이 갱신). DB 로딩이 필요한 스탯 계산은 플레이가 필요해서 Golden Master로 검증한다.

- 게임 코드를 asmdef로 나누고 EditMode 테스트를 붙인다(스탯 계산, 세이브 왕복, 가챠 확률 테이블).
- 선택: 원격 테이블(스토어 업데이트 없이 밸런스 수정), UniRx 교체 여부 검토.

## 10. 작업 규칙

- 동작이 바뀌는 수정은 먼저 사용자에게 묻고 [decisions.md](decisions.md)에 남긴다. 버그처럼 보여도 마음대로 고치지 않는다.
- 세이브 키, 직렬화 필드 이름, 클래스 이름, 파일 위치를 바꾸지 않는다. 필요하면 위 4장의 방법을 쓴다.
- float 계산식은 연산 순서까지 유지한다(덧셈 순서, int 잘림 위치).
- 실제 계정 데이터로 Golden Master를 돌리지 않는다. 항상 테스트 계정 + fixture로 한다.
- 단계마다 Unity 컴파일, Golden Master 비교, 수동 진입 확인 결과를 사용자에게 보고한다.

## 11. 콘텐츠 추가 방법

유물, 축복, 특성, 스테이지 이벤트, 스테이지·월드, 새 네모를 넣는 방법은 [CONTENT_GUIDE.md](CONTENT_GUIDE.md)에 정리했다(2026-10-18).
