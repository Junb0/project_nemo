using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ArtifactCollectionPopup : MonoBehaviour
{
    [SerializeField] private ArtifactCollectionIcon artifactCollectionIconPrefab;
    [SerializeField] private Transform content;

    public void Start()
    {
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        ArtifactCollectionDB artifactCollectionDB = DatabaseCenter.Get<ArtifactCollectionDB>();

        ArtifactInfoDB.Artifact[] artifacts = artifactInfoDB.ArtifactDic.Values.ToArray();

        artifacts = artifacts.OrderBy(x => x.grade).ThenBy(x => x.id).ToArray();

        foreach (var artifactInfo in artifacts)
        {
            ArtifactCollectionIcon artifactCollectionIcon = ObjectPool.Spawn(artifactCollectionIconPrefab, content);
            artifactCollectionIcon.transform.localScale = Vector3.one;
            artifactCollectionIcon.Init(artifactCollectionDB.GetArtifactCollectionData(artifactInfo.id));
        }
    }

    public void OnAutoLevelUp()
    {
        ArtifactCollectionDB artifactCollectionDB = DatabaseCenter.Get<ArtifactCollectionDB>();
        artifactCollectionDB.AutoLevelUp();
    }
}
