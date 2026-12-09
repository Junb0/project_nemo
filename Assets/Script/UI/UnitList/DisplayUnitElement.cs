using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;
using DG.Tweening;

public class DisplayUnitElement : MonoBehaviour
{
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private Star star;

    [SerializeField] private Image background;

    [SerializeField] private TextMeshProUGUI nameText;

    [SerializeField] private TextMeshProUGUI pieceText;
    [SerializeField] private SlicedFilledImage decorationSlice;
    [SerializeField] private SlicedFilledImage pieceSlice;

    [SerializeField] private GameObject peieceUpgradeArrow;

    [SerializeField] private Button button;
    [SerializeField] private RedDot levelUpRedDot;

    private int id;
    public int ID
    {
        get { return id; }
    }

    public Subject<int> OnClickSubject = new Subject<int>();

    public void Start()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.OnChangeGradeData.Subscribe((id) =>
        {
            if (this.id == id)
            {
                SetId(id);
            }
        }).AddTo(this);

        userNemoDB.OnChangeLevelData.Subscribe((id) =>
        {
            if (this.id == id)
            {
                // SetId(id);
                nemoIcon.SetId(id);
            }
        }).AddTo(this);   
    }

    public void SetId(int id)
    {
        this.id = id;
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfoData = nemoInfoDatabase.GetNemoInfo(id);

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        if(levelUpRedDot != null)
            levelUpRedDot.SetPath(UserNemoDB.NemoLevelUpRedDot + id);
        nemoIcon.SetId(id);
        int grade = userNemoDB.GetNemoGrade(id);
        star.SetNemo(id);
        
        int backgroundId = grade - 1 >= 5 ? 4 : grade - 1;
        background.sprite = AddressableLoader.GetSprite("Nemo/Grade/" + backgroundId);
        nameText.text = nemoInfoData.name;

        userNemoDB.OnChangeGradeData.Subscribe((id) =>
        {
            if (id == nemoInfoData.id)
            {
                star.SetNemo(this.id);
            }
        }).AddTo(this);
    
        if(pieceText != null)
        {
            SetPieceText();
            userNemoDB.OnNemoPeiceChanged.Subscribe((id) =>
            {
                if (id == nemoInfoData.id)
                {
                    SetPieceText();
                }
            }).AddTo(this);
        }
    }

    public void SetPieceText()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        int grade = userNemoDB.GetNemoGrade(id);
        NemoInfoDatabase.NemoGradeData nemoGradeData = nemoInfoDatabase.GetNemoGradeData(grade);
        int reqPiece = nemoInfoDatabase.GetReqPieceForGradeUp(id, grade);

        bool isMaxGrade = grade >= UserNemoDB.MAX_GRADE;

        ItemArgs deco = userNemoDB.GetTargetDecoItem(id);
        if(isMaxGrade)
        {
            pieceText.text = userNemoDB.GetNemoData(id).piece.ToString();
            pieceSlice.fillAmount = 0f;
            decorationSlice.fillAmount = 0;
        }
        else
        {
            pieceText.text = userNemoDB.GetNemoData(id).piece.ToString() + "/" + reqPiece.ToString();
            pieceSlice.fillAmount = (float)userNemoDB.GetNemoData(id).piece / reqPiece;
            decorationSlice.fillAmount = (float)((int)deco.value + userNemoDB.GetNemoData(id).piece) / reqPiece;
        }
        SetPeieceUpgradeArrow(userNemoDB.GetNemoData(id).piece >= reqPiece && grade < 10);
    }

    public void OnClick()
    {
        OnClickSubject.OnNext(id);
    }

    public void SetPeieceUpgradeArrow(bool isShow)
    {
        peieceUpgradeArrow.SetActive(isShow);

        peieceUpgradeArrow.transform.DOKill();

        if(isShow)
        {
            peieceUpgradeArrow.transform.localPosition = Vector3.zero;
            peieceUpgradeArrow.transform.DOLocalMoveY(8f, 0.3f).SetEase(Ease.OutCirc).SetLoops(-1, LoopType.Yoyo);
        }
    }

    public void SetHasNemo(bool hasNemo)
    {
        nemoIcon.IconImage.color = hasNemo ? Color.white : Color.gray;
        button.image.color = hasNemo ? Color.white : Color.gray;
        // button.interactable = hasNemo;
    }
}
