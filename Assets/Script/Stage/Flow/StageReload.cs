using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class StageReload: MonoBehaviour
{

    private int blessingReloadCount = 3;
    private int artifactReloadCount = 6;

    public int GetBlessingReloadCount()
    {
        return blessingReloadCount;
    }
    public int GetArtifactReloadCount()
    {
        return artifactReloadCount;
    }
    public void SetBlessingReloadCount(int count)
    {
        blessingReloadCount = count;
    }
    public void SetArtifactReloadCount(int count)
    {
        artifactReloadCount = count;
    }
    public void AddBlessingReloadCount(int count)
    {
        blessingReloadCount += count;
    }
    public void AddArtifactReloadCount(int count)
    {
        artifactReloadCount += count;
    }
    public void Init()
    {
        blessingReloadCount = 3;
        artifactReloadCount = 6;
    }

}
