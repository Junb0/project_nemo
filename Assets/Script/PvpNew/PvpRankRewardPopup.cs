using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Linq;
using System.Collections;

public class PvpRankRewardPopup : MonoBehaviour
{
    [SerializeField] private SMEventRankRewardElement prefab;
    private List<SMEventRankRewardElement> elements = new List<SMEventRankRewardElement>();


    [SerializeField] private Transform content;
    [Inject] private PvpRankSystem pvpRankSystem;
    [Inject] private DiContainer diContainer;


    public void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            SMEventRankRewardElement element = Instantiate(prefab, content);
            element.gameObject.SetActive(true);
            elements.Add(element);
        }

        elements[0].Init("1위", GetRankReward(1), GetRewardTitle(1));
        elements[1].Init("2위", GetRankReward(2), GetRewardTitle(2));
        elements[2].Init("3위", GetRankReward(3), GetRewardTitle(3));
        elements[3].Init("4\n~10위", GetRankReward(4), GetRewardTitle(4));
        elements[4].Init("11\n~30위", GetRankReward(5), GetRewardTitle(5));
        elements[5].Init("31\n~50위", GetRankReward(6), GetRewardTitle(6));
        elements[6].Init("51\n~100위", GetRankReward(7), GetRewardTitle(7));
        elements[7].Init("101\n~200위", GetRankReward(8), GetRewardTitle(8));
        elements[8].Init("201\n~500위", GetRankReward(9), GetRewardTitle(9));
        elements[9].Init("참가보상", GetRankReward(10), GetRewardTitle(10));
    }

    public static int GetIndex(int rank)
    {
        if (rank == 1)
            return 1; // 1위
        else if (rank == 2)
            return 2; // 2위
        else if (rank == 3)
            return 3; // 3위
        else if (rank >= 4 && rank <= 10)
            return 4; // 4~10위
        else if (rank >= 11 && rank <= 30)
            return 5; // 11~30위
        else if (rank >= 31 && rank <= 50)
            return 6; // 31~50위
        else if (rank >= 51 && rank <= 100)
            return 7; // 51~100위
        else if (rank >= 101 && rank <= 200)
            return 8; // 101~200위
        else if (rank >= 201 && rank <= 500)
            return 9; // 201~500위
        else
            return 10; // 참가보상
    }

    private static readonly System.DateTime SeasonlessTitleStartDate = new System.DateTime(2026, 9, 1);

    public static int GetRewardTitle(int index)
    {
        if (Clock.Now >= SeasonlessTitleStartDate)
        {
            switch (index)
            {
                case 1:
                    return 307; // 1위 칭호
                case 2:
                    return 308; // 2위 칭호
                case 3:
                    return 309; // 3위 칭호
                case 4:
                    return 310; // 4~10위 칭호
                case 5:
                    return 311; // 11~30위 칭호
                case 6:
                    return 312; // 31~50위 칭호
                case 7:
                    return 313; // 51~100위 칭호
                case 8:
                    return 314; // 101~200위 칭호
                case 9:
                    return 315; // 201~500위 칭호
                default:
                    return 0; // 500위 이하 칭호
            }
        }

        int month = Clock.Now.Month;

        int offset = 0;
        if(month == 12)
            offset = 0;
        else if(month == 1)
            offset = 1;
        else if(month == 2)
            offset = 2;
        else if(month == 3)
            offset = 3;
        else if(month == 4)
            offset = 4;
        else if(month == 5)
            offset = 5;
        else if(month == 6)
            offset = 6;
        else if(month == 7)
            offset = 7;
        else if(month == 8)
            offset = 8;
        else if(month == 9)
            offset = 9;
        else if(month == 10)
            offset = 10;
        else if(month == 11)
            offset = 11;

        offset *= 9;
        switch(index)
        {
            case 1:
                return 226 + offset; // 1위 칭호
            case 2:
                return 227 + offset; // 2위 칭호
            case 3:
                return 228 + offset; // 3위 칭호
            case 4:
                return 229 + offset; // 4~10위 칭호
            case 5:
                return 230 + offset; // 11~30위 칭호
            case 6:
                return 231 + offset; // 31~50위 칭호
            case 7:
                return 232 + offset; // 51~100위 칭호
            case 8:
                return 233 + offset; // 101~200위 칭호
            case 9:
                return 234 + offset; // 201~500위 칭호
            default:
                return 0; // 500위 이하 칭호
        }
    }

    public static List<ItemArgs> GetRankReward(int index)
    {
        switch(index)
        {
            case 1:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 10000), // 다이아
                    new ItemArgs(30, 600),    // 강화석
                    new ItemArgs(34, 500),     // 혼돈의 수정
                };
            case 2:
                return new List<ItemArgs>
            {
                    new ItemArgs(12, 7500),  // 다이아
                    new ItemArgs(30, 450),    // 강화석
                    new ItemArgs(34, 400),     // 혼돈의 수정
                };
            case 3:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 6000),  // 다이아
                    new ItemArgs(30, 350),    // 강화석
                    new ItemArgs(34, 300),     // 혼돈의 수정
                };
            case 4:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 4000),  // 다이아
                    new ItemArgs(30, 300),    // 강화석
                    new ItemArgs(34, 250),     // 혼돈의 수정
                };
            case 5:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 3500),  // 다이아
                    new ItemArgs(30, 250),    // 강화석
                    new ItemArgs(34, 200),     // 혼돈의 수정
                };
            case 6:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 3000),  // 다이아
                    new ItemArgs(30, 200),    // 강화석
                    new ItemArgs(34, 150),     // 혼돈의 수정
                };
            case 7:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 2500),  // 다이아
                    new ItemArgs(30, 180),    // 강화석
                    new ItemArgs(34, 120),     // 혼돈의 수정
                };
            case 8:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 2000),  // 다이아
                    new ItemArgs(30, 150),    // 강화석
                    new ItemArgs(34, 100),     // 혼돈의 수정
                };
            case 9:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 1500),  // 다이아
                    new ItemArgs(30, 100),    // 강화석
                    new ItemArgs(34, 50),      // 혼돈의 수정
                };
            case 10:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 500),  // 다이아
                };
            default:
                return new List<ItemArgs>
                {
                };
        }
    }
}