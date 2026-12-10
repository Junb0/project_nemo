using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
public class StagePause : MonoBehaviour
{
    [SerializeField] private GameObject pauseUI;
    [SerializeField] private Image gameSpeedUI;
    [SerializeField] private GameObject pausePopup;
    [Inject] private StageTimeManager stageTimeManager;
    [Inject] private PopupAgent PopupAgent;
    [Inject] private  MemberShipSystem memberShipSystem;
    [Inject] private ToastMessage toastMessage;
    private PvpRankSystem pvpRankSystem;

   [SerializeField] private bool isInit = true;
    public void ReStart()
    {
        stageTimeManager.Resume(TimeStopReason.Pause);
        PopupAgent.ClosePopup();
        SpeedSetSprite();
    }
    public void GameEnd()
    {
        PopupAgent.ShowYesOrNo(SteamText.T("stage.StagePause.1"),
            () =>
            {
                if(NormalStageSystem.STAGE_TYPE == StageType.RANKPVP)
                {
                    pvpRankSystem.SetResult(false);
                }
                SteamMetrics.EndRun("giveup");
                Time.timeScale = 1;

                var list = AttObject.Instances;
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    Destroy(list[i].gameObject);
                }
                BattlePullingManager.ClearPulling();
                Timer.StopAll();
                StageProgressDB stageProgressDB = DatabaseCenter.Get<StageProgressDB>();
                stageProgressDB.Reset();
                SteamResume.Clear();
                SceneManager.UnloadSceneAsync(3);
                SceneManager.LoadScene(2, LoadSceneMode.Additive);
            },
            () =>
            {
            });

    }
    
    [Inject]
    public void Construct(PvpRankSystem pvpRankSystem)
    {
        this.pvpRankSystem = pvpRankSystem;
        if(!isInit)
        {
            return;
        }
        if(!SteamMode.Enabled && stageTimeManager.GetSpeed() == 2 && !memberShipSystem.IsActiveMemberShip(MemberShipType.VIP))
        {
            stageTimeManager.SetSpeed(1.5f);
        }
        SpeedSetSprite();
    }
    public void GameStop()
    {
        stageTimeManager.Stop(TimeStopReason.Pause);
        pausePopupObject = PopupAgent.PushPopup("Stage/StagePausePopup");
    }

    // ---------- 스팀판 단축키(Single/SteamHotkeys.cs) ----------
    private GameObject pausePopupObject;
    public bool HasSpeedButton => gameSpeedUI != null;
    public bool IsPaused => stageTimeManager != null && stageTimeManager.IsStoppedBy(TimeStopReason.Pause);

    public void SetSpeed(float speed)
    {
        stageTimeManager.SetSpeed(speed);
        SpeedSetSprite();
    }

    public void TogglePause()
    {
        if (!IsPaused) { GameStop(); return; }
        if (pausePopupObject == null) return;
        // "종료하시겠습니까?"처럼 일시정지 창 위에 뜬 창이 있으면 그 창부터 답하게 둔다.
        var parent = pausePopupObject.transform.parent;
        for (int i = pausePopupObject.transform.GetSiblingIndex() + 1; i < parent.childCount; i++)
            if (parent.GetChild(i).gameObject.activeSelf) return;
        ReStart();
    }

    /// <summary>Esc로 일시정지 창만 닫히면 시간이 멈춘 채 남는다. 그때 이어서 간다.</summary>
    public void ResumeIfPopupClosed()
    {
        if (!IsPaused || pausePopupObject == null || pausePopupObject.activeSelf) return;
        pausePopupObject = null;
        stageTimeManager.Resume(TimeStopReason.Pause);
        SpeedSetSprite();
    }
    public void SpeedUp()
    {
        if (stageTimeManager.GetSpeed() == 1)
        {
            stageTimeManager.SetSpeed(1.5f);
        }
        else if (stageTimeManager.GetSpeed() == 1.5f)
        {
            if (SteamMode.Enabled || memberShipSystem.IsActiveMemberShip(MemberShipType.VIP)) // 스팀판은 ×2가 기본
                stageTimeManager.SetSpeed(2);
            else
            {
                toastMessage.DoMessage(SteamText.T("stage.StagePause.2"));
                stageTimeManager.SetSpeed(1);
            }
        }
        else if (stageTimeManager.GetSpeed() == 2)
        {
            stageTimeManager.SetSpeed(1);
        }
        SpeedSetSprite();
    }
    public void SpeedSetSprite()
    {
        if(gameSpeedUI == null)
        {
            return;
        }
        if (stageTimeManager.GetSpeed() == 1)
        {
            gameSpeedUI.sprite = AddressableLoader.GetSprite("Stage/Sprite/Accel1");
        }
        else if (stageTimeManager.GetSpeed() == 1.5f)
        {
            gameSpeedUI.sprite = AddressableLoader.GetSprite("Stage/Sprite/Accel2");
        }
        else if (stageTimeManager.GetSpeed() == 2)
        {
            gameSpeedUI.sprite = AddressableLoader.GetSprite("Stage/Sprite/Accel3");
        }
    }
}
