using UnityEngine;
using System.Collections.Generic;
using System.Numerics;

public class DragonNerfSystem
{
    [System.Serializable]
    public class DragonNerfSaveData
    {
        public bool hasLevelDown = false;
        public bool hasGradeDown = false;
    }

    private DragonNerfSaveData saveData = new DragonNerfSaveData();

    public DragonNerfSystem()
    {
        saveData = SaveDataManager.Instance.Get<DragonNerfSaveData>("DragonNerf");
    }

    public bool IsCanLevelUp()
    {
        return !saveData.hasLevelDown;
    }

    public bool IsCanGradeDown()
    {
        return !saveData.hasGradeDown;
    }

    /*

        BigInteger specialCount = itemsDB.GetItem(15).value; // exp500
        BigInteger normalCount = itemsDB.GetItem(14).value; // exp100
        BigInteger defaultCount = itemsDB.GetItem(17).value; // exp10
    */
    public List<ItemArgs> GetLevelRewards()
    {
        List<ItemArgs> rewards = new List<ItemArgs>();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        int nowLevel = userNemoDB.GetLevel(1026);

        BigInteger totalRewardExp = 0;
        for(int level = 1; level < nowLevel; level++)
        {
            totalRewardExp += nemoInfoDatabase.GetRequireExp(level);
        }
        int exp = 0;
        if(nowLevel == 100)
        {
            exp = 0;
        }
        else
        {
            exp = userNemoDB.GetNowExp(1026);
        }

        totalRewardExp += exp;

        int specialCount = (int)(totalRewardExp / 500);
        totalRewardExp %= 500;
        int normalCount = (int)(totalRewardExp / 100);
        totalRewardExp %= 100;
        int defaultCount = (int)(totalRewardExp / 10);
        totalRewardExp %= 10;

        if(specialCount > 0)
        {
            rewards.Add(new ItemArgs(15, specialCount));
        }
        if(normalCount > 0)
        {
            rewards.Add(new ItemArgs(14, normalCount));
        }
        if(defaultCount > 0)
        {
            rewards.Add(new ItemArgs(17, defaultCount));
        }

        return rewards;
    }

    public List<ItemArgs> ResetLevel()
    {
        List<ItemArgs> rewards = new List<ItemArgs>();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        int nowLevel = userNemoDB.GetLevel(1026);


        rewards.AddRange(GetLevelRewards());


        userNemoDB.SetExp(1026, 0);
        userNemoDB.SetLevel(1026, 1);

        saveData.hasLevelDown = true;
        
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(rewards);

        return rewards;
    }




    /*
    10성 -> 9성 : (3성 네모 선택권 4개 / 고대의 별 80개 중 택 1), 혼돈의 수정 100개, 다이아 300개

    9성 -> 8성 : (3성 네모 선택권 4개 / 고대의 별 80개 중 택 1), 혼돈의 수정 90개, 다이아 300개

    8성 -> 7성 : (3성 네모 선택권 3개 / 고대의 별 60개 중 택 1), 혼돈의 수정 80개, 다이아 300개

    7성 -> 6성 : (3성 네모 선택권 2개 / 고대의 별 40개 중 택 1), 혼돈의 수정 70개, 다이아 300개

    6성 -> 5성 : (3성 네모 선택권 2개 / 고대의 별 40개 중 택 1), 혼돈의 수정 60개, 다이아 300개

    5성 -> 4성 : (3성 네모 선택권 2개 / 고대의 별 40개 중 택 1)

    4성 -> 3성 : (3성 네모 선택권 1개 / 고대의 별 20개 중 택 1)
    */

    public List<ItemArgs> DownGrade()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        int dragonStar = userNemoDB.GetNemoResultGrade(1026);

        if(dragonStar <= 3)
        {
            return new List<ItemArgs>();
        }

        List<ItemArgs> rewards = GetDawnGardeRewards();
        int leftPeice = DawnGradeLeftPeice(dragonStar);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(rewards);

        userNemoDB.ResetGrade(1026);
        userNemoDB.SetPeice(1026, leftPeice);

        NemoAbilityDatabase nemoAbilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();
        nemoAbilityDatabase.ResetAbility(1026);

        RecheckCollect();

        saveData.hasGradeDown = true;
        return rewards;
    }

    public List<ItemArgs> GetDawnGardeRewards()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        int dragonStar = userNemoDB.GetNemoResultGrade(1026);

        if(dragonStar < 4)
        {
            return new List<ItemArgs>();
        }
        List<ItemArgs> rewards = GetGradeDawnDefaultReward(dragonStar);
        rewards.AddRange(GetGradeDawnPeiceReward(dragonStar));
        return rewards;
    }

    public List<ItemArgs> GetGradeDawnPeiceReward(int nowGrade)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        List<ItemArgs> rewards = new List<ItemArgs>();
        int peiceStack = 0;
        
        peiceStack += userNemoDB.GetNemoPiece(1026);

        for(int grade = nowGrade; grade >= 3; grade--)
        {
            peiceStack += nemoInfoDatabase.GetReqPieceForGradeUp(1026, grade);
        }

        int ticketCount = peiceStack / 20;
        int leftPeice = peiceStack % 20;
        if(ticketCount > 0)
        {
            rewards.Add(new ItemArgs(26, ticketCount));
        }

        return rewards;
    }

    public int DawnGradeLeftPeice(int nowGrade)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int peiceStack = 0;
        
        peiceStack += userNemoDB.GetNemoPiece(1026);

        for(int grade = nowGrade - 1; grade >= 3; grade--)
        {
            peiceStack += nemoInfoDatabase.GetReqPieceForGradeUp(1026, grade);
        }

        int leftPeice = peiceStack % 20;
        return leftPeice;
    }

    public List<ItemArgs> GetGradeDawnDefaultReward(int nowGrade)
    {
        List<ItemArgs> rewards = new List<ItemArgs>();

        switch(nowGrade)
        {
            case 10:
                rewards.Add(new ItemArgs(34, 400)); // 혼돈의 수정
                rewards.Add(new ItemArgs(12, 2100));   // 다이아
                break;
            case 9:
                rewards.Add(new ItemArgs(34, 300)); // 혼돈의 수정
                rewards.Add(new ItemArgs(12, 1800));   // 다이아
                break;
            case 8:
                rewards.Add(new ItemArgs(34, 210)); // 혼돈의 수정
                rewards.Add(new ItemArgs(12, 1500));   // 다이아
                break;
            case 7:
                rewards.Add(new ItemArgs(34, 130)); // 혼돈의 수정
                rewards.Add(new ItemArgs(12, 1200));   // 다이아
                break;
            case 6:
                rewards.Add(new ItemArgs(34, 60)); // 혼돈의 수정
                rewards.Add(new ItemArgs(12, 900));   // 다이아
                break;
            case 5:
                rewards.Add(new ItemArgs(12, 600));   // 다이아
                break;
            case 4:
                rewards.Add(new ItemArgs(12, 300));   // 다이아
                break;
            default:
                break;
        }

        return rewards;
    }

    public ItemArgs GetStar(int nowGrade)
    {
        switch(nowGrade)
        {
            case 10:
            case 9:
                return new ItemArgs(27, 80);
            case 8:
                return new ItemArgs(27, 60);
            case 7:
            case 6:
            case 5:
                return new ItemArgs(27, 40);
            case 4:
                return new ItemArgs(27, 20);
            default:
                return null;
        }
    }

    public ItemArgs GetTicket(int nowGrade)
    {
        switch(nowGrade)
        {
            case 10:
            case 9:
                return new ItemArgs(26, 4);
            case 8:
                return new ItemArgs(26, 3);
            case 7:
            case 6:
            case 5:
                return new ItemArgs(26, 2);
            case 4:
                return new ItemArgs(26, 1);
            default:
                return null;
        }
    }

    public void RecheckCollect()
    {
        NemoCollectDB nemoCollectDB = DatabaseCenter.Get<NemoCollectDB>();
        NemoCollectInfoDatabase nemoCollectInfoDatabase = DatabaseCenter.Get<NemoCollectInfoDatabase>();

        NemoCollectAbilityInfo[] abilityInfos = nemoCollectInfoDatabase.GetAllCollectAbilityInfo(8);

        for (int i = 0; i < abilityInfos.Length; i++)
        {
            bool isBack
                = nemoCollectDB.HasOption(8, abilityInfos[i].star) && !nemoCollectDB.IsStarMeet(8, abilityInfos[i].star);
            if (isBack)
            {
                nemoCollectDB.RemoveCollectOption(8, abilityInfos[i].star);
            }            
        }
        // nemoCollectDB.ApplyNemoCollectAbility(8);
        nemoCollectDB.ApplyTotalStarValue();

    }
}
