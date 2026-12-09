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
        PopupAgent.ShowYesOrNo("종료하시겠습니까?",
            () =>
            {
                if(NormalStageSystem.STAGE_TYPE == StageType.RANKPVP)
                {
                    pvpRankSystem.SetResult(false);
                }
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
        if(stageTimeManager.GetSpeed() == 2 && !memberShipSystem.IsActiveMemberShip(MemberShipType.VIP))
        {
            stageTimeManager.SetSpeed(1.5f);
        }
        SpeedSetSprite();
    }
    public void GameStop()
    {
        stageTimeManager.Stop(TimeStopReason.Pause);
        PopupAgent.PushPopup("Stage/StagePausePopup");
    }
    public void SpeedUp()
    {
        if (stageTimeManager.GetSpeed() == 1)
        {
            stageTimeManager.SetSpeed(1.5f);
        }
        else if (stageTimeManager.GetSpeed() == 1.5f)
        {
            if (memberShipSystem.IsActiveMemberShip(MemberShipType.VIP))
                stageTimeManager.SetSpeed(2);
            else
            {
                toastMessage.DoMessage("VIP 멤버십을 구매하시면 최대 배속을 이용할 수 있습니다.");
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
