using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;
using CodeStage.AntiCheat;
using CodeStage.AntiCheat.Storage;

public enum GraphicType
{
    ExpansionEffect,
    DamageEffect,
}
public class GraphicSystemDB : WritableDatabase, IDatabaseLoad
{




    public bool expansionEffect;
    public bool damageEffect;
    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get { return progress; }
        set { progress = value; }
    }


    public void Set(GraphicType graphicSystem, bool value)
    {
        if (graphicSystem == GraphicType.DamageEffect)
            damageEffect = value;
        else if (graphicSystem == GraphicType.ExpansionEffect)
            expansionEffect = value;
        ObscuredPrefs.Set<bool>(nameof(damageEffect), damageEffect);
        ObscuredPrefs.Set<bool>(nameof(expansionEffect), expansionEffect);
    }
    public bool Get(GraphicType graphicSystem)
    {
        if (graphicSystem == GraphicType.DamageEffect)
            return damageEffect;
        else if (graphicSystem == GraphicType.ExpansionEffect)
            return expansionEffect;
        return false;
    }


    public GraphicSystemDB()
    {
        expansionEffect = ObscuredPrefs.Get<bool>(nameof(expansionEffect), true);
        damageEffect = ObscuredPrefs.Get<bool>(nameof(damageEffect), true);

    }


    public override void Load()
    {

    }

    public override void Save()
    {

    }

}
