using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class ArtifactCollectionIcon : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Image background;
    [SerializeField] private SlicedFilledImage gauge;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI pieceText;
    private ArtifactCollectionDB.ArtifactCollectionData artifactCollectionData;

    [SerializeField] private GameObject lockImage;

    public void Start()
    {
        ArtifactCollectionDB artifactCollectionDB = DatabaseCenter.Get<ArtifactCollectionDB>();

        artifactCollectionDB.OnChangePeiece.Where(x => artifactCollectionData != null ).Subscribe(id =>
        {
            if (id == artifactCollectionData.id)
            {
                UpdateUI();
            }
        }).AddTo(this);

        artifactCollectionDB.OnChangeLevel.Where(x => artifactCollectionData != null).Subscribe(id =>
        {
            if (id == artifactCollectionData.id)
            {
                UpdateUI();
            }
        }).AddTo(this);
    }

    public void Init(ArtifactCollectionDB.ArtifactCollectionData artifactCollectionData)
    {
        this.artifactCollectionData = artifactCollectionData;

        ArtifactInfoDB.Artifact artifact = DatabaseCenter.Get<ArtifactInfoDB>().ArtifactDic[artifactCollectionData.id];
        background.sprite = AddressableLoader.GetSprite("ArtifactBack/" + artifact.grade);

        UpdateUI();
    }

    public void UpdateUI()
    {
        ArtifactCollectionInfoDatabase artifactCollectionInfoDatabase = DatabaseCenter.Get<ArtifactCollectionInfoDatabase>();
        ArtifactCollectionInfoDatabase.ArtifactGradeInfo gradeInfo = artifactCollectionInfoDatabase.GetArtifactGradeInfoToId(artifactCollectionData.id);
        ArtifactCollectionInfoDatabase.ArtifactLevelInfo levelInfo = artifactCollectionInfoDatabase.GetArtifactLevelInfo(artifactCollectionData.level);
        ArtifactInfoDB.Artifact artifact = DatabaseCenter.Get<ArtifactInfoDB>().ArtifactDic[artifactCollectionData.id];
        image.sprite = AddressableLoader.GetSprite("Artifact/Sprite" + (artifact.id));
        gauge.fillAmount = (float)artifactCollectionData.peiece / levelInfo.reqPiece;
        nameText.text = artifact.name;
        levelText.text = artifactCollectionData.level.ToString();
        pieceText.text = artifactCollectionData.peiece.ToString() + "/" + levelInfo.reqPiece.ToString();

        lockImage.SetActive(0 == artifactCollectionData.level);
    }
}
