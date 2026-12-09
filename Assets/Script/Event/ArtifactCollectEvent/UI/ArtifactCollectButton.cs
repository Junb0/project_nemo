using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Linq;

public class ArtifactCollectButton : MonoBehaviour
{
    [SerializeField] private Image image;

    [SerializeField] private Button artifactCollectButton;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private GameObject lockObject;

    [SerializeField] private RedDot redDot;

    private ArtifactCollectEventSystem _artifactCollectEventSystem;
    private int artifactId;
    public void SetArtifact(ArtifactInfoDB.Artifact artifact, ArtifactCollectEventSystem artifactCollectEventSystem)
    {
        artifactId = artifact.id;
        _artifactCollectEventSystem = artifactCollectEventSystem;
        if(artifact.id == 0)
        {
            image.gameObject.SetActive(false);
            artifactCollectButton.interactable = false;
        }
        else
        {
            nameText.text = artifact.name;
            image.gameObject.SetActive(true);
            image.sprite = AddressableLoader.GetSprite($"Artifact/Sprite{artifact.id}");

            SetButton();
        }

        redDot.SetPath(ArtifactCollectEventSystem.REDDOT_KEY + GetKeyWordByArtifactId(artifact.id) + "/" + artifact.id);
    }

    public int GetKeyWordByArtifactId(int artifactId)
    {
        ArtifactInfoDB artifactInfoDatabase = DatabaseCenter.Get<ArtifactInfoDB>();

        if(artifactInfoDatabase.ArtifactDic.ContainsKey(artifactId))
        {
            ArtifactInfoDB.Artifact artifact = artifactInfoDatabase.ArtifactDic[artifactId];

            for(int i = 0; i < artifact.keywords.Count; ++i)
            {
                if(ArtifactCollectEventSystem.TARGET_ARTIFACT_KEYWORDS.Contains(artifact.keywords[i].keyword))
                {
                    return artifact.keywords[i].keyword;
                }
            }
        }

        return -1;
    }


    public void SetButton()
    {
        if(artifactId != 0)
        {
            ArtifactCollectEventSystem.ArtifactType artifactType = _artifactCollectEventSystem.GetArtifactStateType(artifactId);
            artifactCollectButton.interactable = artifactType == ArtifactCollectEventSystem.ArtifactType.Collect;
            lockObject.SetActive(artifactType == ArtifactCollectEventSystem.ArtifactType.None);
        }
    }

    public void OnClickCollectButton()
    {
        _artifactCollectEventSystem.ApplyArtifact(artifactId);
        SetButton();
    }
}
