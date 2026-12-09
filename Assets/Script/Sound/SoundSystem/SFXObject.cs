using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SFXObject")]
public class SFXObject : ScriptableObject
{
    public int id;
    public AudioClip clip;
    public float maxDistance = 5;
    [Range(0, 1f)] public float volume = 1f;
}
