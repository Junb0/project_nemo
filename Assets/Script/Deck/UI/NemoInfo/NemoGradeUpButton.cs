using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;
using System.Numerics;
using Zenject;

public class NemoGradeUpButton : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private TextMeshProUGUI peieceText;
    [SerializeField] private GameObject peieceGroup;
    [SerializeField] private ItemIconUI decorationIcon;
    private System.IDisposable levelSimulationDisposable;

    private NemoInfoDatabase nemoInfoDatabase;
    private UserNemoDB userNemoDB;
 
    private int nemoId = 0;
    private int grade = 0;
    private int level = 0;
    [SerializeField] private Button gradeUpButton;

    public void Start()
    {
        userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.OnChangeGradeData.Subscribe(id =>
        {
            if(nemoId == id)
            {
                SetNemo(nemoId);
            }
        }).AddTo(this);   
    }

    public void SetNemo(int nemoId)
    {
        nemoIcon.SetId(nemoId);
        nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        var nemoData = userNemoDB.GetNemoData(nemoId);
        this.nemoId = nemoId;
        this.grade = userNemoDB.GetNemoGrade(nemoId);
        this.level = userNemoDB.GetLevel(nemoId);

        if(userNemoDB.IsMaxGrade(nemoId))
        {
            peieceText.text = "최대 등급";
        }
        else
        {
            int reqPiece = nemoInfoDatabase.GetReqPieceForGradeUp(nemoId, grade);
            peieceText.text = userNemoDB.GetNemoPiece(nemoId).ToString() + "/" + reqPiece.ToString();
        }
        // nemoName.text = nemoInfoDatabase.GetNemoInfo(nemoId).name;

        SetStatGroup();
        RestoreButton();
        ApplyAwakeningMode();
    }

    // ---------- 각성 (NemoAwakening, 기획 docs/units/awakening.md) ----------
    // 각성할 수 있는 유닛이 최대 등급이면 이 버튼이 각성 버튼이 된다(제목 '진급' → '각성', 아래 글자는 재료·상태).

    private TMP_Text titleText;
    private string originalTitle;

    private bool IsAwakeningMode => nemoId != 0 && userNemoDB.IsMaxGrade(nemoId) && NemoAwakening.HasAwakening(nemoId);

    private void ApplyAwakeningMode()
    {
        if (titleText == null)
        {
            var t = gradeUpButton.transform.Find("Text (TMP)");
            if (t != null) { titleText = t.GetComponent<TMP_Text>(); originalTitle = titleText.text; }
        }
        if (!IsAwakeningMode)
        {
            if (titleText != null) titleText.text = originalTitle;
            return;
        }
        var info = NemoAwakening.GetInfo(nemoId);
        if (titleText != null) titleText.text = "각성";
        decorationIcon.gameObject.SetActive(false);
        if (NemoAwakening.IsAwakenedId(nemoId))
        {
            peieceText.text = "각성 완료";
            gradeUpButton.interactable = false;
            return;
        }
        int star = (int)DatabaseCenter.Get<ItemsDB>().GetItem(NemoAwakening.STAR_ITEM_ID).value;
        // 유닛 아이콘이 조각을 뜻해서 첫 줄은 숫자만
        peieceText.text = userNemoDB.GetNemoPiece(nemoId) + "/" + info.piece_cost + "\n별 " + star + "/" + info.star_cost;
        gradeUpButton.interactable = true;
    }

    private void OnClickAwaken()
    {
        var info = NemoAwakening.GetInfo(nemoId);
        string blocked = NemoAwakening.CheckCanAwaken(nemoId);
        string effect = info.skill_name + "\n" + info.description.Replace(" / ", "\n");
        if (blocked != null)
        {
            popupAgent.ShowMessage(effect + "\n\n필요: 조각 " + info.piece_cost + ", 고대의 별 " + info.star_cost + "\n" + blocked);
            return;
        }
        popupAgent.ShowYesOrNo(effect + "\n\n조각 " + info.piece_cost + "개와 고대의 별 " + info.star_cost + "개를 사용해\n각성하시겠습니까?", () =>
        {
            if (!NemoAwakening.Awaken(nemoId)) return;
            SetNemo(nemoId);
            EventBroadcaster.Broadcast(new PlaySFX(101, UnityEngine.Vector2.zero));
        }, null);
    }
    

    public void SetStatGroup()
    {
        NemoInfoDatabase.NemoStatData beforeData = NemoStatGetter.GetNemoStatData(nemoId);
        NemoInfoDatabase.NemoStatData afterData = NemoStatGetter.GetNemoStatData(nemoId, level, grade + 1);

        int defaultGrade = nemoInfoDatabase.GetNemoInfo(nemoId).grade;
        int addGrade = userNemoDB.GetNemoGrade(nemoId) - defaultGrade;
    }

    public void OnUpgrade()
    {
        if (IsAwakeningMode) { OnClickAwaken(); return; }
        popupAgent.ShowYesOrNo("진급하시겠습니까?", GradeUp, null);
    }
    
    private void GradeUp()
    {
        if(nemoId == 0)
        {
            return;
        }
        ItemArgs decorationCost = GetUseDecorationCost();
        int reqPic = nemoInfoDatabase.GetReqPieceForGradeUp(nemoId, grade);
        if(!userNemoDB.IsCanGradeUp(nemoId))
        {
            return;
        }
        int disCountPic = reqPic - (int)decorationCost.value;
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(decorationCost.id, -decorationCost.value);
        userNemoDB.AddPeice(nemoId, -disCountPic);
        userNemoDB.AddGrade(nemoId);
        
        SetStatGroup();
        SetNemo(nemoId);

        RestoreButton();
        ApplyAwakeningMode();
        EventBroadcaster.Broadcast(new PlaySFX(101, UnityEngine.Vector2.zero));
    }

    public int GetDecorationCost()
    {
        int reqPic = nemoInfoDatabase.GetReqPieceForGradeUp(nemoId, grade);
        int nowPiece = userNemoDB.GetNemoPiece(nemoId);

        if(nowPiece < reqPic)
        {
            return reqPic - nowPiece;
        }
        return 0;
    }

    public void RestoreButton()
    {
        bool isEnable = userNemoDB.IsCanGradeUp(nemoId);
        gradeUpButton.interactable = isEnable;

        ItemArgs decorationCost = GetUseDecorationCost();
        decorationIcon.gameObject.SetActive(decorationCost.value > 0);
        decorationIcon.SetItem(decorationCost);
    }

    public ItemArgs GetUseDecorationCost()
    {
        int target = userNemoDB.GetDecorationIdToGrade(grade);
        if(target == 0)
        {
            return new ItemArgs(0, 0);
        }
        int decoractionCost = GetDecorationCost();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        int nowDecoration = (int)itemsDB.GetItem(target).value;
        int useDecoration = nowDecoration >= decoractionCost ? decoractionCost : 0;

        return new ItemArgs(target, useDecoration);
    }
}
