using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class StageScroll
{
    protected int id;
    public StageScroll(int id)
    {
        this.id = id;
    }
    public abstract void DoScroll();
}

public class HealScroll : StageScroll
{
    private NamoDeckCreate namoDeckCreate;
    private float healPer = 0.5f;

    public HealScroll(int id, NamoDeckCreate namoDeckCreate, float healPer) : base(id)
    {
        this.namoDeckCreate = namoDeckCreate;
        this.healPer = healPer;
    }

    public override void DoScroll()
    {
        Namo[] namos = namoDeckCreate.CreatedNamoList.ToArray();

        foreach (Namo namo in namos)
        {
            namo.SetHp(namo.GetHp() + namo.GetHpm() * healPer);
        }
    }
}

public class StageScrollController : MonoBehaviour
{
    [SerializeField] private NamoDeckCreate namoDeckCreate;
    [SerializeField] private StageTraitController stageTraitController;

    private Dictionary<int, StageScroll> stageScrolls = new Dictionary<int, StageScroll>();
    
    public void Awake()
    {
        stageScrolls.Add(300, new HealScroll(300, namoDeckCreate, 0.5f));
    }

    public void UseScroll(int id)
    {
        if (stageScrolls.ContainsKey(id))
        {
            stageScrolls[id].DoScroll();
        }
    }
}
