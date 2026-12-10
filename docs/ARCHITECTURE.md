# 네모원정대 코드 구조 지도

빠르게 길을 찾기 위한 문서. 코드를 바꿀 때 구조가 바뀌면 이 문서도 같이 고친다(마지막 갱신 2026-10-18).
관련 문서: [refactor/HANDOFF.md](refactor/HANDOFF.md)(규칙·이력), [refactor/CONTENT_GUIDE.md](refactor/CONTENT_GUIDE.md)(콘텐츠 추가 순서), [refactor/decisions.md](refactor/decisions.md)(동작 보존 결정), [../GoldenMaster/README.md](../GoldenMaster/README.md)(검증 도구).

## 0. 어디를 보면 되나

| 찾는 것 | 위치 |
|---|---|
| 게임 시작 | `Script/UI/MenuLoginClient.cs`(스팀판은 로그인 없이 `StartOffline` → 로컬 세이브 → System 씬), `Script/LoginScene/` |
| 세이브("Player" JSON, 스팀판은 `persistentDataPath/save.json`) | `Script/LoginScene/SaveDataManager.cs`, `PlayerDataManager.cs`(파일 읽기·쓰기, `.bak` 백업), `SaveSchemaMigration.cs` |
| 정적 테이블·유저 데이터 DB | `Script/Utility/CSVReader/DatabaseCenter.cs`(`Database`, `WritableDatabase`, `DatabaseCenter.Get<T>()`), `DatabaseLoader.cs`, 각 DB는 `Script/DB/`. **DB별 테이블·세이브 키·의존·사용 횟수는 [DB_CATALOG.md](DB_CATALOG.md)** (`Tools > Docs > DB 목록 갱신`으로 재생성) |
| 네모 아웃게임 스탯·전투력 | `Script/DB/Nemo/NemoStat/NemoStatGetter.cs` |
| 스테이지 안 스탯(포인트·유물 슬롯) | `Script/DB/Nemo/NemoStatOutSystem.cs/NemoStageStatGetter.cs` (**`NemoStatOutSystem.cs`는 폴더 이름이다**) |
| 전투 유닛 | `Script/Charater/NamoBaseCode/Namo*.cs`(기반, 4장), 유닛별 `Script/Charater/<번호>_<이름>/` |
| 데미지 계산 | `Namo.GetDamage`(`Namo.Combat.cs`, 유닛별 오버라이드 있음), 공격 오브젝트 `Script/Attack/AttObject.cs` |
| 버프·디버프 | `Script/Charater/NamoBaseCode/BufList.cs`(`BufBase` 등) |
| 스테이지 진행 | `Script/Stage/Flow/NormalStageSystem.cs`(모드·웨이브), `StageFlowController.cs`(결과 처리) |
| 적 생성 | `Script/Stage/Flow/StageEnemySpawner.cs`, `Script/Stage/Flow/BattleSystem/StageWaveEnemySpawn.cs` |
| 덱 생성 | `Script/Charater/NamoBaseCode/NamoDeckCreate.cs` |
| 유물 | 지속 버프 표 `Script/Stage/Artifact/Artifac/ArtifactBuffRegistry.cs`, 버프 클래스 `Artifac/Buffs/`, 1회 효과 `ArtifactList.ArtifactOneFactory` |
| 축복 | `Script/Stage/Blessing/BlessingList.cs`(enum·생성), 클래스 `Blessing/Blessings/`, 컨트롤러 `Script/Stage/Artifact/StageBlessingController.cs` |
| 특성 | `Script/Stage/Trait/TraitList.cs`(기반), 클래스 `Trait/TraitList/`, 컨트롤러 `StageTraitController` |
| 스테이지 이벤트 | 기반 `Script/Stage/Event/UI/StageEventObjUI.cs`, 이벤트별 `Stage/Event/UI/List/`, 생성 `Stage/Event/StageEventUI.cs` |
| 스테이지 배경 | `Script/Stage/Background/StageBackgroundImage.cs` |
| 로비 탭·팝업 | `Script/UI/TabSwitch.cs`, `Script/UI/PopupAgent.cs`, 하단 탭 프리팹 `Prefab/UI/Lobby/Popup Menu Group.prefab` |
| 스팀판 로비 · 메타 | `Script/Single/`: `SteamLobby.cs`(지도 · 덱 편성 · 연구소 · 유닛 · 유물 도감, 로비 씬 위에 코드로 그림), `SteamUi.cs`(UI 조립 도우미. 물건은 가운데 1920×1080 `Frame`에, 바탕은 `Fill`에), `SteamResult.cs`(판 결과 창), `SteamStartGift.cs`(출발 선물), `SteamDeckField.cs`(덱 드래그 배치), `SteamHotkeys.cs`(판 안 단축키), `SteamSettings.cs`(설정 화면, PlayerPrefs), `SteamText.cs` · `SteamTables.cs`(문자열 표, 게임 표 · 프리팹 글자를 지금 언어로), `SteamSprites.cs`(글자가 그려진 단추 그림을 언어에 맞게), `SteamResume.cs`(판 중간 저장 · 이어하기), `SteamSelfTest.cs`(출시형 빌드 자동 점검), `SteamFixedStep.cs`(배속 고정 간격), `SteamMetrics.cs`(플레이테스트 지표 JSONL), `SteamCampaign.cs`(판 · 해금 · 덱 칸), `SteamMeta.cs`(세이브: 훈장 · 연구소 · 유닛 판 수 · 유물 도감), `SteamMedals.cs`, `SteamLab.cs`, `SteamMode.cs`(스위치) |
| 스팀판 엔딩 뒤 · 로그 | `Script/Single/SteamMission.cs`(원정 등급 규칙 · 끝없는 원정 · 보스 러시 · 일일 원정, 같은 파일의 `SteamEnding`이 유닛 11종 조건), `Resources/SteamRuns/steam_run_101 · 102.txt`, `Script/Single/SteamLog.cs`(세션 로그 파일). 규칙 표는 docs/steam/PLAN.md 4장 |
| 서버(스팀판은 SDK 없음) | `Script/Single/BackEndManager.cs`(이름만 남음: 시간은 PC 시계 KST, 금칙어 필터는 거르지 않음), `Script/Single/OfflinePlayer.cs`(닉네임 · 계정 정보 대체), `Script/Single/OfflineMode.cs`, `Script/BackEnd/` |
| 결제(스팀판은 없음) | `Script/IAP/IAPManager.cs`(가격 0, 구매 항상 실패), `Script/IAP/OfflineStoreTypes.cs`(`Product` · `ProductType` 대체) |
| 광고(스팀판은 없음) | `Script/Adjust/AdjustManager.cs`(`ShowAds`가 광고 없이 바로 보상), `Script/DB/Ads/AdsDB.cs` |
| 분석(퍼널·리텐션) | 스팀판은 보내지 않음. `Script/Firebase/AnalyticsLog.cs`, 경제 로그 자리는 `Script/Single/OfflineGameLog.cs`(빈 함수, 인자 `Param`도 여기) |
| 가챠 | `Script/DB/Gacha/GachaRatioInfoDatabase.cs`, `Script/Gacha/` |
| 검증 도구 | `Assets/Editor/GoldenMaster/`, 테스트 `Assets/Editor/Tests/` |

폴더 규모(파일/줄): Stage 399/28k, Charater 163/17k, DB 133/20k, UI 158/11k, Event 109/10k, Lobby 102/8k. 나머지는 기능별 작은 폴더(NemoTower, Deck, Tutorial, Euqipment, Factory, PvpNew, Guild, Package, Gacha 등). 폴더 이름의 오타(`Charater`, `Euqipment`, `Artifac`)는 GUID 때문에 그대로 둔다.

## 1. 씬과 시작 흐름

빌드 씬은 네 개뿐이다: 0 `LoginScene`, 1 `System`, 2 로비, 3 `StageTest`(모든 전투 모드 공용). 2번은 에디터에서 `LobbyScene_Lobby_back_back`(모바일 로비, 자동 검증용), 빌드에서 `SteamLobby`다(`SteamBuildSettings.BuildScenes`가 바꿔 넣음).

1. `LoginScene` → `MenuLoginClient.StartOffline`이 로컬 세이브를 읽는다(로그인 없음).
2. `System` 씬을 Additive 로드. `SystemSceneInstaller`(Zenject)가 전역 시스템을 바인딩: `SaveDataManager`, `PlayerDataManager`, `BackEndManager`, `DatabaseLoader`, `IAPManager`, 각종 이벤트·상점·출석·멤버십 시스템 등.
3. `PlayerDataManager.Load()`가 클라우드 "Player" JSON을 받는다(Golden Master fixture 모드면 파일). 받으면 `SaveSchemaMigration.Migrate`.
4. `DatabaseLoader`가 `Database` 하위 클래스를 리플렉션으로 모두 찾아 `[DatabaseDependency]` 순서로 생성·등록한다. `WritableDatabase`는 등록될 때 `Load()`(세이브에서 자기 키를 읽음).
5. 로비 씬(2) 로드. 스테이지 입장은 로비를 내리고 씬 3을 Additive 로드, 끝나면 반대로(`SceneLoadingSystem.StartLoad(2, 3)` 등, 인덱스 하드코딩).

## 2. 공통 기반

- **DI**: Zenject 9. 설치자는 `LoginScene/LoginSceneInstaller.cs`, `System/SystemSceneInstaller.cs`, `Lobby/LobbySceneInstaller.cs`, `Stage/StageZenject/StageInstaller.cs`. 다만 전역 정적 접근이 훨씬 많다.
- **전역 접근**: `DatabaseCenter.Get<T>()`(약 1,700곳), `SaveDataManager.Instance`(약 200곳), `StageBinder`의 정적 필드(스테이지 오브젝트 참조), `NormalStageSystem.STAGE_TYPE`/`STAGE_KEY`.
- **데이터 로드**: CSV/TXT는 `Assets/Table/`에 있고 Addressables TextAsset으로 `CSVReader.ReadResource("주소")`, 에셋은 `AddressableLoader.Load<T>("주소")`(동기). 주소 규칙: 유닛 `Nemo/<id>`, 이벤트 UI `Event/UI/<id>`, 스테이지 웨이브 `Stage/stage_<w>_<s>`, 축복 아이콘 `Blessing/Sprite<id>`, 배경 `StageBackground/<키>`.
- **세이브**: DB가 `SaveDataManager.Instance.Get<T>("키")`로 자기 데이터를 받는다. 저장(`Save()`)은 3초 디바운스 후 모든 키를 직렬화해 업로드, 업로드 중 요청은 대기열(decisions 15). public 필드 이름이 JSON 키다. 백그라운드 전환 시 즉시 저장(`SaveNow`).
- **이벤트**: 전역 `EventBroadcaster.Broadcast<T>(struct)` / `GetSubject<T>()`, 그 외 UniRx `Subject` 다수.
- **UI**: 팝업은 `PopupAgent.PushPopup("Popup/이름")`(Addressables) 또는 씬 안 오브젝트. 로비 하단 탭은 `TabSwitch`(`tabObjects`와 `tabButtons` 배열이 짝).

## 3. 스탯과 데미지

1. **아웃게임**: `NemoStatGetter.GetNemoStatData(id)` = 기본값(레벨·등급·장비) + 같은 원본 기준 %들(아웃게임 합계, 잠재능력, 장비 등급, 장비 옵션, 타입) + 보물 % → `finalDamage = finalDamage/100 + 1`. float 덧셈 순서가 결과에 영향을 준다.
2. **스테이지**: `NemoStageStatGetter.nemoStatData`(덱 공용 전역, 포인트 하나당 +20%) + 슬롯별 유물·수정자·키워드.
3. **전투 유닛**: `NamoDeckCreate.SpawnDeck` → `Namo.SetStatData(stat, stageStat, pos, ...)` → `ApplyStatData`. 보스 소환 적은 `UpdateStatData`(공격력 공식이 다름, decisions 8). 스탯은 레이어 시스템(`NamoStat.cs`: Base/Multiply/FinalMultiply/Additive/DeBuff/RFinalMultiply)으로 합친다.
4. **피격**: `AttObject.HitDamage` → `Namo.GetDamage`: 방어 → 공격 타입 저항 → guard → 피격 체인 → 공격자 체인 → 상태 → 배율 × 치명타(정수 판정).

## 4. 전투 유닛 (`Namo`)

`Namo`는 partial 클래스로 나뉘어 있다(`Script/Charater/NamoBaseCode/`). 필드는 모두 `Namo.cs`에 있다(초기화 순서를 바꾸지 않으려고).
| 파일 | 내용 |
|---|---|
| `Namo.cs` | 필드, 생성자, `Init`/`Initialize*`, `Update`/`FixedUpdate`의 operate 루프, 팀·시간 배율 등 본체 |
| `Namo.Stats.cs` | 스탯 레이어(`StatAdd`/`GetStat`), `SetStatData`/`UpdateStatData`/`ApplyStatData`, 공격력·체력·치명타·방어·크기·사거리 |
| `Namo.Combat.cs` | `GetDamage`(피격 계산), 사망, 보호막·회복·체력바, 손 공격 데미지, 데미지 점수, 피격·적중 operate |
| `Namo.Skills.cs` | `IsSkill`/`UseSkill`, 쿨타임, 스킬 계수·데미지 배율 |
| `Namo.States.cs` | 버프·디버프 상태, 데미지·공격 오브젝트·소환·오라 체인, 소환 목록 |
| `Namo.Motion.cs` | 이동 속도, 애니메이션, 타겟, 손·몸 트랜스폼 |

- `Init()`에서 `id`를 먼저 정하고 `base.Init()` → 스킬·이동·탐색·평타를 operate 목록(`startOperate`, `updateOperate`, `fixedUpdateOperate`, `hitEnemyOperate` 등)에 등록. `Update()`가 목록을 돈다.
- 스킬 발동은 `IsSkill(i)`/`UseSkill(i)`, 쿨타임은 `cooltimeCount`, 계수는 `GetSkillFactorSkill1..3`.
- 버프는 `BufBase`(생성자는 필드만, 효과는 `Init`). 유물·축복·특성 효과도 대부분 `BufBase` 하위.
- 프리팹 자식 순서가 고정이다(손 2개, hpBar, hpBarOutline, Debuf).

## 5. 스테이지

- **모드**: `StageType`(STAGE, DUNGEON, GUILDRAID, PVP, RANKPVP, STAGE_CONTINUE, EVENT, TOWER, QUIZ, ANOTHER_STAGE, INFINITY_STAGE). 규칙 객체 `IStageRule`(`Stage/Flow/UI/StageRule.cs`)은 입장 때 한 번 만들고, 많은 시스템은 `STAGE_TYPE`을 직접 본다(도중에 바뀔 수 있음). 월드 1000은 어나더 월드, 1100은 길드레이드, 1200은 차원 콜로세움(보스 러시, 전투 `StageColosseumScoreSystem`, 기록·랭킹 `ColosseumRecord`, 로비 기능 `ColosseumEventSystem`(점수 보상·퀘스트·출석·패스), 허브 `ColosseumMainPopup`, 기획 [events/boss_rush.md](events/boss_rush.md)). 새 모드 체크리스트는 CONTENT_GUIDE 7장.
- **진행**: `NormalStageSystem.AwakeInit` → `StageStepInfoDatabase.GetStageStep`(웨이브 txt 파싱) → `AddAct`가 웨이브 종류별로 `StageBattleWaveSystem`/`StageEventSystem`/`StageRewardSystem`에 넘김.
- **결과**: `StageFlowController.OpenStageClear/OpenStageFail` → `ApplyStageExp`(경험치) → `GiveRewardsAndShowResult`(+`AddModeRewards`) → 클리어면 `SaveClearProgress`. 랭킹 점수는 클리어 저장 때 `StageDB`가 서버에 올린다.
- **유물·축복·특성·이벤트**: 위 0장 표. 획득 → 1회 효과 / 덱 생성마다 지속 버프. 모바일 이어하기는 축복·특성 효과를 재적용한다(decisions 21). 스팀판 이어하기는 다시 실행한 뒤 수치를 저장값으로 덮어쓴다(`SteamResume`, decisions 34).

## 6. 서버·결제·광고

- **스팀판(오프라인)**: 뒤끝 · 결제 · 광고 · 분석 SDK를 모두 뺐다(1-6). 세이브는 로컬 파일, 서버를 부르던 메서드는 빈 몸통이다(랭킹 조회는 빈 순위 `RankData(0, "", 0, "")`). 아래 세 줄은 모바일판 시절 구조다([steam/PLAN.md](steam/PLAN.md)).
- 뒤끝 SDK 5.18. 클라우드 세이브 "Player" 하나 + GameData 테이블(`ShowUserData`, 랭킹용 테이블들). 서버 권한 이전은 범위 밖(decisions 12).
- 결제: Unity IAP → `ProcessPurchase`에서 뒤끝 영수증 검증 → 성공 시 지급·확정, 네트워크 오류면 대기로 남겨 다음 실행 때 재검증(decisions 18).
- 우편: `DB/Post/PostDB.ReceivePost`는 서버 수령 성공 후 지급(decisions 17).
- 광고: `AdjustManager.ShowAds(callback)`, 광고 제거 유저는 바로 callback.

## 7. 검증

- `Tools > Golden Master > 5. 전체 자동 검증`(1분): 아웃게임 스탯, 아군·적 전투 수치, 세이브 왕복, 결과 처리를 세 fixture로 기준값과 비교. 메뉴 7은 스테이지 이벤트 53개 점검.
- EditMode 테스트(`Assets/Editor/Tests/`, 1초): 세이브 스키마, 유물 등록 표, 배경 키, 세이브 왕복.
- 플랫폼 분기 코드는 `PlayerBuildInterface.CompilePlayerScripts`로 안드로이드 컴파일 확인.
- 밸런스 테스트(`Tools > Balance`, `BalanceTest/README.md`): 최대 강화 유닛을 실제 전투 코드로 싸우게 해 DPS를 잰다. 프레임 간격을 고정(`captureDeltaTime`)해서 재현되며, timeScale로 빠르게 돌리면 결과가 틀어진다.

## 8. 함정

- 세이브 키 오타가 그대로 키다(`SuccecsionData`, `StagePrograssDB` 등). 필드·클래스 이름, 파일 위치, enum 순서를 바꾸지 않는다.
- 프리팹·씬 UnityEvent 419곳이 `클래스, Assembly-CSharp` 문자열을 들고 있어 게임 코드를 다른 어셈블리로 옮기지 않는다.
- `GameObject.Find`/`transform.Find`로 찾는 오브젝트 이름("NamoBattleManager", 이벤트 프리팹의 `EventStart` 등)을 바꾸지 않는다.
- `DatabaseCenter.Get<T>()`는 등록 안 된 타입이면 에러 로그 후 null.
- 스테이지 이벤트 확률은 각 클래스에 하드코딩(CSV의 Chance는 안 쓰임).
- iOS 빌드는 `TestLimitPackage.cs`의 기존 에러로 지금 컴파일되지 않는다.
