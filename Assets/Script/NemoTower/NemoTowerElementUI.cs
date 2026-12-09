using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;
using Zenject;

public class NemoTowerElementUI : MonoBehaviour
{
    [SerializeField] private Button enterButton;
    [SerializeField] private GameObject closeObject;
    [SerializeField] private TextMeshProUGUI reqLevelText;
    [SerializeField] private int requiredStage;

    [SerializeField] private GameObject openObjectPrefab;
    [SerializeField] private bool isOpenPopupAdress = false;
    [SerializeField] private string openPopupAddress = "NemoTowerElementOpenPopup";
    [Inject] private PopupAgent popupAgent;
    private GameObject currentOpenObject;

    public void Start()
    {
        
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        stageDB.OnLastClearStageChanged
            .Subscribe(_ => SetInteractive())
            .AddTo(this);
        SetInteractive();

        reqLevelText.text = $"메인 스테이지 1-{requiredStage} 클리어 시 입장 가능";
    }

    public void SetInteractive()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        var stageData = stageDB.GetLastClearStageData();
        bool isActive = stageData.stage >= requiredStage;
        if(stageData.world > 1)
        {
            isActive = true;
        }
        enterButton.interactable = isActive;
        closeObject.SetActive(!isActive);
    }

    public void OnEnable()
    {
        SetInteractive();
        // PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();

        // closeObject.SetActive(playerLevelDB.GetPlayerLevel() < requiredStage);
    }

    public void OnEnter()
    {
        // if(currentOpenObject == null)
        // {
        //     currentOpenObject = GameObject.Instantiate(openObjectPrefab, null);
        // }
        // currentOpenObject.SetActive(true);

        if(isOpenPopupAdress)
        {
            popupAgent.PushPopupAddress(openPopupAddress);
        }
        else
        {
            PopupManagementGraphic popupManagementGraphic = GetComponentInParent<PopupManagementGraphic>();

            popupManagementGraphic.PushPopupPrefab(openObjectPrefab);
        }
    }
}
