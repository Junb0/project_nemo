using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SMEventRankRewardPopup : MonoBehaviour
{
    [SerializeField] private SMEventRankRewardElement prefab;
    [SerializeField] private Transform content;
    private List<SMEventRankRewardElement> elements = new List<SMEventRankRewardElement>();
    [SerializeField] private int[] rewardBoxes;

/*
바캉스 대작전 랭킹 보상
1위            - 다이아 10000개, 일반 네모 티켓 30장, 선택 3성 티켓 2장, 50레벨 유물 단검, 1위 칭호 1
2위            - 다이아 8000개, 일반 네모 티켓 20장, 선택 3성 티켓 1장, 30레벨 전설 단검, 1위 칭호 2
3위            - 다이아 6000개, 일반 네모 티켓 20장, 선택 3성 티켓 1장, 30레벨 전설 단검, 1위 칭호 3
4~10위        - 다이아 5000개, 일반 네모 티켓 10장, 확정 3성 티켓 1장, 각 순위 칭호 4
11~30위        - 다이아 3000개, 일반 네모 티켓 10장, 확정 3성 티켓 1장, top 30 칭호 5
31위~50위        - 다이아 3000개, 일반 네모 티켓 5장, top 50 칭호 6
51위~100위    - 다이아 1500개, 일반 네모 티켓 5장, top 100 칭호 7
101위~300위    - 다이아 500개 8
300위 이하        - 다이아 300개 9

*/
    public void Start()
    {
        Build();
    }

    /// <summary>보여 줄 상자(9구간)를 바꾼다(차원 콜로세움 주간/최종 전환). Start 전이면 그 상자로 시작한다.</summary>
    public void SetRewardBoxes(int[] boxes)
    {
        rewardBoxes = boxes;
        if (elements.Count == 0) return;
        foreach (var element in elements) Destroy(element.gameObject);
        elements.Clear();
        Build();
    }

    private void Build()
    {
        for (int i = 0; i < rewardBoxes.Length; i++)
        {
            SMEventRankRewardElement element = Instantiate(prefab, content);
            element.gameObject.SetActive(true);
            elements.Add(element);
        }

        BoxItemInfoDatabase boxItemInfoDatabase = DatabaseCenter.Get<BoxItemInfoDatabase>();


        elements[0].Init("1위", boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[0]).GetItems(), boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[0]).titleId);
        elements[1].Init("2위", boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[1]).GetItems(), boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[1]).titleId);
        elements[2].Init("3위", boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[2]).GetItems(), boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[2]).titleId);
        elements[3].Init("4\n~10위", boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[3]).GetItems(), boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[3]).titleId);
        elements[4].Init("11\n~30위", boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[4]).GetItems(), boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[4]).titleId);
        elements[5].Init("31\n~50위", boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[5]).GetItems(), boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[5]).titleId);
        elements[6].Init("51\n~100위", boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[6]).GetItems(), boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[6]).titleId);
        elements[7].Init("101\n~300위", boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[7]).GetItems(), boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[7]).titleId);
        elements[8].Init("참가보상", boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[8]).GetItems(), boxItemInfoDatabase.GetBoxItemInfo(rewardBoxes[8]).titleId);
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
        else if (rank >= 101 && rank <= 300)
            return 8; // 101~300위
        else
            return 9; // 참가보상
    }

    public static int GetRewardTitle(int index)
    {
        switch(index)
        {
            case 1:
                return 186; // 1위 칭호
            case 2:
                return 187; // 2위 칭호
            case 3:
                return 188; // 3위 칭호
            case 4:
                return 189; // 4~10위 칭호
            case 5:
                return 190; // 11~30위 칭호
            case 6:
                return 191; // 31~50위 칭호
            case 7:
                return 192; // 51~100위 칭호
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
                    new ItemArgs(12, 10000), // 다이아
                    new ItemArgs(4, 30),    // 일반 네모 티켓
                    new ItemArgs(26, 2),     // 선택 3성 티켓
                    new ItemArgs(5055, 50),     // 50레벨 유물 단검
                };
            case 2:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 8000),  // 다이아
                    new ItemArgs(4, 20),    // 일반 네모 티켓
                    new ItemArgs(26, 1),     // 선택 3성 티켓
                    new ItemArgs(5054, 30),     // 30레벨 전설 단검
                };
            case 3:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 6000),  // 다이아
                    new ItemArgs(4, 20),    // 일반 네모 티켓
                    new ItemArgs(26, 1),     // 선택 3성 티켓
                    new ItemArgs(5054, 30),     // 30레벨 전설 단검
                };
            case 4:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 5000),  // 다이아
                    new ItemArgs(4, 10),    // 일반 네모 티켓
                    new ItemArgs(26, 1),     // 확정 3성 티켓
                    new ItemArgs(5054, 1),     // 각 순위 칭호
                };
            case 5:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 3000),  // 다이아
                    new ItemArgs(4, 10),    // 일반 네모 티켓
                    new ItemArgs(26, 1),     // 확정 3성 티켓
                    new ItemArgs(5054, 1),     // 각 순위 칭호
                };
            case 6:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 3000),  // 다이아
                    new ItemArgs(4, 5),    // 일반 네모 티켓
                    new ItemArgs(5054, 1),     // 각 순위 칭호
                };
            case 7:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 1500),  // 다이아
                    new ItemArgs(4, 5),    // 일반 네모 티켓
                };
            case 8:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 500),  // 다이아
                };
            case 9:
                return new List<ItemArgs>
                {
                    new ItemArgs(12, 300),  // 다이아
                };
            default:
                return new List<ItemArgs>
                {
                };
        }
    }
}
