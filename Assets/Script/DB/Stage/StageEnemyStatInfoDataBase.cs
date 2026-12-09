using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;



public class EnemyStat
{
    public float hp;
    public float attack;
}

public abstract class StageEnemyStatDatabase : Database
{
    protected Dictionary<(int world, int stage), EnemyStat> enemyStats
        = new Dictionary<(int, int), EnemyStat>();

    protected abstract string ResourcePath { get; }

    protected StageEnemyStatDatabase()
    {
        var table = ReadResource(ResourcePath);

        for (int i = 0; i < table.Count; i++)
        {
            int w = GetInt(table[i], "world");
            int s = GetInt(table[i], "stage");

            enemyStats[(w, s)] = new EnemyStat
            {
                hp = GetFloat(table[i], "enemy_hp"),
                attack = GetFloat(table[i], "enemy_attack")
            };
        }
    }

    public EnemyStat GetEnemyStat(int world, int stage)
    {
        if (enemyStats.TryGetValue((world, stage), out var stat))
            return stat;

        Debug.LogError($"No enemy stat data: world {world}, stage {stage}");
        return null;
    }
}

public class NormalEnemyStatDatabase : StageEnemyStatDatabase
{
    protected override string ResourcePath
        => "Stage/StageEnemyStatInfoDatabase";
}

public class HardEnemyStatDatabase : StageEnemyStatDatabase
{
    protected override string ResourcePath
        => "Stage/StageEnemyStatInfoDatabase/Hard";
}

public class AnotherEnemyStatDatabase : StageEnemyStatDatabase
{

    protected override string ResourcePath
        => "Stage/StageEnemyStatInfoDatabase/Another";

}
