using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class ArtifactGachaInfoPanel : MonoBehaviour
{
    [SerializeField] private int id;
    [SerializeField] private SlicedFilledImage progressImage;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI nextLevelCountText;

    [SerializeField] private ArtifactImageIcon artifactImageIcon;
    [SerializeField] private Button levelRewardButton;

    private ArtifactCollectionDB.ArtifactGachaData nowData;
    private ArtifactCollectionInfoDatabase artifactCollectionInfoDatabase;

    public void Start()
    {
        ArtifactCollectionDB artifactCollectionDB = DatabaseCenter.Get<ArtifactCollectionDB>();
        artifactCollectionInfoDatabase = DatabaseCenter.Get<ArtifactCollectionInfoDatabase>();
        SetData(artifactCollectionDB.GetArtifactGachaData(id));

        artifactCollectionDB.OnChangeGachaCount.Subscribe(gachaId =>
        {
            if(gachaId == id)
            {
                SetData(artifactCollectionDB.GetArtifactGachaData(id));
            }
        }).AddTo(this);
    }

    public void SetData(ArtifactCollectionDB.ArtifactGachaData data)
    {
        nowData = data;
        float progress = 0;
        int nextLevelCount = 0;
        int level = nowData.GetLevel(out progress, out nextLevelCount);

        nextLevelCountText.text = nowData.spawnCount + "/" + nextLevelCount.ToString();

        progressImage.fillAmount = progress;
        levelText.text = level.ToString();

        SetArtifactIcon(data);

    }

    public void SetArtifactIcon(ArtifactCollectionDB.ArtifactGachaData data)
    {
        int level = data.claimedReward + 1;
        
        ArtifactCollectionInfoDatabase.ArtifactGachaInfo gachaInfo = artifactCollectionInfoDatabase.GetArtifactGachaInfo(level);
        artifactImageIcon.SetId(gachaInfo.levelUpBonus, EnchantType.None);

        levelRewardButton.interactable = IsCanClaimLevelReward(data);
    }

    public bool IsCanClaimLevelReward(ArtifactCollectionDB.ArtifactGachaData data)
    {
        float progress = 0;
        int nextLevelCount = 0;
        int nowLevel = nowData.GetLevel(out progress, out nextLevelCount);

        if(nowLevel > (data.claimedReward + 1))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void OnClaimReward()
    {
        if(IsCanClaimLevelReward(nowData) == false)
        {
            return;
        }
        int targetLevel = nowData.claimedReward + 1;
        ArtifactCollectionInfoDatabase.ArtifactGachaInfo gachaInfo = artifactCollectionInfoDatabase.GetArtifactGachaInfo(targetLevel);
        if(gachaInfo == null)
        {
            return;
        }

        int id = gachaInfo.levelUpBonus;

        ArtifactCollectionDB artifactCollectionDB = DatabaseCenter.Get<ArtifactCollectionDB>();
        artifactCollectionDB.AddArtifacts(new int[] {id});
        artifactCollectionDB.ClaimReward(nowData.id);

        SetArtifactIcon(nowData);
    }
}
