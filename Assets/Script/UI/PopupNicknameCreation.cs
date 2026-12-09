using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using BackEnd;
using TMPro;

public class PopupNicknameCreation : MonoBehaviour
{
    [SerializeField]
    private TMP_InputField nicknameInputField;

    [SerializeField]
    private TextMeshProUGUI errorText;

    private UnityAction onNicknameCreate;

    private void Start()
    {
        errorText.text = string.Empty;
    }

    public void Initialize(UnityAction onNicknameCreate)
    {
        this.onNicknameCreate = onNicknameCreate;
    }

    public void ConfirmAndProceed()
    {
        string nickname = nicknameInputField.text;

        if (!CheckNickname(nickname))
            errorText.text = "유효하지 않은 단어가 포함되어있습니다.";
        else if(BackEndManager.Instance.FilterManager.IsFilteredString(nickname))
        {
            errorText.text = "부적절한 단어가 포함되어있습니다.";
        }
        else
        {
            BackendReturnObject obj = Backend.BMember.CreateNickname(nickname);
            Debug.Log(obj.GetMessage());

            switch (obj.GetStatusCode())
            {
                case "204":
                    gameObject.SetActive(false);
                    onNicknameCreate();
                    break;

                case "409":
                    errorText.text = "중복 된 닉네임입니다.";
                    break;

                case "400":
                    errorText.text = obj.GetMessage();
                    break;

                default:
                    errorText.text = "ERROR: " + obj.GetErrorCode();
                    break;
            }
        }
    }

    private bool CheckNickname(string nickname)
    {
        return Regex.IsMatch(nickname, @"^[a-zA-Z0-9가-히ㄱ-ㅎㅏ-ㅣ]+$");
    }
}
