using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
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
    { }

    private bool CheckNickname(string nickname)
    {
        return Regex.IsMatch(nickname, @"^[a-zA-Z0-9가-히ㄱ-ㅎㅏ-ㅣ]+$");
    }
}
