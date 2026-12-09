using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UniRx;

public class ArtifactCollectPopup : MonoBehaviour
{
    [SerializeField] private ArtifactCollectButton[] artifactCollectButtons;
    [SerializeField] private ArtifactCollectPopupTag[] tagButtons;

    [Inject] private ArtifactCollectEventSystem _artifactCollectEventSystem;


    private ArtifactInfoDB.Artifact[] artifacts;

    private Dictionary<int, List<ArtifactInfoDB.Artifact>> artifactByKeyword 
        = new Dictionary<int, List<ArtifactInfoDB.Artifact>>();

    private int nowTag = 0;

    public void Start()
    {
        LoadArtifacts();
        SetTag(0);
        for(int i = 0; i < tagButtons.Length; ++i)
        {
            int index = i;
            tagButtons[i].TagButton.onClick.AddListener(() => SetTag(index));

            if(i < ArtifactCollectEventSystem.TARGET_ARTIFACT_KEYWORDS.Length)
            {
                tagButtons[i].gameObject.SetActive(true);
                tagButtons[i].SetKeyWorld(ArtifactCollectEventSystem.TARGET_ARTIFACT_KEYWORDS[i]);
            }
            else
            {
                tagButtons[i].gameObject.SetActive(false);
            }
        }
    }

    public void LoadArtifacts()
    {
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();

        artifacts = artifactInfoDB.ArtifactDic.Values.ToArray();
        
        for(int i = 0; i < artifacts.Length; ++i)
        {
            for(int ij = 0; ij < artifacts[i].keywords.Count; ++ij)
            {
                if(ArtifactCollectEventSystem.TARGET_ARTIFACT_KEYWORDS.Contains(artifacts[i].keywords[ij].keyword))
                {
                    if(!artifactByKeyword.ContainsKey(artifacts[i].keywords[ij].keyword))
                    {
                        artifactByKeyword[artifacts[i].keywords[ij].keyword] = new List<ArtifactInfoDB.Artifact>();
                    }
                    artifactByKeyword[artifacts[i].keywords[ij].keyword].Add(artifacts[i]);
                }
            }
        }
    }

    public void SetTag(int tag)
    {
        nowTag = tag;
        for(int i = 0; i < artifactCollectButtons.Length; ++i)
        {
            if(i < artifactByKeyword[ArtifactCollectEventSystem.TARGET_ARTIFACT_KEYWORDS[nowTag]].Count)
            {
                artifactCollectButtons[i].SetArtifact(artifactByKeyword[ArtifactCollectEventSystem.TARGET_ARTIFACT_KEYWORDS[nowTag]][i],
                    _artifactCollectEventSystem);
                artifactCollectButtons[i].gameObject.SetActive(true);
            }
            else
            {
                // artifactCollectButtons[i].SetArtifact(new ArtifactInfoDB.Artifact { id = 0 });
                artifactCollectButtons[i].gameObject.SetActive(false);
            }
        }

        for(int i = 0; i < tagButtons.Length; ++i)
        {
            tagButtons[i].SetSelected(i == nowTag);
        }
    }
}
