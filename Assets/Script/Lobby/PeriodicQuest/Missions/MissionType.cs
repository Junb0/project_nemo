
public enum MissionType
{
    Login = 0,
    Energy_spent  = 1,
    Enemy_kill = 2,
    Boss_kill = 3,
    Hero_summon​ = 4,
    Nemo_gacha = 5,
    Hero_level_up​ = 6,
    Shop_daily_purchase = 7,
    Ad_count​ = 8,
    Iap_count​​ = 9,
    Dia_spent​ = 10,
    Epic_summon​ = 11,
    Gold_dungeon_count​ = 12,
    Scroll_dungeon_count​ = 13,
    Main_stage_clear_var = 14,
    Training_basic = 15,
    Common_hero_recruit = 16,
    Legendary_hero_recruit = 17,
    Legendary_hero_count_level_var = 18,
    Spirit_recruit = 23,
    Spirit_count_level_var = 24,


    //new
    Stage_clear = 30,
    Daily_dungenon_clear = 31,

    Equipment_gacha = 32,
    Stage_artifact_get = 33,
    Equipment_Level_up = 34,
    Stage_factory_claim = 35,
    Get_item = 36,
    Get_equipment = 38,
    Have_level_nemo = 40, // n렙 이상 네모 보유 여부
    Have_equipment_grade = 41,
    Have_nemo_level_over_count = 42, // n렙 이상 네모 보유 개수
    Use_item = 43,
    Deckpower = 44,
    Slime_dungeon_last_clear = 45,
    Legend_artifact_full_one_nemo = 46,
    Relics_artifact_full_one_nemo = 47,
    Attribute_3_max_level = 48,
    Garden_plant_leveling = 49,
    Fight_dungeon_last_clear = 50,
    Devil_dungeon_last_clear = 51,
    Stage_Last_Clear = 52,
    Login_Event = 53,
    Have_equipment_level = 54,
    Treasure_gacha = 55,
    Arena_win_count = 56,
    Achievements_Clear = 57,
    Have_nemo_grade_over_count = 58, // n성 이상 네모 보유 개수
    Have_star_record_option_count = 59,
    Arena_reach_tier = 60,
    Ancient_tower_floor_clear = 61,
    Player_level_achieve = 62,
    Treasure_type_own = 63,
    Hardmode_stage_last_clear = 64,
    Arena_play_count = 65,
    Another_story_last_clear = 66,
    Artifact_collect = 70,

    Clear_event_stage = 101,
    Event_stage_score = 102,

    // 차원 콜로세움(Script/Lobby/Missions/Mission_Colosseum.cs). 숫자로 저장되니 순서·값을 바꾸지 않는다.
    Colosseum_play = 103,          // 판 수 누적
    Colosseum_kills_one_run = 104, // 한 판 최다 격파 수
    Colosseum_lap = 105,           // 도달한 바퀴(1부터)
    Colosseum_visit = 106,         // 허브 방문
    Colosseum_play_days = 107      // 플레이한 날 수 누적
}