using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialSequnceBase : MonoBehaviour
{
    [SerializeField] protected AttendanceStartPopup attendanceStartPopup;
    
    public virtual void StartTutorialMode()
    {
        attendanceStartPopup.SetActive(false);
        SaveDataManager.Instance.SetLock(true);
    }

    public virtual void EndTutorialMode()
    {
        attendanceStartPopup.SetActive(true);
        SaveDataManager.Instance.SetLock(false);
        SaveDataManager.Instance.Save();
    }
}
