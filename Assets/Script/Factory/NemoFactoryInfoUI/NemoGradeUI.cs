using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;

public class NemoGradeUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nemoName;
    [SerializeField] private DisplayUnitElement nemoIcon;
    [SerializeField] private TextMeshProUGUI gradeText;
    private System.IDisposable levelSimulationDisposable;

    private NemoInfoDatabase nemoInfoDatabase;
    private UserNemoDB userNemoDB;
 
    private int nemoId = 0;
    private int grade = 0;
    private int level = 0;

    [SerializeField] private StatTextGroup statTextGroup;

    [SerializeField] private Star beforeStar;
    [SerializeField] private Star afterStar;

    [SerializeField] private TextMeshProUGUI beforePowerText;
    [SerializeField] private TextMeshProUGUI afterPowerText;

    [SerializeField] private Button gradeUpButton;

    public void SetGrade(int nemoId, int _grade)
    {
        nemoIcon.SetId(nemoId);
        nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        this.nemoId = nemoId;
        this.grade = _grade;
        this.level = userNemoDB.GetLevel(nemoId);

        int reqPiece = nemoInfoDatabase.GetReqPieceForGradeUp(nemoId, grade);

        gradeText.text = userNemoDB.GetNemoPiece(nemoId).ToString() + " / " + reqPiece.ToString();
        nemoName.text = nemoInfoDatabase.GetNemoInfo(nemoId).name;

        SetStatGroup();
        RestoreButton();
    }
    

    public void SetStatGroup()
    {
        NemoInfoDatabase.NemoStatData beforeData = NemoStatGetter.GetNemoStatData(nemoId);
        NemoInfoDatabase.NemoStatData afterData = NemoStatGetter.GetNemoStatData(nemoId, level, grade + 1);

        statTextGroup.SetStat(beforeData, afterData - beforeData);

        int defaultGrade = nemoInfoDatabase.GetNemoInfo(nemoId).grade;
        int addGrade = userNemoDB.GetNemoGrade(nemoId) - defaultGrade;

        beforeStar.SetStar(defaultGrade, addGrade);
        afterStar.SetStar(defaultGrade, addGrade + 1);

        int beforePower = NemoStatGetter.GetTotalPower(beforeData,nemoId);
        int afterPower = NemoStatGetter.GetTotalPower(afterData,nemoId);

        beforePowerText.text = beforePower.ToString();
        afterPowerText.text = afterPower.ToString();
    }

    public void OnUpgrade()
    {
        if(nemoId == 0)
        {
            return;
        }
        int reqPic = nemoInfoDatabase.GetReqPieceForGradeUp(nemoId, grade);
        if(userNemoDB.GetNemoPiece(nemoId) < reqPic)
        {
            return;
        }
        userNemoDB.AddPeice(nemoId, -reqPic);
        userNemoDB.AddGrade(nemoId);
        
        SetStatGroup();
        SetGrade(nemoId, grade+1);

        RestoreButton();
    }

    public void RestoreButton()
    {
        int reqPic = nemoInfoDatabase.GetReqPieceForGradeUp(nemoId, grade);
        bool isEnable = userNemoDB.GetNemoPiece(nemoId) >= reqPic;
        gradeUpButton.interactable = isEnable;
    }
}
