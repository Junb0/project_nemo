using UnityEngine;

/// <summary>
/// 차원 콜로세움(보스 러시) 규칙 값. 기획은 docs/events/boss_rush.md.
/// 스테이지 키 "1200-1"로 들어가면 StageBattleWaveSystem이 StageColosseumScoreSystem을 켠다.
/// 수치(체력·공격·점수)는 밸런스 도구로 조정한다.
/// </summary>
public static class ColosseumConfig
{
    public const int WORLD = 1200;
    public const int STAGE = 1;
    public const string STAGE_KEY = "1200-1";

    /// <summary>이벤트 기간 id(Table/GameEvent/event_list.csv). 로비 버튼과 입장 가능 여부를 이 기간으로 정한다.</summary>
    public const int EVENT_ID = 18;

    /// <summary>한 판 제한 시간(초).</summary>
    public const float TIME_LIMIT = 120f;

    /// <summary>보스 등장 순서(원정대가 지나온 순서). 15마리를 다 잡으면 다음 바퀴.</summary>
    public static readonly int[] BossOrder =
    {
        2001, 2002, 2004, 2005,         // 킹슬라임, 듀얼스워드, 데빌검사, 타락천사
        2003, 2006, 2007, 2008,         // 터미네이터, 폭파범, 마법소녀, 코스믹드래곤
        2010, 2011, 2012,               // 매, 아누비스, 미라
        2013, 2014,                     // 얼음기사, 얼음공주
        2009, 2015,                     // 차원매지션, 스페이스 위저드
    };

    // 기준: 1바퀴 15마리는 3-100 클리어 수준이면 2분 안에 전부 격파(격파마다 고정 보상). 2바퀴부터는 최상위 경쟁.
    // 체력: 첫 보스 BASE_HP, 보스마다 HP_GROWTH배, 바퀴마다 LAP_HP_GROWTH배.
    public const float BASE_HP = 100000f;
    public const float HP_GROWTH = 1.30f;
    public const float LAP_HP_GROWTH = 3f;

    // 공격력: 첫 보스 BASE_ATTACK, 보스마다 ATTACK_GROWTH배, 바퀴마다 LAP_ATTACK_GROWTH배.
    // 앞쪽 보스는 약하고 뒤쪽 보스·2바퀴부터 위협적이라, 최상위 경쟁에서는 생존(탱커·힐러)도 점수에 영향을 준다.
    public const float BASE_ATTACK = 10000f;
    public const float ATTACK_GROWTH = 1.21f;
    public const float LAP_ATTACK_GROWTH = 4f;

    /// <summary>보스 스킬을 켜는 바퀴(0부터). 1바퀴는 고정 보상 구간이라 운에 따른 차이를 없애려고 스킬을 끈다.</summary>
    public const int SKILL_FROM_LAP = 1;

    // 점수: 바퀴 안 k번째(1부터) 보스 = POINT_UNIT × k × (바퀴 번호). 일부만 깎으면 깎은 비율만큼.
    public const int POINT_UNIT = 1000;

    // 뒤끝 랭킹(docs/BACKEND.md A장, 기획 boss_rush.md 보상 2장): 주간 랭킹 3회 + 최종 랭킹 1회.
    // 기존 기간 이벤트처럼 공용 테이블 SummerEventStage에 기간 지정 리더보드를 따로 만든다(콘솔 작업은 사용자).
    // 주간은 score 컬럼, 최종은 다른 컬럼(같은 컬럼이면 낮은 주간 기록이 최종 점수를 덮는다).
    // UUID가 비어 있는 리더보드는 등록을 건너뛴다.
    public const string RANK_TABLE = "SummerEventStage";
    public const string WEEKLY_RANK_COLUMN = "score";
    public const string FINAL_RANK_COLUMN = "colosseum_best";
    public const int WEEK_COUNT = 3;
    /// <summary>1주차·2주차·3주차 리더보드 UUID. 주차는 이벤트 시작(event_list.csv EVENT_ID)부터 7일 단위.</summary>
    public static readonly string[] WEEKLY_LEADERBOARD_KEYS = { "", "", "" };
    public const string FINAL_LEADERBOARD_KEY = "";
    /// <summary>SMEventStageRankSystem 로컬 점수 세이브 키("SMScore_버전_테이블")의 버전. 다른 이벤트와 겹치지 않게 1200번대를 쓴다(주간 1201~1203, 최종 1210).</summary>
    public const int RANK_SAVE_VERSION_WEEK = 1200;
    public const int RANK_SAVE_VERSION_FINAL = 1210;

    /// <summary>바퀴(0부터)와 바퀴 안 순번(0부터)으로 보스 체력.</summary>
    public static float BossHp(int lap, int index)
    {
        return BASE_HP * Mathf.Pow(HP_GROWTH, index) * Mathf.Pow(LAP_HP_GROWTH, lap);
    }

    public static float BossAttack(int lap, int index)
    {
        return BASE_ATTACK * Mathf.Pow(ATTACK_GROWTH, index) * Mathf.Pow(LAP_ATTACK_GROWTH, lap);
    }

    /// <summary>보스 하나를 다 잡았을 때 점수.</summary>
    public static int BossPoints(int lap, int index)
    {
        return POINT_UNIT * (index + 1) * (lap + 1);
    }
}
