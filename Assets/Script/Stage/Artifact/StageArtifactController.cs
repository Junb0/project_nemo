using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class StageArtifact
{
    protected int id;
    protected Namo targetNamo;
    public StageArtifact(int id, Namo namo)
    {
        this.id = id;
        this.targetNamo = namo;
    }
    public abstract void ApplyArtifact();
}

public class AttackPowerUpArtifact : StageArtifact
{
    private float attackPowerUpPer = 0.5f;

    public AttackPowerUpArtifact(int id, Namo namo, float attackPowerUpPer) : base(id, namo)
    {
        this.attackPowerUpPer = attackPowerUpPer;
    }

    public override void ApplyArtifact()
    {
        //targetNamo.AddPlusDamage(attackPowerUpPer);
    }
}

public class StageArtifactController : MonoBehaviour
{
    [SerializeField] private NamoDeckCreate namoDeckCreate;

    private Dictionary<int, StageArtifact> nowArtifact = new Dictionary<int, StageArtifact>();

    public void GetArtifact(int id)
    {
        if(nowArtifact.ContainsKey(id))
        {
            nowArtifact[id].ApplyArtifact();
        }
        else
        {
            StageArtifact artifact = GetFactory(id, namoDeckCreate.CreatedNamoList[Random.Range(0, namoDeckCreate.CreatedNamoList.Count)]);
            if(artifact != null)
            {
                nowArtifact.Add(id, artifact);
                artifact.ApplyArtifact();
            }
        }
    }

    private StageArtifact GetFactory(int id, Namo namo)
    {
        switch (id)
        {
            case 100:
                return new AttackPowerUpArtifact(100, namo, 0.5f);
            default:
                return null;
        }
    }
}
