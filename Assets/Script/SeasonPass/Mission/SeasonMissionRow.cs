using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class SeasonMissionRow : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private TextMeshProUGUI progressText;
    // [SerializeField] private SlicedFilledImage progressSlider;
    [SerializeField] private Button rewardButton;

    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite disableSprite;

    [SerializeField] private GameObject clearImage;

    private SeasonPassMissionInfoDatabase.SeasonPassMissionInfoData seasonPassMissionInfoData;
    private System.IDisposable restoreCountDisposable = null;

    private int passID = 0;
    private int missionID = 0;

    public void SetMissionData(int passID, int missionID)
    {
        this.passID = passID;
        this.missionID = missionID;

        SeasonPassMissionInfoDatabase seasonPassMissionInfoDatabase = DatabaseCenter.Get<SeasonPassMissionInfoDatabase>();
        SeasonPassMissionDB seasonPassMissionDB = DatabaseCenter.Get<SeasonPassMissionDB>();

        seasonPassMissionInfoData
            = seasonPassMissionInfoDatabase.GetSeasonPassMissionInfo(passID, missionID);
        
        SeasonPassMissionDB.SeasonPassMissionData missionUserData = seasonPassMissionDB.GetMissionData(passID, missionID);

        float progress = (float)missionUserData.count / seasonPassMissionInfoData.count;
        titleText.text = seasonPassMissionInfoData.name;
        rewardText.text = seasonPassMissionInfoData.reward.ToString();
        progressText.text = string.Format("({0}/{1})", missionUserData.count, seasonPassMissionInfoData.count);
        // progressSlider.fillAmount = progress;

        rewardButton.interactable = progress >= 1 && !missionUserData.isReward;
        rewardButton.image.sprite = rewardButton.interactable ? activeSprite : disableSprite;

        if(rewardButton.interactable)
        {
            rewardButton.transform.SetAsFirstSibling();
        }
        
        if(restoreCountDisposable == null)
        {
            restoreCountDisposable = seasonPassMissionDB.OnAddMissionCountSubject
                .Where(type => type == seasonPassMissionInfoData.missionType)
                .Subscribe(_ => RestoreCountUI());
        }
        clearImage.gameObject.SetActive(missionUserData.isReward);
    }

    private void RestoreCountUI()
    {
        SetMissionData(passID, missionID);
    }

    public void OnClear()
    {
        SeasonPassDB seasonPassDB = DatabaseCenter.Get<SeasonPassDB>();
        seasonPassDB.AddPoint(passID, seasonPassMissionInfoData.reward);
        SeasonPassMissionDB seasonPassMissionDB = DatabaseCenter.Get<SeasonPassMissionDB>();
        seasonPassMissionDB.SetReward(passID, missionID);

        transform.SetAsLastSibling();

        RestoreCountUI();
    }
}
