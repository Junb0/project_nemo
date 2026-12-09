using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using UniRx;
using Zenject;

public class Nemo3StarGachaButton : GachaButton
{
    [Inject] private NemoGachaFloorSystem nemoGachaFloorSystem;
    public override void DoGacha(int gachaCount)
    {
        GachaRatioInfoDatabase gachaRatioInfoDatabase = DatabaseCenter.Get<GachaRatioInfoDatabase>();

        Draw(gachaRatioInfoDatabase.GetGachaRatioInfo(gahcaId), gachaCount);
    }

    public void Draw(GachaRatioInfoDatabase.GachaRatioInfo gachaRatioInfo, int gachaCount)
    {
        int[] result;
        if(constResult == null)
        {
            result = GetGachaResult(gachaCount);
        }
        else
        {
            result = constResult;
        }
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        List<ShopDrawMenu.CapsuleData> capsuleDatas = new List<ShopDrawMenu.CapsuleData>();

        for(int i = 0; i < result.Length; ++i)
        {
            if(userNemoDB.GetNemoData(result[i]).level > 0)
            {
                NemoPieceInfoDatabase nemoPieceInfoDB = DatabaseCenter.Get<NemoPieceInfoDatabase>();
                NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
                int grade = nemoInfoDB.GetNemoInfo(result[i]).grade;
                int pieceCount = nemoPieceInfoDB.GetPieceCount(grade);

                capsuleDatas.Add(new ShopDrawMenu.CapsuleData(true, result[i], pieceCount, ShopDrawMenu.CapsuleData.CapculeType.Nemo));
            }
            else
            {
                capsuleDatas.Add(new ShopDrawMenu.CapsuleData(false, result[i], 0, ShopDrawMenu.CapsuleData.CapculeType.Nemo));
            }

            userNemoDB.GetNemo(result[i]);
        }


        EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.AnyGacha, gachaCount));
        EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Nemo_gacha, gachaCount));

        if(nemoGachaFloorSystem != null)
            nemoGachaFloorSystem.AddGachaCount(gachaCount, 3);
        
        if(isWaitingSave)
        {
            BackEndSaveWaiter.Instance.WaitCall(() =>
            {
                shopDrawMenu = popupAgent.PushPopup("Popup/ShopDraw", false, false).GetComponent<ShopDrawMenu>();
                shopDrawMenu.Initialize(result, capsuleDatas.ToArray());
            });
        }
        else
        {
            shopDrawMenu = popupAgent.PushPopup("Popup/ShopDraw", false, false).GetComponent<ShopDrawMenu>();
            shopDrawMenu.Initialize(result, capsuleDatas.ToArray());
        }
        SaveDataManager.Instance.SaveImmediately();
        LogEquipment(result);

        Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
        {
            SaveDataManager.Instance.SaveImmediately();
        });
    }

    private int[] GetGachaResult(int count)
    {
        int[] result = new int[count];

        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        
        for(int i = 0; i < count; ++i)
        {
            NemoInfoDatabase.NemoInfoData[] nemoInfoDatas = nemoInfoDatabase.GetNemoByRarity(GachaRatioInfoDatabase.Rarity.Epic);

            int randomIndex = Random.Range(0, nemoInfoDatas.Length);
            if(nemoInfoDatas.Length > randomIndex)
            {
                result[i] = nemoInfoDatas[Random.Range(0, nemoInfoDatas.Length)].id;
            }
            else
            {
                i--;
                continue;
            }
        }

        return result;
    }
    public void LogEquipment(int[] gachaResult)
    {
        Param param = new Param();
        for (int i = 0; i < gachaResult.Length; ++i)
        {
            param.Add("item" + i, gachaResult[i]);
        }
        Backend.GameLog.InsertLogV2("NemoThreeGacha", param);
    }
}
