using TMPro;
using UnityEngine;
using Zenject;
using UniRx;

public class NemoCollectStarGuage : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nowStarText;
    [SerializeField] private TextMeshProUGUI nextStarText;
    [SerializeField] private SlicedFilledImage starGuageImage;
    [SerializeField] private TextMeshProUGUI totalStarText;
    [SerializeField] private TextMeshProUGUI totalValueText;

    public void Start()
    {
        NemoCollectDB nemoCollectDB = DatabaseCenter.Get<NemoCollectDB>();
        int nowStar = nemoCollectDB.GetAllNemoStar();
        SetStarGuage(nowStar);

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.OnChangeGradeData.Subscribe(_ =>
        {
            int updatedStar = nemoCollectDB.GetAllNemoStar();
            SetStarGuage(updatedStar);
        }).AddTo(this);
    }

    public void SetStarGuage(int nowStar)
    {
        NemoCollectDB nemoCollectDB = DatabaseCenter.Get<NemoCollectDB>();
        nowStarText.text = ((nowStar / 10) * 10).ToString();
        nextStarText.text = ((nowStar / 10) * 10 + 10).ToString();
        totalStarText.text = nemoCollectDB.GetAllNemoStar().ToString();
        totalValueText.text = string.Format("+공격력, 체력 {0}%", nemoCollectDB.GetTotalStarValue());
        starGuageImage.fillAmount = (nowStar % 10) * 0.1f;
    }
}
