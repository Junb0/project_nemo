using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public struct TraitListInput
{
    public int maxLevel;
}
public abstract class TraitList
{
    protected int level;
    protected int maxLevel;
    protected int id;
    protected float damageMultiplier = 1f;
    public float DamageMultiplier => damageMultiplier;

    public void SetDamageMultiplier(float value)
    {
        damageMultiplier = value;
    }
    
    public virtual void LevelUp()
    {
        if(level >= maxLevel) return;
        level++;
        Effect(level);
    }
    public abstract void Effect(int level);
    public int GetTransfromCount(Transform t)
    {
        var activeChildren = new List<Transform>();
        for (int i = 0; i < t.childCount; i++) {
        var child = t.GetChild(i);
        if (child.gameObject.activeSelf) {
            activeChildren.Add(child);
        }
        }
        return activeChildren.Count;
    }
    public Transform GetRandomTransform(Transform t)
    {
        var activeChildren = new List<Transform>();
        for (int i = 0; i < t.childCount; i++) {
        var child = t.GetChild(i);
        if (child.gameObject.activeSelf) {
            activeChildren.Add(child);
        }
    }

    if (activeChildren.Count == 0) {
        return null; // 다음 프레임까지 대기 후 재시도
        
    }

    var selected = activeChildren[Random.Range(0, activeChildren.Count)];
    return selected;
    }
}

