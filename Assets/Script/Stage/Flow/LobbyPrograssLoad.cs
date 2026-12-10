using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
using Zenject;
public class LobbyPrograssLoad : MonoBehaviour
{
    [Inject] PopupAgent popupAgent;
    [Inject] private SceneLoadingSystem sceneLoadingSystem;
    [Inject] private PvpRankSystem pvpRankSystem;
    [Inject]
    public void Construct()
    {
        // 세이브 마이그레이션이 남긴 안내(장비 개편 환급 등)를 로비 첫 진입 때 한 번 보여 준다.
        foreach (string notice in SaveSchemaMigration.PendingNotices)
        {
            popupAgent.ShowMessage(notice);
        }
        SaveSchemaMigration.PendingNotices.Clear();

        StageProgressDB stageProgressDB = DatabaseCenter.Get<StageProgressDB>();
        stageProgressDB.Load();

        if (stageProgressDB.stageProgressData.stageId != 0)
        {
            popupAgent.ShowYesOrNo(SteamText.T("stage.LobbyPrograssLoad.1"),
                () =>
                {
                    NormalStageSystem.STAGE_TYPE = StageType.STAGE_CONTINUE;

                    StageProgressDB stageProgressDB = DatabaseCenter.Get<StageProgressDB>();
                    stageProgressDB.Load();

                    NormalStageSystem.STAGE_KEY = $"{stageProgressDB.stageProgressData.stageWorldId}-{stageProgressDB.stageProgressData.stageId}";
                    string infoString = string.Format("{0}-{1}", stageProgressDB.stageProgressData.stageWorldId, stageProgressDB.stageProgressData.stageId);
                    StageSeedSystem.SetSeed(stageProgressDB.stageProgressData.initSeed, 0);
                    NormalStageSystem.stageInfo.isHardMode = stageProgressDB.stageProgressData.isHardMode;

                    StageInfoDatabase stageInfoDatabase;
                    StageDB stageDB;
                    if(stageProgressDB.stageProgressData.isHardMode)
                    {
                        stageInfoDatabase = DatabaseCenter.Get<HardStageInfoDatabase>();
                        stageDB = DatabaseCenter.Get<HardStageDB>();
                    }
                    else
                    {
                        stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();
                        stageDB = DatabaseCenter.Get<StageDB>();
                    }
                    

                    StageFlowController.SetStageKey(infoString, 
                        stageProgressDB.stageProgressData.stageWorldId, stageProgressDB.stageProgressData.stageId, infoString, new StageFlowData()
                        {
                            stageInfoDatabase = stageInfoDatabase,
                            targetStageDB = stageDB
                        });
                    sceneLoadingSystem.StartLoad(2, 3);
                },
                () =>
                {
                    stageProgressDB.Reset();
                });
        }

        // PVP

        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
        if (newPvpDB.GetUUID() != "")
        {
            popupAgent.ShowMessage(SteamText.T("stage.LobbyPrograssLoad.2"), () =>
            {
                UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
                NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();

                Debug.Log("PVP Load" + newPvpDB.GetUUID());
                string deckData = userDataDB.GetPlayerDefenceDeck(newPvpDB.GetUUID());

                Debug.Log("PVP Load DeckData : " + deckData);
                PvpDeck pvpDeck = PvpDeckConvert.ConvertToPvpDeck(deckData);
                PvpSystem.PVP_DECK = pvpDeck;
                NormalStageSystem.STAGE_TYPE = StageType.STAGE;
                pvpRankSystem.SetResult(false);
            }
            );
        }


        if (NormalStageSystem.STAGE_TYPE == StageType.RANKPVP)
        {
            //1초뒤
            Observable.Timer(System.TimeSpan.FromSeconds(0.2f)).Subscribe(_ =>
            {
                popupAgent.PushPopup("Popup/PvpMain");
                NormalStageSystem.STAGE_TYPE = StageType.STAGE;
            });
        }

        if (NormalStageSystem.STAGE_TYPE == StageType.DUNGEON)
        {
            Observable.Timer(System.TimeSpan.FromSeconds(0.2f)).Subscribe(_ =>
            {
                GameObject popups = popupAgent.PushPopup("Popup/Adventure");
            
                PopupGroupTab popupGroupTab = popups.GetComponent<PopupGroupTab>();
                    
                GameObject G = popupAgent.PushPopup("Popup/Dungeon");
                G.GetComponent<DungeonPopup>().Init(DungeonPopup.recentType);
            });
        }

        if(NormalStageSystem.STAGE_TYPE == StageType.ANOTHER_STAGE)
        {
            Observable.Timer(System.TimeSpan.FromSeconds(0.2f)).Subscribe(_ =>
            {
                GameObject popups = popupAgent.PushPopup("Popup/Adventure");
            
                PopupGroupTab popupGroupTab = popups.GetComponent<PopupGroupTab>();
                    
                Observable.Timer(System.TimeSpan.FromSeconds(0.01f)).Subscribe(__ =>
                 {
                     popupGroupTab.OnTabButtonClicked(2);
                 });
            });
        }
        if(NormalStageSystem.STAGE_TYPE == StageType.TOWER)
        {
            Observable.Timer(System.TimeSpan.FromSeconds(0.2f)).Subscribe(_ =>
            {
                GameObject popups = popupAgent.PushPopup("Popup/Adventure");
            
                PopupGroupTab popupGroupTab = popups.GetComponent<PopupGroupTab>();
                    
                Observable.Timer(System.TimeSpan.FromSeconds(0.01f)).Subscribe(__ =>
                 {
                     popupGroupTab.OnTabButtonClicked(1);
                 });
            });
        }
    }


}