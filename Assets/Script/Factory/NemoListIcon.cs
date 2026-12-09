using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class NemoListIcon : NemoIcon
{
    [SerializeField] private Star star;
    
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI pieceText;
    [SerializeField] private SlicedFilledImage slicedFilledImage;
    private CompositeDisposable compositeDisposable = new CompositeDisposable();
    public override void SetId(int id, bool isCallEvent = true, bool isUpdate = true)
    {
        base.SetId(id, isCallEvent);
        
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        UserNemoDB.NemoData nemoData = userNemoDB.GetNemoData(id);
        int level = userNemoDB.GetLevel(id);
        int nowPiece = nemoData.piece;
        int maxPiece = 10;
        nameText.text = nemoInfoDatabase.GetNemoInfo(id).name;
        levelText.text = "Lv." + level;
        
        star.SetNemo(id);

        pieceText.text = nowPiece + "/" + maxPiece;
        slicedFilledImage.fillAmount = (float)nowPiece / maxPiece;

        compositeDisposable.Clear();
        compositeDisposable.Add(userNemoDB.OnChangeLevelData.Subscribe(data =>
        {
            if (data == id)
            {
                UserNemoDB.NemoData nemoData = userNemoDB.GetNemoData(id);
                int nemoLevel = userNemoDB.GetLevel(id);
                levelText.text = "Lv." + nemoLevel;
            }
        }));
    }
}
