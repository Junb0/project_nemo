using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;

public class MainProgressOpenListener : MonoBehaviour
{
    [SerializeField] private MainProgressOpenPopup.MainProgressData[] mainProgressDatas;
    [SerializeField] private PopupAgent popupAgent;

    public void Start()
    {
        MainProgressDB mainProgressDB = DatabaseCenter.Get<MainProgressDB>();
        mainProgressDB.OnUnlockMainProgress.Subscribe(progress =>
        {
            MainProgressOpenPopup.MainProgressData mainProgressData = GetMainProgressData(progress);

            if(mainProgressData == null)
            {
                return;
            }
            MainProgressOpenPopup mainProgressOpenPopup
                = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false)
                    .GetComponent<MainProgressOpenPopup>();

            mainProgressOpenPopup.Open(mainProgressData);
        }).AddTo(this);
    }

    public MainProgressOpenPopup.MainProgressData GetMainProgressData(int progress)
    {
        return mainProgressDatas.Where(x => x.openId == progress).FirstOrDefault();
    }
}
