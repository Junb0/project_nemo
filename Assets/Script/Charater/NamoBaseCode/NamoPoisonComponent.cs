using System.Collections.Generic;
using UnityEngine;

class PoisonQueue
{
    private float[] ticks;

    public PoisonQueue(int size)
    {
        ticks = new float[size];
    }

    public void AddPoison(float value)
    {
        for (int i = 0; i < ticks.Length; i++)
        {
            ticks[i] += value / ticks.Length;
        }
    }

    public float Tick()
    {
        float damage = ticks[0];

        // shift
        for (int i = 1; i < ticks.Length; i++)
        {
            ticks[i - 1] = ticks[i];
        }

        ticks[ticks.Length - 1] = 0;

        return damage;
    }
}
public class PoisonComponent
{
    private PoisonQueue poisonQueue = new PoisonQueue(4);
    private Namo owner;
    private float timer;
    public PoisonComponent(Namo namo)
    {
        owner = namo;
    }
    public void Clear()
    {
        poisonQueue = new PoisonQueue(4);
        timer = 0;
    }

    public void AddPoison(float damage)
    {
        poisonQueue.AddPoison(damage);
    }

    public void Update(float deltaTime)
    {
        timer += deltaTime;
        if(timer >= 1f)
        {
            timer -= 1f;
        }
        else
        {
            return;
        }
        // 1초마다 실행된다고 가정
        float damage = poisonQueue.Tick();

        if (damage > 0)
        {
            owner.GetDamage(damage,0,0,null,100,AttType.Poison);
        }
    }
}