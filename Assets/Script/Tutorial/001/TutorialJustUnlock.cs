using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;

public class TutorialJustUnlock : MonoBehaviour
{
    [SerializeField] private int id = 1; // Tutorial ID
    [SerializeField] private MainProgressOpenPopup.MainProgressData[] tutorialUnlockData;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private int targetClearedStage = 1; // Stage at which the tutorial unlocks
    [SerializeField] private AttendanceStartPopup attendanceStartPopup;

    private int nowIndex = 0;
    private void Start()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        var lastCleared = stageDB.GetLastClearStageData();
        if(lastCleared.world == 1 && lastCleared.stage == targetClearedStage)
        {
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();
            if (!tutorialDB.IsClearedTutorial(id))
            {
                attendanceStartPopup.SetActive(false);
                StartTutorial();
                Debug.Log($"Tutorial {id} has been unlocked.");
                tutorialDB.SetClearedTutorial(id);
            }
            else
            {
                Debug.Log($"Tutorial {id} is already unlocked.");
            }
        }
    }
    public void StartTutorial()
    {
        if (nowIndex < tutorialUnlockData.Length)
        {
            MainProgressOpenPopup mainProgressOpenPopup = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
            mainProgressOpenPopup.Open(tutorialUnlockData[nowIndex]);
            nowIndex++;

            mainProgressOpenPopup.OnEndSubject.Take(1).Subscribe(_ =>
            {
                StartTutorial();
            });
        }
        else
        {
            attendanceStartPopup.SetActive(true);
        }
    }
}
