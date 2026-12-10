# 콘텐츠 추가 가이드

새 콘텐츠를 넣을 때 고칠 곳과 순서. 2026-10-18 코드 기준이다. 줄 번호는 바뀔 수 있으니 함수 이름으로 찾는다.

공통 사항
- 테이블은 `Assets/Table/` 아래 CSV/TXT이고 Addressables(`Default Local Group`)의 TextAsset으로 로드된다. 새 테이블 파일을 만들면 주소 등록이 필요하다. 기존 파일에 행만 추가하면 필요 없다.
- 이름과 설명은 CSV의 한국어를 그대로 쓴다. 따로 로컬라이즈 테이블은 없다.
- 넣은 뒤에는 컴파일과 `Tools > Golden Master > 5. 전체 자동 검증`으로 기존 수치가 그대로인지 확인한다. 새 콘텐츠 자체는 직접 플레이해서 확인한다.

---

## 1. 유물 (Artifact)

1. `Table/Artifact/stage_artifact.csv`에 행을 추가한다(id, 이름, 설명, 키워드, 공격력/체력, 등급 등). 파서는 `ArtifactInfoDB`.
2. 효과 종류에 따라 하나를 고른다.
   - **지속 버프**(덱을 만들 때마다 유닛에 붙음): `Stage/Artifact/Artifac/Buffs/`에 `BufBase` 상속 클래스 파일을 만들고 `Stage/Artifact/Artifac/ArtifactBuffRegistry.cs`에 `Register(id, (n, d) => new 새버프(n, PERMANENT, d));`를 추가한다. 클래스 → id 역조회도 이 표를 쓴다.
   - **획득 시 1회 효과**: `ArtifactList.ArtifactOneFactory` switch에 case를 추가한다.
3. 획득하면 `NemoStageStatGetter`가 1회 효과를 실행하고, 덱을 만들 때마다 지속 버프를 붙인다.

## 2. 축복 (Blessing)

1. `Table/Artifact/stage_blessing.csv`에 행을 추가한다(`id, name, description, limit, stage_type_condition, rarity`). `limit` 0은 무제한, `rarity` 1/2/3 = Common/Epic/Legendary. 파서는 `BlessingInfoDB`.
2. `StageBlessingID` enum(`Stage/Blessing/BlessingList.cs`)의 `// Add new blessings here` 자리에 **명시적인 값으로** 추가한다(예: `NewBless = 169`). 중간에 끼우면 뒤의 id가 전부 밀린다.
3. `BlessingList.CreateBlessing` switch에 `case StageBlessingID.X: return new XBless(id);`를 추가한다.
4. `Stage/Blessing/Blessings/`에 `StageBlessing`을 상속한 클래스 파일을 만들고 `protected override void BlessingEffect()`를 구현한다. 선택할 때마다 한 번 불린다. 유물 장착을 바꾸는 축복은 `IArtifactBlessing`도 구현한다.
5. 월드별 등장 풀에 넣는다. `Table/StageData/world_data.csv`, `world_data_hard.csv`의 `world{N}_blessings`에 id를 넣고 `world{N}_blessing_amount`를 늘린다. 어나더 월드는 `world_data_another.csv`의 `blessing` 열(`/` 구분).
6. 아이콘을 Addressables 주소 `Blessing/Sprite{id}`로 등록한다.

주의
- 컨트롤러는 **enum 값을 순회**하며 풀에 있는 것만 만든다. enum에 없으면 CSV와 풀에 있어도 나오지 않는다. switch case가 빠지면 null이 들어가서 나중에 NRE가 난다.
- 스테이지 이어하기 때 고른 축복의 `UseBlessing`을 다시 불러 효과를 재적용한다(`PrograssSaveLoad`). 1회성 효과도 다시 실행되지만 이어하기는 1웨이브에서만 되므로 그대로 둔다(decisions 21, 129 룰렛만 예외 처리됨). 새 축복이 큰 1회성 보상을 준다면 이 점을 고려한다. 스팀판 이어하기(`SteamResume`)는 수치를 저장값으로 덮어써서 중복되지 않지만, 판 안의 숫자를 새로운 곳에 두면 저장 항목에 넣어야 한다(docs/steam/PLAN.md 4-8).
- 하드코딩: 133/134/135(골드 축복, 후보가 3개 미만일 때 채움. 월드 풀에 꼭 있어야 함), 124(banSome일 때 제외), 157(ActIndex 29 이후 제외). 모두 `StageBlessingController`.

## 3. 특성 (Trait)

1. **`Table/Artifact/stage_typebonus.csv`**에 행을 추가한다. Addressables 주소는 `Artifact/stage_trait`라서 헷갈린다. `ManaShop/stage_trait.csv`는 다른 테이블이다. 컬럼: `id, name, max, level1..15, desc1..15, address`. 레벨 수는 비어 있지 않은 `levelN` 개수로 정해진다. 파서는 `TraitInfoDB`.
2. `ETraitList` enum(`StageTraitController.cs`)에 추가한다(참조용).
3. `Stage/Trait/TraitList/`에 `TraitList`를 상속한 클래스 파일을 만들고 `public override void Effect(int level)`를 구현한다. 레벨이 오를 때마다 새 레벨로 한 번 불리므로 **증분으로** 구현한다. 생성자에서 `level = 0`, `maxLevel = input.maxLevel`을 설정한다.
4. `StageTraitController.Init`에 `traitList.Add(id, new TraitNew(new TraitListInput { maxLevel = N }));`를 추가한다. N은 CSV의 레벨 수와 같아야 한다(UI와 효과의 최대 레벨 기준이 둘이다).
5. 스테이지 정보 테이블의 `stage_trait` 열(`/` 구분)에 id를 넣는다. 이 열이 비면 `{1..10}`에서 무작위 5개를 쓴다(`StageStepInfoDatabase`). 무작위 풀에도 넣으려면 거기도 고친다.
6. 스프라이트 `Trait/{address}{levelN 값}`(예: `Trait/Kingdom1`)를 등록한다.

주의: id는 1부터 연속이어야 안전하다. 이어하기 때 `LevelUp`을 반복 호출해서 효과를 재적용한다.

## 4. 스테이지 이벤트 (전투 사이의 선택지 이벤트)

1. `Table/Event/stage_event.csv`에 행을 추가한다. 실제로 읽는 건 id뿐이다(이름과 설명은 쓰이지 않고 선택지 컬럼 파싱은 주석 처리됨). **id는 1000 미만**이어야 월드 풀 자동 추가 대상이 된다.
2. `world_data(_hard).csv`의 `world{N}_events`에 id를 넣고 `world{N}_event_amount`를 늘린다. amount를 안 올리면 조용히 무시된다.
3. 특정 스테이지에서 확률을 주려면 `stage_info.csv`/`hard_stage_info.csv`의 `stage_eventlist`에 `id:가중치`를 추가하거나, 웨이브 txt에 `case : id 100`을 쓴다.
4. `Stage/Event/UI/List/`에 `StageEventObjUI`를 상속한 클래스를 만들고 `SelectUI`, `ResultUI`, `GetMainButton`을 구현한다. `SelectUI`에서 선택지 버튼은 `BindChanceChoice(버튼, 결과id, 성공확률)`(이벤트 성공률 보너스 포함, 시드 난수로 굴림) 또는 `BindSureChoice(버튼, 결과id)`(항상 성공)로 연결한다. `ResultUI`에서 `result.id`와 `result.isSuccess`를 보고 `eventResultObj.Init(제목, 설명, 성공여부, resultList)`를 부른다. 짧은 예: `EventHeroRoom`.
5. 프리팹 `Prefab/UI/EventList/<id>_이름.prefab`을 만든다. 루트에 새 컴포넌트를 붙이고, **자식 이름은 정확히 `EventStart`, `EventProgress`, `EventSelect`, `EventResult`**여야 한다(`transform.Find`로 찾음). 기존 프리팹이나 `Templete/`을 복제하면 편하다.
6. Addressables 주소 **`Event/UI/<id>`**로 등록한다. 등록하지 않아도 빌드는 되고, 그 이벤트가 뽑힐 때만 NRE가 난다.

주의: 확률은 각 클래스에 숫자로 하드코딩되어 있다(CSV의 Chance는 안 쓰임). 결과 문구도 코드에 한국어로 들어 있다. 이벤트 16과 1000 이상 id는 자동 추가에서 빠지고, 1-1~1-4는 자동 추가를 하지 않는다. 601은 시작 보물 이벤트로 `NormalStageSystem`에서 직접 만든다.

## 5. 스테이지와 월드

스테이지 하나
1. 웨이브 스크립트 `Table/stage/World{N}/stage_{w}_{s}.txt`를 만들고 주소 `Stage/stage_{w}_{s}`로 등록한다. 문법: `type : battle|boss|reward|event`, `EID id-pos/...`, `form <id>`, `reward : n`, `case : id weight`, `trait : a/b`. 소문자로 바꾼 뒤 공백으로 나누므로 `type : x`처럼 공백을 지킨다. 마지막 웨이브를 case 없는 event로 두면 크래시한다.
2. `stage_info.csv`에 행을 추가한다(`stage_name`은 `w-s`). **`stage_eventlist`를 비우면 파싱 예외가 난다.** 하드 모드면 `hard_stage_info.csv`도.
3. `Table/StageData/stage_enemy_stat(_hard).csv`에 `world,stage,enemy_hp,enemy_attack` 행을 추가한다. 없으면 적 생성 때 NRE.
4. 해당 월드의 `world{N}_stage_max`를 올린다.

새 월드는 추가로 `world_data(_hard).csv`의 `world{N}_*` 열 7개, `StageWorldDataBase.worldCount`(지금 4), `StageBackgroundImage`의 월드 분기, `StageRewardPopup`의 월드 버튼, 로비 퀵월드 UI, `stage_pass_world{N}`이 필요하다.

주의
- 월드 1000은 어나더 월드(클리어 저장·첫 클리어 보상 없음, 1000-50 이하에서만 시작 보물 이벤트), 1100은 길드레이드다. 월드 번호로 분기하는 곳이 여러 군데다.
- 스테이지 랭킹 점수가 `(world - 1) * 100 + stage`라서 한 월드에 스테이지가 100개를 넘으면 안 된다.
- 씬 인덱스가 하드코딩되어 있다(로비 2, 스테이지 3).
- 새 스테이지 **모드**(StageType)를 만들 때는 아래 7장 체크리스트를 따른다.

## 6. 새 네모(유닛)

테이블(모두 행 추가)
- `Table/nemo_info.csv`: id, name, grade(0~3, 가챠 등급은 +1), image(아이콘 주소, 백팀 몸통 그림), hidden. 가챠 풀은 grade로 자동 구성된다 → **행을 넣는 순간 일반 뽑기·3성 선택권(26)·랜덤 3성 티켓(6)·확률표에 섞인다.** 출시 전에는 `hidden`을 1로 둔다(`NemoInfoDatabase.GetNemoByRarity`에서 빠짐, 도감·편성 등 다른 곳은 그대로). 출시할 때 0으로 바꾼다.
- `Table/nemo_stat_info.csv`: HP/공격 계수, 기본 공속·이동속도·사거리, 스킬 효과.
- `Table/Nemo/nemo_type.csv`: attackType(Melee/Range), roleType(Dealer/Tank/Support), race(1~10).
- `Table/Skill/skill_info.csv`: 쿨타임, 스킬 계수(`a/b/c` = 성급 단계별). **행이 없으면 KeyNotFound.**
- `Table/Nemo/nemo_skill.csv`: 스킬 이름과 설명.
- `Table/Nemo/nemo_ability_target.csv`: 잠재능력 슬롯.
- 선택: `Table/Nemo/star_record.csv`(도감 세트), `Table/NemoTower/Village/village_nemo_text.csv`(마을 대사), `Table/Gacha/gacha_info.csv`(픽업·로테이션).

코드
- `Assets/Script/Charater/<번호>_<이름>/`에 `Namo` 상속 클래스를 만든다. 템플릿은 `3_Magical/MagicNamo.cs`, 짧은 예는 `46_IceSpirit/IceSpiritNamo.cs`.
- `public override void Init()`에서 **`id = 새 id;`를 `base.Init()`보다 먼저** 넣는다(아니면 쿨타임·스킬 계수를 읽지 않음). 그다음 `SetImage(...)`, `if (Skill1()) updateOperate.Add(new SkillBase(...))`, 이동·탐색·평타(`NamoTargetMove`, `NamoFindEnemy`, `NamoNormalAttack`)를 등록한다.
- 스킬 계수는 `GetSkillFactorSkill1..3(index)`, 쿨타임은 skill_info에서 온다(`skill_info.csv`는 유닛 이름 행, 계수 `a/b/c`, 마지막 열이 id). 데미지 공식을 바꿔야 할 때만 `GetDamage`를 오버라이드한다.
- 자주 쓰는 부품: 버프 `BufList.cs`(받는 피해 증가 `DebufHitDamageUpBuf`, 회복 감소 `HealBlockBuf`, 피해 감소 `DefBuf`/`AddDef`, 공속 `AnimationSpeedBuf`, 이속 `DebufMoveSpeedBuf`, 같은 종류는 겹치지 않고 시간만 갱신), 주는 피해 가공 `AddDamageAttackerChain(IDamageAttackerChain)`, 소환물 여부 `Namo.IsSummoned`(환영술사 분신은 `CopyNamoCopy`), 적·아군 목록과 적 사망 알림 `Charater/Skill/NamoEnemyWatcher.cs`, 아레나 판정 `NormalStageSystem.STAGE_TYPE == RANKPVP/PVP`.

프리팹과 Addressables
- 기존 프리팹(예: `Prefab/Charater/Nemo/46_IceSpirit/Namo_IceSpirit.prefab`)을 복제한다. 비슷한 유닛 프리팹을 복사해 유닛 스크립트만 바꾸면 애니메이션을 그대로 쓸 수 있다(애니메이션 이벤트는 같은 이름의 메서드를 부르므로 새 스크립트에 같은 이름의 메서드를 둔다). 예: `Editor/NewUnits/NewUnitBuilder.cs`(신성검사→검투사, 치유사→보석술사, 필드 값 이름으로 옮기기·참조 교체·그림 가져오기 설정·주소 등록). 루트: Tag `Namo`, Layer 7, SpriteRenderer, Rigidbody2D, BoxCollider2D, 유닛 스크립트, Animator. **자식 순서 고정**: 0 `namo_hand`, 1 `namo_hand (1)`, 2 hpBar, 3 hpBarOutline, 4 Debuf.
- 애니메이터에 `Namo_Idle` 상태가 있어야 한다.
- 주소: 프리팹 `Nemo/<id>`, 아이콘(nemo_info.image 값), 스킬 아이콘 `Skill/<id>/0..2`, 마을 `Village/<id>`.

하드코딩 주의
- id는 1001부터 연속이라고 가정하는 곳이 있다(유닛 정보 이전/다음 버튼, `1001 + i`, 프로필 아이콘 `+1000`). 1000~2000 범위를 네모로 취급한다.
- 적으로 나올 때 스킬 사용 여부는 `StageEnemySkillUse`가 `id - 1000`으로 찾는데 [40]까지만 있다. 1041번 이후는 강해서 일부러 꺼 둔 것이고(decisions 22), 새 유닛도 기본값은 스킬 안 씀이다.

확인
- 플레이해서 콘솔에 KeyNotFound/"not found"가 없는지, 도감 개수, 덱 편성, 스테이지에서 스킬 쿨타임과 애니메이션을 본다.
- Golden Master 메뉴 2로 새 유닛 스탯이 덤프되는지 본다. 단 기준값에 없는 유닛이라 비교에서는 "추가"로 나오므로, 기존 유닛 값이 그대로인지만 확인하고 기준값을 새로 뜬다.

### 유닛 각성 추가 (기존 유닛 스킬 하나 강화, `docs/units/awakening.md`)

1. `Table/Nemo/nemo_awakening.csv`에 행 추가: `id, skill_index(0~2), piece_cost, star_cost, skill_name, description`. 설명은 ` / `로 끊으면 화면에서 줄바꿈되고, 쉼표는 쓰지 않는다.
2. 유닛 스크립트에서 `NemoAwakening.IsAwakened(this)`로 효과를 나눈다(예: `NamoDevil.Skill3Field`, `AwakenRage`). 아군만 true다. 각성 전 동작은 바꾸지 않는다(Golden Master 차이 0 확인).
3. 화면은 자동: 최대 등급이면 유닛 정보의 진급 버튼이 각성 버튼이 되고(`NemoGradeUpButton`), 각성하면 스킬 이름·설명이 바뀐다(`SkillRow`, `StageSkillTextButton`).
4. 측정: 밸런스 도구에서 후보 번호를 음수로 쓰면 각성 상태로 잰다(stageWave·arenaRanker·arena).

## 7. 새 스테이지 모드 (StageType)

모드는 `NormalStageSystem.STAGE_TYPE`(정적 변수)으로 구분한다. 전투 씬(`StageTest`)은 모든 모드가 같이 쓰고, 각 시스템이 `STAGE_TYPE`을 보고 자기 모드일 때만 동작한다. `STAGE_TYPE`은 스테이지 도중에도 바뀔 수 있다(이어하기는 `STAGE_CONTINUE`로 들어왔다가 `STAGE`로 바뀜). 그래서 `STAGE_RULE`(입장할 때 한 번 만듦)만 보고 판단하면 안 되는 곳이 있다.

고칠 곳 (2026-10-18 기준, 분기 87곳을 정리한 목록)
1. `StageType` enum(`Stage/Flow/NormalStageSystem.cs`)의 **맨 끝**에 추가한다.
2. 규칙: `Stage/Flow/UI/StageRule.cs`에 `IStageRule` 구현(웨이브 UI, 특성, 부활, 시드, 자동 전투, 이어하기, 유물 사용 여부)을 만들고 `NormalStageRuleFactory.CreateStageRule`에 case를 추가한다.
3. 스테이지 계열 판단: `NormalStageSystem.IsStage()`에 넣을지 정한다. 넣지 않으면 `AwakeInit`이 웨이브 데이터를 만들지 않고 `GetStageWorld()`/`GetStageLevel()`이 0을 돌려준다. 시작 보물 이벤트(601)를 띄울지는 `NormalStageSystem.Start()`의 조건을 본다.
4. 입장: 로비 UI에서 `STAGE_TYPE`, `STAGE_KEY`, `StageFlowController.SetStageKey(...)`를 정하고 씬 3을 Additive로 로드한다(예: `DisplayStageInformation.OnPlayStage`).
5. 데이터: 웨이브(`StageStepInfoDatabase.GetStageStep`), 적 스탯 DB(`StageEnemySpawner.SpawnEnemy`), 스테이지 정보 DB(`StageFlowData.stageInfoDatabase`). 어나더 스토리처럼 별도 유물·축복 풀이 필요하면 `ArtifactInfoDB`, `StageBlessingController.LoadBlessing`, `StageInfoDatabase`의 `ANOTHER_STAGE` 분기를 참고한다.
6. 배경: `StageBackgroundImage.GetThemeKey()`(배경·벽 주소)와 윗벽 분기. 주소 `StageBackground/키`, `Wall/키`, `RWall/키` 스프라이트를 등록한다.
7. 결과 처리(`Stage/Flow/StageFlowController.cs`): 모드 전용 보상·재화 소모는 `AddModeRewards`, 클리어 후 진행 저장은 `SaveClearProgress`, 첫 클리어 판단은 `IsFirstClear`, 실패 시 보상 키는 `OpenStageFail`.
8. 모드 전용 시스템: 탑(`TowerSystem`), 퀴즈(`QuizSystem`), 길드레이드(`GuildRade`), PVP(`PvpSystem`), 던전(`DailySystem`)처럼 `if (STAGE_TYPE != 내 모드) 끄기` 패턴으로 만든다. 전용 UI(`PvpTime`, `QuizHpBar`, `DailyTimer` 등)도 같은 패턴이다.
9. 로비로 돌아올 때 다시 열 팝업: `Stage/Flow/LobbyPrograssLoad.cs`.
10. 공용 UI에서 모드를 보는 곳: `StageWaveUI`(무한 모드 표시), `StagePlusStatUI`, `StageResultIcon`, `StagePause`(PVP 일시정지 금지).
11. 확인: 컴파일, `Tools > Golden Master > 5. 전체 자동 검증`(기존 일반 스테이지 수치·결과 처리가 그대로인지), 새 모드는 직접 입장해서 클리어·실패·로비 복귀까지 확인한다.

## 8. 기간 한정 이벤트 허브 (로비 왼쪽 버튼)

예: 차원 콜로세움(`Prefab/UI/Event/Colosseum/Popup Colosseum_Main.prefab`, `Script/Event/Colosseum/ColosseumMainPopup.cs`).

1. 기간: `Table/GameEvent/event_list.csv`(주소 `Table/OutGameEventData`)에 `id,startTime,endTime,note`를 추가한다. 서버 시간 기준이며 `OutGameEventSystem.IsEventActive(id)`로 판단한다.
2. 허브 프리팹: 직전 이벤트 허브를 `AssetDatabase.CopyAsset`으로 복사한다(Variant로 만들면 원본 수정이 따라온다). 원본 전용 스크립트(출석, 패스 진행도, 재화 `ItemCountText`, RedDot 경로)와 버튼의 `PushPopupPrefabButton(원본 팝업)` 연결을 떼고 새 스크립트 메서드로 다시 잇는다. 기존 허브: 노블 `ArtifactCollect/Popup ArtifactCollect_Main`, 네모랜드 `NemoLand/Popup NemoLand`(주소 `Popup/HalfEvent`), 네모 동산 `OneYearEvent/Popup OneYear`, 어나더 월드 `AnotherWorld/Popup AnotherWorld Main`.
3. 로비 버튼: `LobbyScene_Lobby_back_back`의 `Main Canvas/Safe Area/Left Side Bar`에서 기존 버튼(예: `NewStage`)을 복제한다. `LobbyEventActiveObject.eventId`(기간 밖이면 숨김, `leftTimeText`에 남은 시간), `LobbyStageActiveObject`(해금 스테이지), 버튼 onClick `PopupAgent.PushPopupPrefabButton(허브 프리팹)`, 아이콘·이름·RedDot 경로를 바꾼다.
4. 그림: 기존 이벤트 스프라이트(`Sprite/Interface/event_*`)를 조합한다. 늘려 쓰는 판넬은 9-slice(`spriteBorder`)를 넣되, 다른 화면이 쓰는 원본 스프라이트는 건드리지 말고 새 폴더에 복사해서 넣는다. 허브 글꼴은 `DNFBitBitv2 SDF`.
5. 하위 기능 재사용(차원 콜로세움에서 쓴 방법, `Script/Event/Colosseum/ColosseumEventSystem.cs`):
   - 점수 달성 보상 `SMEventRankScoreRewardSystem(id, ver)` — 표 주소는 `Table/sm_rank_reward<id>`로 고정. 화면 `EventStageRewardGroup.SetRewardSystem`.
   - 일일 퀘스트·미션 `SMEventQuestSystem(…, 표 주소, 저장 키, 리셋 키, 빨간 점)` — 새 미션 종류는 `MissionType` 끝에 숫자를 붙이고 `[Mission(...)]` 클래스를 만든 뒤 `EventBroadcaster.Broadcast(new MissionEvent(...))`. 화면 `SMEventQuestPopup.SetQuestSystem`(일일 보너스 칸 필드를 비우면 숨겨짐). 미션 id는 일일 101~, 미션 301~(같은 저장 사전).
   - 코인 상점은 `shop_item_data.csv`/`shop_item_element.csv`에 새 group_id 행을 넣고 노블 코인 상점 프리팹의 `coinShopPages[0].coinShopGroupId`만 바꾼다(주간 한도는 월요일 초기화).
   - 루비 패스는 `IRubyPassSystem` 구현 + `Pass.Factory.Create` + `PassPopup_Ruby.SetProduct`.
   - 랭킹 화면 `EventRankPopup.SetRankSystem`, 보상 안내 `SMEventRankRewardPopup.SetRewardBoxes`. 순위 상자는 `itemdata.csv` + `box_item.csv`(titleId로 칭호) + 서버 `items` 차트.
   - 주의: `PopupAgent.PushPopupPrefab`은 Instantiate 뒤에 주입하므로 `Awake`/`OnEnable`에서는 `[Inject]` 필드가 비어 있다. 초기화는 `[Inject]` 메서드에서.
   - 출석은 기존 시스템이 키를 하드코딩하고 기간 밖 날짜도 세서, 콜로세움은 '기간 중 날짜가 바뀌면 +1'로 따로 만들었다.
   - 허브 없이 패스 하나만 여는 이벤트는 검투사 패스(`Script/Event/GladiatorPass/`, `docs/events/gladiator_pass.md`)를 본다. 레벨 = 기간 중 접속일, 로비 버튼이 패스 판넬을 바로 띄운다.
   - 특정 유닛의 조각을 정확한 수로 주려면 `NemoPieceItem`(`Script/DB/Item/NemoPieceItem.cs`)에 '조각 아이템 id → 유닛 id'를 넣고 `itemdata.csv`·아이콘 주소 `Item/{id}`를 추가한다. 유닛 아이템(1000~1999)을 여러 개 주면 중복마다 등급별 고정 조각(`nemo_piece.csv`)만 들어간다.
6. 확인: 프리팹을 에디터 카메라로 렌더링해 기존 허브와 비교하고, fixture 모드 플레이에서 기간을 메모리로만 열고(`OutGameEventSystem.eventDataDictionary`) 허브를 띄워 버튼을 눌러 본다.
7. 출시 전 이벤트를 에디터에서 직접 플레이하려면 `DevPreview.PreviewEventIds`(`Script/Debug/DevPreview.cs`)에 이벤트 id를 넣고 `Tools > Dev > 미리보기 모드`를 켠다. 표(event_list.csv)는 그대로 두고 에디터에서만 기간이 어제부터 3주로 열린다(fixture 모드에서는 꺼짐). 신규 유닛·각성 테스트 지급도 `Tools > Dev`에 있다(플레이 중, 실제 계정에 저장됨).
