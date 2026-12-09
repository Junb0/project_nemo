# DB 목록

`Tools > Docs > DB 목록 갱신`이 코드에서 자동으로 만든 문서다. 직접 고치지 말고 다시 생성한다.
마지막 생성: 2026-12-09. DB 105개.

- 모든 DB는 `DatabaseCenter.Get<T>()`로 꺼낸다. `DatabaseLoader`가 로그인 후 리플렉션으로 전부 만들고 `[DatabaseDependency]` 순서를 지킨다.
- **정적 테이블**: CSV/TXT(Addressables 주소)를 생성자에서 읽는다. **유저 데이터**(`WritableDatabase`): 등록될 때 `Load()`가 세이브의 자기 키를 읽는다.
- 세이브 키는 코드의 문자열 그대로 JSON 최상위 키다. 키 이름과 필드 이름을 바꾸지 않는다.
- 서버 호출 "예"는 소스에 뒤끝 호출(`Backend.`/`SendQueue.`)이 있다는 뜻이다. 생성자나 Load에서 부르면 플레이 없이는 만들 수 없다.
- 사용 횟수는 `Get<이름>()` 문자열을 센 값이다. 0이어도 팩토리·`GetAll()`로 쓰일 수 있으니 지우기 전에 이름 참조와 생성자 부작용을 확인한다(예: `LoginTimeDatabase`는 생성될 때 세이브의 `LoginTime`을 갱신해서 남겨 둠).
- 테이블 주소와 세이브 키는 소스의 문자열 리터럴(과 같은 파일의 const)만 찾는다. 변수로 넘기는 주소(예: `TableManager`, `stageInfoDatabase` 팩토리)는 비어 보일 수 있다.

| DB | 종류 | 소스 (`Assets/Script/` 기준) | 테이블 주소 | 세이브 키 | 의존 | 서버 호출 | 사용 |
|---|---|---|---|---|---|---|---|
| `AdsDB` | 정적 테이블 | `DB/Ads/AdsDB.cs` |  |  |  |  | 4 |
| `AnotherEnemyStatDatabase` | 정적 테이블 | `DB/Stage/StageEnemyStatInfoDataBase.cs` |  |  |  |  | 1 |
| `AnotherStageDBFactory` | 정적 테이블 | `DB/AnotherStory/AnotherStageDBFactory.cs` |  |  | AnotherStoryThemaInfoDatabase |  | 6 |
| `AnotherStageInfoDatabaseFactory` | 정적 테이블 | `DB/AnotherStory/AnotherStageInfoDatabaseFactory.cs` |  |  | AnotherStoryThemaInfoDatabase |  | 4 |
| `AnotherStoryStageDB` | 유저 데이터(자동 로드 안 함) | `DB/AnotherStory/AnotherStoryStageDB.cs` |  | `(saveKey)` | StageInfoDatabase |  | 0 |
| `AnotherStoryStageInfoDatabase` | 정적 테이블(자동 로드 안 함) | `DB/AnotherStory/AnotherStoryStageInfoDatabase.cs` |  |  | DailyDungeonInfoDB, TowerInfoDataBase |  | 0 |
| `AnotherStoryThemaInfoDatabase` | 정적 테이블 | `DB/AnotherStory/AnotherStoryThemaInfoDatabase.cs` |  |  |  |  | 5 |
| `ArtifactCollectionDB` | 정적 테이블 | `DB/Artifact/ArtifactCollectionDB.cs` |  | `ArtifactCollection`, `ArtifactGacha` | ArtifactInfoDB, ArtifactCollectionInfoDatabase |  | 7 |
| `ArtifactCollectionInfoDatabase` | 정적 테이블 | `DB/Artifact/ArtifactCollectionInfoDatabase.cs` | `Table/artifact_level`, `Table/artifact_grade`, `Table/artifact_gacha` |  | ArtifactInfoDB |  | 5 |
| `ArtifactInfoDB` | 정적 테이블 | `DB/Stage/Artifact/ArtifactInfoDB.cs` | `Artifact/stage_artifact` |  |  |  | 106 |
| `ArtifactInfoDatabase` | 정적 테이블 | `DB/Artifact/ArtifactInfoDatabase.cs` |  |  |  |  | 1 |
| `BlessingInfoDB` | 정적 테이블 | `DB/Stage/Artifact/BlessingInfoDB.cs` | `Artifact/stage_blessing` |  |  |  | 9 |
| `BoxItemInfoDatabase` | 정적 테이블 | `DB/Item/BoxItemInfoDatabase.cs` |  |  |  |  | 3 |
| `DailyDungeonDB` | 유저 데이터 | `DB/DailyDungeon/DailyDungeonDB.cs` |  | `DailyDungeonDB` | StageInfoDatabase |  | 20 |
| `DailyDungeonInfoDB` | 정적 테이블 | `DB/DailyDungeon/DailyDungeonInfoDB.cs` | `Table/Daily_info1`, `Table/Daily_info2`, `Table/Daily_info3` |  |  |  | 5 |
| `DailyShopDB` | 정적 테이블 | `DB/Shop/DailyShopDB.cs` |  | `DailyShopDB` | DailyShopInfoDatabase |  | 6 |
| `DailyShopInfoDatabase` | 정적 테이블 | `DB/Shop/DailyShopInfoDatabase.cs` |  |  |  |  | 6 |
| `DiaDB` | 유저 데이터 | `DB/Goods/DiaDB.cs` |  |  |  |  | 1 |
| `DockInfoDatabase` | 정적 테이블 | `DB/Dock/DockInfoDatabase.cs` | `Table/dock_info` |  |  |  | 1 |
| `EquipAddOptionDB` | 정적 테이블 | `DB/Equipment/EquipAddOptionDB.cs` |  |  | UserEquipmentDB, EquipmentInfoDatabase, EquipAddOptionInfoDatabase |  | 2 |
| `EquipAddOptionInfoDatabase` | 정적 테이블 | `DB/Equipment/EquipAddOptionInfoDatabase.cs` |  |  |  |  | 5 |
| `EquipmentInfoDatabase` | 정적 테이블 | `DB/Equipment/EquipmentInfoDatabase.cs` | `Table/equipment_level`, `Table/equipment_info`, `Table/equip_grade` |  |  |  | 61 |
| `EquipmentSmeltingInfoDatabse` | 정적 테이블 | `DB/Equipment/EquipmentSmeltingInfoDatabse.cs` |  |  | UserEquipmentDB |  | 13 |
| `GachaRatioInfoDatabase` | 정적 테이블 | `DB/Gacha/GachaRatioInfoDatabase.cs` | `Table/gacha_info` |  |  |  | 6 |
| `GardenDatabase` | 정적 테이블 | `DB/NemoTower/Garden/GardenDatabase.cs` |  | `GardenDatabase` | GardenInfoDatabase, OutGameValueDatabase, ItemsDB |  | 14 |
| `GardenGachaDatabase` | 정적 테이블 | `DB/NemoTower/Garden/GardenGachaDatabase.cs` |  |  | GardenGachaInfoDatabase |  | 5 |
| `GardenGachaInfoDatabase` | 정적 테이블 | `DB/NemoTower/Garden/GardenGachaInfoDatabase.cs` |  |  |  |  | 1 |
| `GardenInfoDatabase` | 정적 테이블 | `DB/NemoTower/Garden/GardenInfoDatabase.cs` |  |  |  |  | 14 |
| `GoldDB` | 유저 데이터 | `DB/Goods/GoldDB.cs` |  |  |  |  | 4 |
| `GraphicSystemDB` | 유저 데이터 | `DB/Graphic/GraphicSystemDB.cs` |  |  |  |  | 3 |
| `GuildDB` | 유저 데이터 | `DB/Guild/GuildDB.cs` |  | `GuildDB` |  |  | 30 |
| `GuildRadeDB` | 정적 테이블 | `DB/Guild/GuildRadeDB.cs` |  |  | GuildDB |  | 2 |
| `HardEnemyStatDatabase` | 정적 테이블 | `DB/Stage/StageEnemyStatInfoDataBase.cs` |  |  |  |  | 1 |
| `HardStageDB` | 유저 데이터 | `DB/Stage/HardStageDB.cs` |  | `(saveKey)` | StageInfoDatabase |  | 13 |
| `HardStageInfoDatabase` | 정적 테이블 | `DB/HardStageInfoDatabase.cs` |  |  | DailyDungeonInfoDB, TowerInfoDataBase |  | 8 |
| `ItemInfoDatabase` | 정적 테이블 | `DB/Item/ItemInfoDatabase.cs` | `Table/item_info` |  |  |  | 12 |
| `ItemsDB` | 유저 데이터 | `DB/Item/ItemsDB.cs` |  | `ItemsDB` | ItemInfoDatabase |  | 279 |
| `KeywordInfoDB` | 정적 테이블 | `DB/Stage/Keyword/KeywordInfoDB.cs` | `Keyword/stage_keyword` |  |  |  | 5 |
| `LabTreeDB` | 유저 데이터 | `DB/Lab/LabTreeDB.cs` |  | `LabTreeDB` | LabTreeInfoDatabase, OutGameValueInfoDatabase |  | 8 |
| `LabTreeInfoDatabase` | 정적 테이블 | `DB/Lab/LabTreeInfoDatabase.cs` | `Table/lab_tree_info` |  |  |  | 8 |
| `LabTreePointDB` | 유저 데이터 | `DB/Goods/LabTreePointDB.cs` |  |  |  |  | 3 |
| `LoginTimeDatabase` | 유저 데이터 | `DB/LoginTime/LoginTimeDatabase.cs` |  | `LoginTime` | ItemsDB, PlayerLevelDB, PlayerLevelInfoDatabase, StaminaTimeDatabase |  | 0 |
| `MainProgressDB` | 정적 테이블 | `DB/MainProgress/MainProgressDB.cs` |  |  | MainQuestDB |  | 2 |
| `MainQuestDB` | 정적 테이블 | `DB/MainQuest/MainQuestDB.cs` |  | `MainQuestDB` | MainQuestInfoDatabase, ItemsDB, StageDB, UserEquipmentDB, GardenDatabase, UserNemoDB, UserDeckDB |  | 4 |
| `MainQuestInfoDatabase` | 정적 테이블 | `DB/MainQuest/MainQuestInfoDatabase.cs` | `Table/main_quest` |  |  |  | 5 |
| `ManaShopInfoDatabase` | 정적 테이블 | `DB/Artifact/ManaShopInfoDatabase.cs` |  |  |  |  | 1 |
| `NemoAbilityDatabase` | 정적 테이블 | `DB/Nemo/NemoAbilityDatabase.cs` |  | `NemoAbility` | UserNemoDB, NemoAbilityInfoDatabase |  | 11 |
| `NemoAbilityInfoDatabase` | 정적 테이블 | `DB/Nemo/NemoAbilityInfoDatabase.cs` |  |  |  |  | 2 |
| `NemoCollectDB` | 정적 테이블 | `DB/Nemo/NemoCollectDB.cs` |  | `NCollectDB` | UserNemoDB, OutGameValueDatabase, NemoCollectInfoDatabase |  | 10 |
| `NemoCollectInfoDatabase` | 정적 테이블 | `DB/Nemo/NemoCollectInfoDatabase.cs` |  |  |  |  | 6 |
| `NemoInfoDatabase` | 정적 테이블 | `DB/Nemo/NemoInfoDatabase.cs` | `Table/grade_ratio_info`, `Table/level_ratio_info` |  |  |  | 85 |
| `NemoLevelSuccessionDB` | 유저 데이터 | `DB/Nemo/NemoLevelSuccessionDB.cs` |  | `SuccecsionData` |  |  | 18 |
| `NemoNameDatabase` | 정적 테이블 | `DB/Nemo/NemoNameDatabase.cs` |  |  |  |  | 1 |
| `NemoPieceInfoDatabase` | 정적 테이블 | `DB/Nemo/NemoPieceInfoDatabase.cs` | `Table/nemo_piece` |  |  |  | 3 |
| `NemoTypeInfoDatabase` | 정적 테이블 | `DB/Nemo/NemoTypeInfoDatabase.cs` |  |  |  |  | 18 |
| `NewPvpDB` | 유저 데이터 | `DB/NewPvp/NewPvpDB.cs` |  | `NewPvpDB` | PvpTierDatabase |  | 17 |
| `NormalEnemyStatDatabase` | 정적 테이블 | `DB/Stage/StageEnemyStatInfoDataBase.cs` |  |  |  |  | 1 |
| `OptionDatabase` | 유저 데이터 | `DB/Option/OptionDatabase.cs` |  |  |  |  | 3 |
| `OutGameValueDatabase` | 정적 테이블 | `DB/OutGameValue/OutGameValueDatabase.cs` |  |  |  |  | 41 |
| `OutGameValueInfoDatabase` | 정적 테이블 | `DB/OutGameValue/OutGameValueInfoDatabase.cs` | `Table/OutGameValueInfo` |  |  |  | 14 |
| `PlayerFriendDB` | 유저 데이터 | `DB/Friend/PlayerFriendDB.cs` |  |  |  |  | 20 |
| `PlayerIconDB` | 유저 데이터 | `DB/Player/PlayerIconDB.cs` |  | `PlayerIconDB` |  |  | 8 |
| `PlayerLevelDB` | 유저 데이터 | `DB/Player/PlayerLevelDB.cs` |  | `PlayerLevelDB` |  |  | 23 |
| `PlayerLevelInfoDatabase` | 정적 테이블 | `DB/Player/PlayerLevelInfoDatabase.cs` | `Table/player_level_info` |  |  |  | 18 |
| `PlayerTitleDB` | 유저 데이터 | `DB/Player/PlayerTitleDB.cs` |  | `PlayerTitleDB` | PlayerTitleInfoDatabase |  | 13 |
| `PlayerTitleInfoDatabase` | 정적 테이블 | `DB/Player/PlayerTitleInfoDatabase.cs` | `Table/player_title_info` |  |  |  | 1 |
| `PostDB` | 유저 데이터 | `DB/Post/PostDB.cs` |  |  |  |  | 2 |
| `PresetDatabase` | 정적 테이블 | `DB/Preset/PresetDatabase.cs` |  | `PresetDatabase` |  |  | 8 |
| `PvpTierDatabase` | 정적 테이블 | `DB/NewPvp/PvpTierDatabase.cs` |  |  |  |  | 9 |
| `QuestDB` | 유저 데이터 | `DB/Quest/QuestDB.cs` |  | `QuestDB` | QuestInfoDatabase |  | 1 |
| `QuestInfoDatabase` | 정적 테이블 | `DB/Quest/QuestInfoDatabase.cs` | `Table/quest_info` |  |  |  | 7 |
| `RankDB` | 정적 테이블 | `DB/Rank/RankDB.cs` |  |  |  | 예 | 13 |
| `SeasonPassDB` | 유저 데이터 | `DB/SeasonPass/SeasonPassDB.cs` |  |  |  |  | 5 |
| `SeasonPassInfoDatabase` | 정적 테이블 | `DB/SeasonPass/SeasonPassInfoDatabase.cs` | `Table/season_pass_info`, `Table/pass_info_` |  |  |  | 1 |
| `SeasonPassMissionDB` | 유저 데이터 | `DB/SeasonPass/SeasonPassMissionDB.cs` |  | `SeasonPassMissionDB` | SeasonPassMissionInfoDatabase |  | 4 |
| `SeasonPassMissionInfoDatabase` | 정적 테이블 | `DB/SeasonPass/SeasonPassMissionInfoDatabase.cs` | `Table/season_mission_` |  |  |  | 3 |
| `SkillInfoDatabase` | 정적 테이블 | `DB/Skill/SkillInfoDatabase.cs` | `Table/skill_info` |  |  |  | 5 |
| `StageAnotherWorldDataBase` | 정적 테이블 | `DB/Stage/StageAnotherWorldDataBase.cs` | `Stage/StageAnotherWorldDataBase` |  |  |  | 4 |
| `StageDB` | 유저 데이터 | `DB/Stage/StageDB.cs` |  | `(saveKey)` | StageInfoDatabase |  | 74 |
| `StageEventInfoDatabase` | 정적 테이블 | `DB/Stage/StageEventInfoDatabase.cs` | `Table/stage_event` |  |  |  | 5 |
| `StageFlowInfoDatabase` | 정적 테이블 | `DB/Stage/StageFlowInfoDatabase.cs` | `Table/enemy_preset`, `Table/stage_position_preset` |  |  |  | 1 |
| `StageInfoDatabase` | 정적 테이블 | `DB/StageInfoDatabase.cs` |  |  | DailyDungeonInfoDB, TowerInfoDataBase |  | 35 |
| `StagePatternInfoDatabase` | 정적 테이블 | `DB/Stage/StagePatternInfoDatabase.cs` |  |  |  |  | 1 |
| `StageProgressDB` | 정적 테이블 | `DB/Stage/StageProgressDB.cs` |  | `StagePrograssDB`, `StageWorldId`, `NemoIds`, `TraitIds`, `SpecialStat` |  |  | 6 |
| `StageRewardDB` | 정적 테이블 | `DB/Stage/StageReward/StageRewardDB.cs` |  |  |  |  | 1 |
| `StageStepInfoDatabase` | 정적 테이블 | `DB/Stage/StageStepInfoDatabase.cs` |  |  | StagePatternInfoDatabase |  | 1 |
| `StageWorldDataBase` | 정적 테이블 | `DB/Stage/StageWorldDataBase.cs` | `Stage/StageWorldDataBase`, `Stage/StageWorldDataBase/Hard` |  |  |  | 9 |
| `StaminaTimeDatabase` | 유저 데이터 | `DB/LoginTime/StaminaTimeDatabase.cs` |  |  | ItemsDB, PlayerLevelDB, PlayerLevelInfoDatabase |  | 1 |
| `SteamCampaignDB` | 정적 테이블 | `DB/Steam/SteamCampaignDB.cs` |  | `SteamCampaign` |  |  | 1 |
| `SteamMetaDB` | 정적 테이블 | `Single/SteamMeta.cs` |  | `SteamMeta` |  |  | 1 |
| `TowerDB` | 정적 테이블 | `DB/Tower/TowerDB.cs` |  | `TowerDB` |  |  | 7 |
| `TowerInfoDataBase` | 정적 테이블 | `DB/Tower/TowerInfoDataBase.cs` | `Stage/StageTowerInfoDatabase` |  |  |  | 10 |
| `TraitInfoDB` | 정적 테이블 | `DB/Stage/Artifact/TraitInfoDB.cs` | `Artifact/stage_trait` |  |  |  | 11 |
| `TraningTicketDB` | 유저 데이터 | `DB/Goods/TraningTicketDB.cs` |  |  |  |  | 1 |
| `TreasureDB` | 정적 테이블 | `DB/Treasure/TreasureDB.cs` |  | `TreasureDB` | TreasureInfoDatabase, ItemsDB, OutGameValueDatabase |  | 14 |
| `TreasureInfoDatabase` | 정적 테이블 | `DB/Treasure/TreasureInfoDatabase.cs` |  |  |  |  | 15 |
| `TutorialDB` | 유저 데이터 | `DB/Tutorial/TutorialDB.cs` |  | `TutorialDB` |  |  | 44 |
| `UnboxingDatabase` | 정적 테이블 | `DB/NemoTower/Unboxing/UnboxingDatabase.cs` |  | `Unboxing` | OutGameValueDatabase |  | 4 |
| `UserDataDB` | 정적 테이블 | `DB/OpenUserData/UserDataDB.cs` |  |  | PlayerLevelDB, GuildDB, StageDB, RankDB, UserDeckDB, UserNemoDB, DailyDungeonDB, PlayerIconDB |  | 20 |
| `UserDeckDB` | 유저 데이터 | `DB/Deck/UserDeckDB.cs` |  | `UserDeckDB` |  |  | 71 |
| `UserEquipmentDB` | 유저 데이터 | `DB/Equipment/UserEquipmentDB.cs` |  | `Equipment` | EquipmentInfoDatabase, ItemsDB |  | 61 |
| `UserNemoDB` | 유저 데이터 | `DB/Nemo/UserNemoDB.cs` |  | `UserNemoDB` | NemoInfoDatabase, ItemsDB |  | 108 |
| `VillageDB` | 정적 테이블 | `NemoTower/Village/VillageDB.cs` |  | `VillageDB` | VillageInfoDatabase, OutGameValueDatabase |  | 17 |
| `VillageInfoDatabase` | 정적 테이블 | `NemoTower/Village/VillageInfoDatabase.cs` |  |  |  |  | 13 |
| `VillageNemoInfoDatabase` | 정적 테이블 | `NemoTower/Village/Nemo/VillageNemoInfoDatabase.cs` |  |  |  |  | 2 |
