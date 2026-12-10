using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
using System.Linq;
public class AttendanceStartPopup : MonoBehaviour
{
    public PopupAgent popupAgent;

    private AttendanceSystem attendanceSystem;
    private LimitTimePackageSystem limitTimePackageSystem;
    private LimitTimePackage lastViewLimitTimePackage;
    private bool isActive = true;

    private static List<string> openedPopupList = new List<string>();

    public void SetActive(bool isActive)
    {
        this.isActive = isActive;
    }

    [Inject]
    public void Inject(AttendanceSystem attendanceSystem, LimitTimePackageSystem limitTimePackageSystem)
    {
        this.attendanceSystem = attendanceSystem;
        this.limitTimePackageSystem = limitTimePackageSystem;
        // 스팀판: 로비 진입 때 뜨던 출석 · 기간 한정 패키지 · 스토어 리뷰 팝업을 띄우지 않는다(F2PCut).
        if (F2PCut.Enabled) { isActive = false; return; }
        Regist();

        Observable.NextFrame().Take(1).Subscribe(_ =>
        {
            if (isActive)
            {
                InjectAfter();
            }
        });
    }
    public void Regist()
    {
        limitTimePackageSystem.OnActivePackage.Subscribe(_ =>
        {
            if(isActive)
            {
                LimitTimePackage last = limitTimePackageSystem.ActiveLimitTimePackage.Last();

                if(lastViewLimitTimePackage != last)
                {
                    lastViewLimitTimePackage = last;
                    LimitTimePackagePopup limitTimePackagePopup = popupAgent.PushPopup("Popup/LimitTimePackage").GetComponent<LimitTimePackagePopup>();
                    if(limitTimePackagePopup != null)
                    {
                        limitTimePackagePopup.SetId(last.LimitTimePackageData.id);
                        openedPopupList.Add(last.LimitTimePackageData.id + "_limit_time_package");
                        return;
                    }
                }
            }
        }).AddTo(this);
    }

    public void InjectAfter()
    {
        if(isActive == false)
        {
            return;
        }
        //review
        if(ShowReviewPopup())
        {
            return;
        }


        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();

        if(!tutorialDB.IsClearedTutorial(7))
        {
            return;
        }


        //limitTimePackageSystem

        if(ShowLimitTimePackagePopup())
        {
            return;
        }
        //limitTimePackageSystem



        Observable.Timer(System.TimeSpan.FromSeconds(0.1f)).Subscribe(_ =>
        {
            if(attendanceSystem.IsOpenPopup() && isActive)
            {
                popupAgent.PushPopup("Popup/Attendance");
                attendanceSystem.ActiveShown();
            }
        });
    }

    public bool ShowLimitTimePackagePopup()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();

        var lastClearStage = stageDB.GetLastClearStageData();

        if(lastClearStage.world <= 1)
        {
            if(lastClearStage.stage < 7)
            {
                return true;
            }
        }

        if(limitTimePackageSystem.ActiveLimitTimePackage.Count > 0)
        {
            LimitTimePackage last = limitTimePackageSystem.ActiveLimitTimePackage.Last();

            if(lastViewLimitTimePackage != last)
            {
                if(openedPopupList.Contains(last.LimitTimePackageData.id + "_limit_time_package"))
                {
                    return false;
                }
                lastViewLimitTimePackage = last;
                LimitTimePackagePopup limitTimePackagePopup = popupAgent.PushPopup("Popup/LimitTimePackage").GetComponent<LimitTimePackagePopup>();
                if(limitTimePackagePopup != null)
                {
                    limitTimePackagePopup.SetId(last.LimitTimePackageData.id);
                    openedPopupList.Add(last.LimitTimePackageData.id + "_limit_time_package");
                    return true;
                }
            }
        }

        return false;
    }

    public bool ShowReviewPopup()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();

        var lastClearStage = stageDB.GetLastClearStageData();
        if(lastClearStage.stage < 9)
        {
            return false;
        }

        if(IsOpenedReview())
        {
            return false;
        }

        ReviewPopup reviewPopup = popupAgent.PushPopup("Popup/Review").GetComponent<ReviewPopup>();
        SetViewReviewPopup();
        return true;
    }

    public bool IsOpenedReview()
    {
        return PlayerPrefs.GetInt("OnReview", 0) == 1;
    }

    public void SetViewReviewPopup()
    {
        PlayerPrefs.SetInt("OnReview", 1);
        PlayerPrefs.Save();
    }
}
