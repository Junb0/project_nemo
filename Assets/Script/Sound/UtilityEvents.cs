using System.Collections.Generic;
using UnityEngine;

public struct PlayFX
{
    public int effectId;
    public Vector3 position;
    public Transform parent;
    public bool includeSFX;

    public PlayFX(int id, Vector3 position, Transform parent = null)
    {
        this.effectId = id;
        this.position = position;
        this.parent = parent;
        this.includeSFX = true;
    }
    
    public PlayFX(int id, bool includeSfx, Vector3 position, Transform parent = null)
    {
        this.effectId = id;
        this.position = position;
        this.parent = parent;
        this.includeSFX = includeSfx;
    }
}

public struct PlaySFX
{
    public int sfxId;
    public Vector3 position;
    public Transform parent;
    
    public PlaySFX(int id, Vector3 position, Transform parent = null)
    {
        this.sfxId = id;
        this.position = position;
        this.parent = parent;
    }

    public PlaySFX(List<int> ids, Vector3 position, Transform parent = null)
    {
        if (ids.Count > 0) this.sfxId = ids[Random.Range(0, ids.Count)];
        else this.sfxId = -1;
        this.position = position;
        this.parent = parent;
    }
}
public struct PlayBGM
{
    public int bgmId;
    public PlayBGM(int id)
    {
        bgmId = id;
    }
}