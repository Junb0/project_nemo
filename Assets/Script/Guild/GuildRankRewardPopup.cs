using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuildRankRewardPopup : MonoBehaviour
{
    [SerializeField] private SMEventRankRewardElement prefab;
    [SerializeField] private Transform content;
    private List<SMEventRankRewardElement> elements = new List<SMEventRankRewardElement>();

    /*
    1위 길드 상자 (신화)(1위)
    다이아 1000개, 혼돈의 수정 120개
    1위 길드

    2위 길드 상자 (신화)(2위)
    다이아 900개, 혼돈의 수정 110개

    3위 길드 상자(신화)(3위)
    다이아 750개 혼돈의 수정 90개

    4위 길드 상자(유물)(4위)
    다이아 600개 혼돈의 수정 75개

    5위 길드 상자(유물)(5위)
    다이아 500개 혼돈의 수정 60개

    전설 길드 상자(전설)(6,7위)
    다이아 400개 혼돈의 수정 45개

    희귀 길드 상자(희귀)(8,9,10위)
    다이아 300개 혼돈의 수정 30개

    일반 길드 상자(일반)(순위밖)
    다이아 200개, 혼돈의 수정 10개 


    */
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
        elements[3].Init("4위", GetRankReward(4), GetRewardTitle(4));
        elements[4].Init("5위", GetRankReward(5), GetRewardTitle(5));
        elements[5].Init("6~7위", GetRankReward(6), GetRewardTitle(6));
        elements[6].Init("8~10위", GetRankReward(7), GetRewardTitle(7));
        elements[7].Init("11~20위", GetRankReward(8), GetRewardTitle(8));
        elements[8].Init("21~30위", GetRankReward(9), GetRewardTitle(9));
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
        else if (rank == 4)
            return 4; // 4위    
        else if (rank == 5)
            return 5; // 5위
        else if (rank >= 6 && rank <= 7)
            return 6; // 6~7위
        else if (rank >= 8 && rank <= 10)
            return 7; // 8~10위
        else if (rank >= 11 && rank <= 20)
            return 8; // 11~20위
        else if (rank >= 21 && rank <= 30)
            return 9; // 21~30위
        else
            return 10; // 참가보상
    }

    public static int GetRewardTitle(int index)
    {
        switch(index)
        {
            default:
                return 0; // 300위 이하 칭호
        }
    }

    public static List<ItemArgs> GetRankReward(int index)
    {
        switch(index)
        {
            case 1:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 1000), // 다이아
                    new ItemArgs(34, 200),    // 일반 네모 티켓
                    new ItemArgs(19, 2),    // 보물 티켓
                };
            case 2:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 900),  // 다이아
                    new ItemArgs(34, 170),    // 일반 네모 티켓
                    new ItemArgs(19, 2),    // 보물 티켓
                };
            case 3:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 750),  // 다이아
                    new ItemArgs(34, 150),    // 일반 네모 티켓
                    new ItemArgs(19, 2),    // 보물 티켓
                };
            case 4:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 600),  // 다이아
                    new ItemArgs(34, 130),    // 일반 네모 티켓
                    new ItemArgs(19, 2),    // 보물 티켓
                };
            case 5:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 500),  // 다이아
                    new ItemArgs(34, 110),    // 일반 네모 티켓
                    new ItemArgs(19, 2),    // 보물 티켓
                };
            case 6:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 400),  // 다이아
                    new ItemArgs(34, 100),    // 일반 네모 티켓
                    new ItemArgs(19, 1),    // 보물 티켓
                };
            case 7:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 300),  // 다이아
                    new ItemArgs(34, 80),    // 일반 네모 티켓
                    new ItemArgs(19, 1),    // 보물 티켓
                };
            case 8:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 250),  // 다이아
                    new ItemArgs(34, 60),    // 일반 네모 티켓
                };
            case 9:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 250),  // 다이아
                    new ItemArgs(34, 40),    // 일반 네모 티켓
                };
            default:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 200),  // 다이아
                    new ItemArgs(34, 10),    // 일반 네모 티켓
                };
        }
    }
}
