using BackEnd;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class RemoveAccount : MonoBehaviour
{
    [SerializeField] private PopupAgent popupAgent;
    public void OnClick()
    {
        Backend.BackendCallback callback = (backendCallback) => {
            if (backendCallback.IsSuccess())
            {
                Application.Quit();
            }
            else
            {
                popupAgent.ShowMessage("회원 탈퇴에 실패하였습니다.");
            }
        };

        popupAgent.ShowYesOrNo("계정이 삭제됩니다.\n정말 회원 탈퇴를 진행하시겠습니까?\n회원 탈퇴 후 게임이 종료됩니다.",
            () => {
                Backend.BMember.WithdrawAccount(callback);
            },
            () => { }
        );
    }
}


