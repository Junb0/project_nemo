using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArtifactCollectionStatPopup : MonoBehaviour
{
    private ArtifactCollectionDB.ArtifactCollectionData artifactCollectionData;
    [SerializeField] private ArtifactPopupText artifactPopupText;

    public void Init(ArtifactCollectionDB.ArtifactCollectionData artifactCollectionData)
    {
        this.artifactCollectionData = artifactCollectionData;

        ArtifactInfoDB.Artifact artifact = DatabaseCenter.Get<ArtifactInfoDB>().ArtifactDic[artifactCollectionData.id];
        //artifactPopupText.SetArtifact(artifact);
    }
}
