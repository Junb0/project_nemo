using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventGuildPvp : StageEventObjUI
{
    [SerializeField] private TMP_Text descText;
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;

    [SerializeField] private GameObject[] page1;
    [SerializeField] private GameObject[] page2;

    [SerializeField] private NemoIcon[] nemoIcons;
    [SerializeField] private Button[] nemoButtons;

    private List<System.IDisposable> disposable;

    private int artifactId;
    private bool endEvent = false;
    
    GuildDB.GuildUser guildUser;
    private List<(int id, NemoInfoDatabase.NemoStatData stat)> nemo;
    public override void SelectUI()
    {
        endEvent = false;
         disposable = new List<System.IDisposable>();
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        guildUser = guildDB.myGuildData.guildUserList[StageSeedSystem.RandomInt(0, guildDB.myGuildData.guildUserList.Count)];
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();

        string deck = userDataDB.GetSupportDeck(guildUser.gamerIndate);

        PvpDeck pvpDeck = PvpDeckConvert.ConvertToPvpDeck(deck);
        if (pvpDeck == null)
        {
            descText.text = SteamText.T("stage.EventGuildPvp.1", guildUser.userNickname);
            YesButton.gameObject.SetActive(false);
        }
        else if(pvpDeck.ids == null || pvpDeck.ids.Length == 0)
        {
            descText.text = SteamText.T("stage.EventGuildPvp.1", guildUser.userNickname);
            YesButton.gameObject.SetActive(false);
        }
        else
        {
            descText.text = SteamText.T("stage.EventGuildPvp.2", guildUser.userNickname, pvpDeck.nemoList[0].battlePoint);
        }
        YesButton.onClick.AddListener(() =>
        {
            BattleWave battleWave = new BattleWave();
            NamoDeckCreate namoDeckCreate = StageBinder.namoDeckCreate;
            YesButton.onClick.RemoveAllListeners();
            disposable.Add(namoDeckCreate.OnAllNamoDie.Subscribe(_ =>
           {
                if (endEvent) return;
                endEvent = true;
               result.id = 0;
               result.isSuccess = false;
               ShowEventProgressUISkip();
           }));
            disposable.Add(namoDeckCreate.OnAllBlackNamoDie.Subscribe(_ =>
            {
                if (endEvent) return;
                endEvent = true;
                result.id = 0;
                result.isSuccess = true;
                ShowEventProgressUISkip();
            }));

            int[] spawnLock = new int[pvpDeck.ids.Length];
            for (int i = 0; i < spawnLock.Length; i++)
            {
                spawnLock[i] = i;
            }
            //셔플
            for (int i = 0; i < spawnLock.Length; i++)
            {
                int rand = StageSeedSystem.RandomInt(0, spawnLock.Length);
                int temp = spawnLock[i];
                spawnLock[i] = spawnLock[rand];
                spawnLock[rand] = temp;
            }
            nemo = new List<(int id, NemoInfoDatabase.NemoStatData stat)>();
            NemoAwakening.ClearEnemyMarks();
            for (int i = 0; i < Mathf.Min(3, pvpDeck.ids.Length); i++)
            {
                StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
                {
                    spawnPreset = -1
                };
                nemo.Add((pvpDeck.ids[spawnLock[i]], pvpDeck.nemoList[spawnLock[i]].nemoStatData));
                NemoInfoDatabase.NemoStatData statData = pvpDeck.nemoList[spawnLock[i]].nemoStatData;
                statData.hp *= 2f;
                statData.damage *= 1f;
                stageActSpawn.enemyId = pvpDeck.ids[spawnLock[i]];
                pvpDeck.positions[spawnLock[i]] = new Vector2(pvpDeck.positions[spawnLock[i]].x, 100 - pvpDeck.positions[spawnLock[i]].y);
                Vector2 offsetTrans = (pvpDeck.positions[spawnLock[i]] / 100f - new Vector2(0.5f, 0.5f));
                offsetTrans *= 2;
                offsetTrans += (Vector2.up * 2.3f);
                stageActSpawn.spawnPosition = offsetTrans;
                Namo spawned = namoDeckCreate.Spawn(pvpDeck.ids[spawnLock[i]], offsetTrans, statData, NemoStageStatGetter.GetNull(), true, pvpDeck.nemoList[spawnLock[i]].skill2Active, pvpDeck.nemoList[spawnLock[i]].skill3Active, Team.Black);
                NemoAwakening.MarkEnemy(spawned, pvpDeck.nemoList[spawnLock[i]].awakened);
            }
            if (pvpDeck.ids.Length == 0)
            {
                //3초뒤
                Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
                {
                    result.id = 0;
                    result.isSuccess = true;
                    ShowEventProgressUISkip();
                });
            }
            NormalStageSystem.STAGE_GAMEOVER = false;
            HideUI();
        });

        NoButton.onClick.AddListener(() =>
        {
            // Handle No button click
            EndEvent();
        });
    }

     public override Button GetMainButton()
    {
        return YesButton;
    }
    public override void ResultUI()
    {
        foreach (var dis in disposable)
        {
            dis.Dispose();
        }
        if (result.id == 0)
        {
            if (result.isSuccess == true)
            {
                foreach (var page in page2)
                {
                    page.SetActive(true);
                }
                foreach (var page in page1)
                {
                    page.SetActive(false);
                }
                //for (int i = 0; i < 3; i++)
                //{
                //    nemoIcons[i].gameObject.SetActive(i < nemo.Count);
                //}
                /*for (int i = 0; i < nemo.Count; i++)
                {
                    nemoIcons[i].SetId(nemo[i].id);
                    nemoButtons[i].interactable = true;
                    nemoButtons[i].onClick.RemoveAllListeners();
                    int idx = i;
                    nemoButtons[i].onClick.AddListener(() =>
                    {
                        if (GuildRade.GuildRadeNemo.Count < 5)
                        {
                            GuildRade.GuildRadeNemo.Add(nemo[idx]);
                        }
                        foreach (var page in page1)
                        {
                            page.SetActive(false);
                        }
                        foreach (var page in page2)
                        {
                            page.SetActive(true);
                        }
                    });
                }*/
                if (GuildRade.GuildRadeNemo.Count < 5)
                {
                    GuildRade.GuildRadeNemo.Add(nemo[0]);
                }
                eventResultObj.Init(SteamText.T("stage.EventGuildPvp.3"), SteamText.T("stage.EventGuildPvp.4"), true);
            }
            else
            {
                foreach (var page in page1)
                {
                    page.SetActive(false);
                }
                foreach (var page in page2)
                {
                    page.SetActive(true);
                }
                eventResultObj.Init(SteamText.T("stage.EventGuildPvp.3"), SteamText.T("stage.EventGuildPvp.5", guildUser.userNickname), false);
            }
        }
    }
    public override void EndEvent()
    {
        base.EndEvent();
        NormalStageSystem.STAGE_GAMEOVER = true;
    }
    /*
    public override void ResultUI()
    {
        resultText.text = "승리";
        descText.text = "전설의 파이터에게 가르침을 받았습니다.";

        int id = StageBinder.stageTraitController.RandomLevelUp(2);
        TraitInfoDB traitInfoDB = DatabaseCenter.Get<TraitInfoDB>();
        if (id == -1)
        {
            traitText.text = "축복의 원인으로 인해 레벨업에 실패하였습니다.";
        }
        else
        {
            traitText.text = traitInfoDB.TraitDic[id].name + "이(가) 레벨업 하였습니다.";
        }

        CloseButtonActive();


    }*/

    public void End()
    {
        EndEvent();
    }
}
