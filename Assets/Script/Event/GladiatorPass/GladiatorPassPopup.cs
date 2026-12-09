using TMPro;
using UniRx;
using UnityEngine;
using Zenject;

/// <summary>
/// 검투사 패스 화면(Prefab/UI/Event/GladiatorPass/Popup GladiatorPass, 콜로세움 패스 판넬을 복사).
/// 같은 오브젝트의 PassPopup_Ruby에 검투사 패스를 넣고, 위쪽 칸에 접속일 진행(n / 18일)을 보여 준다.
/// 로비 왼쪽 사이드바 버튼(LobbyEventActiveObject, 이벤트 id GladiatorPassEvent.EVENT_ID)이 띄운다.
/// </summary>
public class GladiatorPassPopup : MonoBehaviour
{
    [SerializeField] private PassPopup_Ruby passPopup;
    [SerializeField] private TextMeshProUGUI daysText;
    [SerializeField] private ItemIconUI nemoIcon;

    // PopupAgent.PushPopupPrefab은 Instantiate(Awake·OnEnable) 뒤에 주입하므로 초기화는 주입 메서드에서 한다.
    // PassPopup_Ruby.Start가 패스 정보를 쓰므로 그 전(주입 시점)에 SetProduct를 부른다.
    [Inject]
    public void Construct(GladiatorPassEvent gladiatorPass)
    {
        gladiatorPass.CheckLogin();
        passPopup.SetProduct("gladiator_pass", gladiatorPass.Pass.CurrentPass, gladiatorPass.Pass);
        if (nemoIcon != null) nemoIcon.SetItem(GladiatorPassEvent.NEMO_ID, 1);
        gladiatorPass.OnChanged.Subscribe(_ => Refresh(gladiatorPass)).AddTo(this);
        Refresh(gladiatorPass);
    }

    private void Refresh(GladiatorPassEvent gladiatorPass)
    {
        if (daysText == null) return;
        int max = gladiatorPass.Pass.CurrentPass.MaxLevel;
        daysText.text = "접속 " + Mathf.Min(gladiatorPass.Data.loginDays, max) + " / " + max + "일";
    }
}
