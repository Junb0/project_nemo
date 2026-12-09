using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using Zenject;
using BackEnd;

public class NemoGachaButton : GachaButton
{
    [Inject] private NemoGachaFloorSystem nemoGachaFloorSystem;
    // 4성 픽업은 gacha_info.csv 의 pickup_rotation 컬럼을 따라 매월 1일 / 15일에 순환한다.
    public override void DoGacha(int gachaCount)
    {
        GachaRatioInfoDatabase gachaRatioInfoDatabase = DatabaseCenter.Get<GachaRatioInfoDatabase>();
        GachaRatioInfoDatabase.GachaRatioInfo gachaRatioInfo = gachaRatioInfoDatabase.GetGachaRatioInfo(gahcaId);

        if(gachaRatioInfo == null)
        {
            Debug.LogError($"GachaRatioInfo 가 없습니다. gahcaId : {gahcaId}");
            return;
        }

        Draw(gachaRatioInfo, gachaCount);
    }

    public void Draw(GachaRatioInfoDatabase.GachaRatioInfo gachaRatioInfo, int gachaCount)
    {
        GachaRatioInfoDatabase gachaRatioInfoDatabase = DatabaseCenter.Get<GachaRatioInfoDatabase>();
        int star = gachaRatioInfoDatabase.GetTargetFloorStar(gahcaId);
        // 현재 기간의 픽업 ID. 0 이면 로테이션 미설정이라 천장을 사용하지 않는다.
        int pickupId = gachaRatioInfoDatabase.GetRotationPickupId(gahcaId);
        bool useFloor = star == 4 && pickupId > 0;
        int[] result;

        if(constResult == null)
        {
            if(useFloor)
            {
                result = gachaRatioInfoDatabase.GetGachaResult(gachaRatioInfo, gachaCount,
                    (int)NemoGachaFloorSystem.GetRewardGachaCount(star) - nemoGachaFloorSystem.GetGachaCount(star), pickupId, ()
                    => Log4Star(pickupId));
            }
            else
               result = gachaRatioInfoDatabase.GetGachaResult(gachaRatioInfo, gachaCount);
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


        if(star == 4)
        {
            // nemoGachaFloorSystem.Discount4StarSelectReward(star, nemoGachaFloorSystem.GetNowGachaReward(star));
            nemoGachaFloorSystem.AddGachaCount(gachaCount, 3);
            
            for(int i = 0; i < result.Length; ++i)
            {
                if(pickupId > 0 && result[i] == pickupId)
                {
                    nemoGachaFloorSystem.SetZeroGachaCount(star);
                }
                else
                {
                    nemoGachaFloorSystem.AddGachaCount(1, star);
                }
            }
        }
        else
        {
            nemoGachaFloorSystem.AddGachaCount(gachaCount, gachaRatioInfoDatabase.GetTargetFloorStar(gahcaId));
        }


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

        if(star == 4)
        {
            LogEquipment(result, "Nemo4Gacha");
        }
        else
        {
            LogEquipment(result, "NemoGacha");
        }
        SaveDataManager.Instance.SaveImmediately();

        Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
        {
            SaveDataManager.Instance.SaveImmediately();
        });
    }

    public void LogEquipment(int[] gachaResult, string gachaType = "NemoGacha")
    {
        Param param = new Param();
        for (int i = 0; i < gachaResult.Length; ++i)
        {
            param.Add("item" + i, gachaResult[i]);
        }
        Backend.GameLog.InsertLogV2(gachaType, param);
    }

    public void Log4Star(int unitId)
    {
        Param param = new Param();
        param.Add("unitId", unitId);
        Backend.GameLog.InsertLogV2("Nemo4StarFloor", param);
    }
}
