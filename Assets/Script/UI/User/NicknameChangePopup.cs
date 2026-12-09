using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UniRx;
using System.Text.RegularExpressions;
using BackEnd;
using Zenject;
public class NicknameChangePopup : MonoBehaviour
{
    [System.Serializable]
    public class SaveData
    {
        public int nameChangeCount = 0;
    }

    [SerializeField] private TMP_InputField nicknameInputField;
    [SerializeField] private Button confirmButton;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private TMP_Text errorText;
    [SerializeField] private GameObject costGroup;
    [SerializeField] private GameObject freeGroup;

    private SaveData saveData;

    private void Start()
    {
        confirmButton.onClick.AddListener(OnConfirm);
        saveData = SaveDataManager.Instance.Get<SaveData>("NickChange");
        SetCostGroup();
    }

    public void SetCostGroup()
    {
        if(saveData.nameChangeCount == 0)
        {
            freeGroup.SetActive(true);
            costGroup.SetActive(false);
        }
        else
        {
            freeGroup.SetActive(false);
            costGroup.SetActive(true);
        }
    }

    public ItemArgs GetCost()
    {
        if(saveData.nameChangeCount == 0)
        {
            return new ItemArgs(12, 0);
        }
        else
        {
            return new ItemArgs(12, 300);
        }
    }

    public bool IsCostEnough()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs cost = GetCost();
        return itemsDB.GetItem(cost.id).value >= cost.value;
    }

    public void OnConfirm()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        string nickname = nicknameInputField.text;

        if (!CheckNickname(nickname))
            errorText.text = "유효하지 않은 단어가 포함되어있습니다.";
        else if (BackEndManager.Instance.FilterManager.IsFilteredString(nickname))
        {
            errorText.text = "부적절한 단어가 포함되어있습니다.";
        }
        else if (!IsCostEnough())
        {
            errorText.text = "다이아가 부족합니다.";
        }
        else
        {
            popupAgent.ShowYesOrNo("\"<b>" + nickname + "</b>\"으로 변경하시겠습니까?",
            () =>
            {
                BackendReturnObject obj = Backend.BMember.UpdateNickname(nickname);
                
                Debug.Log(obj.GetMessage());

                switch (obj.GetStatusCode())
                {
                    case "204":
                            itemsDB.AddItem(12, -GetCost().value);
                            popupAgent.ClosePopup();
                            popupAgent.ShowMessage("변경완료!");
                            EventBroadcaster.Broadcast(new ChangeNickName(nickname));
                            saveData.nameChangeCount++;
                            SetCostGroup();
                            SaveDataManager.Instance.SaveImmediately();
                        break;

                    case "409":
                        errorText.text = "이미 사용중인 닉네임입니다.";
                        break;

                    case "400":
                        errorText.text = obj.GetMessage();
                        break;

                    default:
                        errorText.text = "ERROR: " + obj.GetErrorCode();
                        break;
                }
            }, null);
        }
    }

    private bool CheckNickname(string nickname)
    {
        return Regex.IsMatch(nickname, @"^[a-zA-Z0-9가-히ㄱ-ㅎㅏ-ㅣ]+$");
    }
}