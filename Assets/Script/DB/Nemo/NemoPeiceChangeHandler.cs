using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;

public class NemoPeiceChangeHandler
{
    public static int REQ_PEICE = 2;
    public static int REQ_PEICE_4STAR = 4;

    public int GetReqPeice(int nemoId)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfoData = nemoInfoDatabase.GetNemoInfo(nemoId);
        
        if(nemoInfoData.grade >= 4)
        {
            return REQ_PEICE_4STAR;
        }
        else
        {
            return REQ_PEICE;
        }
    }
    
    public ItemArgs ChangePeice(int nemoId, int pieceCount)
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        UserNemoDB.NemoData nemoData = userNemoDB.GetNemoData(nemoId);
        if (nemoData == null)
        {
            Debug.LogError("Nemo data not found for ID: " + nemoId);
            return null;
        }

        int rewardCount = GetRewardCount(nemoId, pieceCount);
        if (rewardCount <= 0)
        {
            Debug.LogError("Not enough pieces to change for Nemo ID: " + nemoId);
            return null;
        }

        ItemArgs itemArgs = new ItemArgs(27, rewardCount);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        userNemoDB.DiscountPeice(nemoId, pieceCount);
        itemsDB.AddItem(new List<ItemArgs> { itemArgs });

        Param param = new Param();
        param.Add("nemoId", nemoId);
        param.Add("pieceCount", pieceCount);
        param.Add("rewardCount", rewardCount);
        Backend.GameLog.InsertLogV2("ExchangePiece", param);




        return itemArgs;


    }


    public int GetRewardCount(int nemoId, int pieceCount)
    {
        if (pieceCount < GetReqPeice(nemoId))
        {
            return 0;
        }
        else
        {
            return pieceCount / GetReqPeice(nemoId);
        }
    }

    public int GetMaxRewardCount(int nemoId)
    {
        if(nemoId == 0)
        {
            return 0;
        }
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int pieceCount = userNemoDB.GetNemoData(nemoId).piece;

        if (pieceCount < GetReqPeice(nemoId))
        {
            return 0;
        }
        else
        {
            return pieceCount / GetReqPeice(nemoId);
        }
    }
    
}
