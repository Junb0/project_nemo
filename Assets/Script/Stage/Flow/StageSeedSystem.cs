using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System;

public class StageSeedSystem : MonoBehaviour
{
    public static System.Random random;
    public static int seed;
    public static int count;
    public static void InitSeed()
    {
        count = 0;
        seed = System.DateTime.Now.Millisecond;
        random = new System.Random(seed);
    }
    public static void SetSeed(int seed, int count)
    {
        StageSeedSystem.count = count;
        StageSeedSystem.seed = seed;
        random = new System.Random(seed);

        for (int i = 0; i < count; ++i)
            random.Next(); // 상태 재현용 skip
    }
    public static int RandomInt(int min, int max)
    {
        count++;
        int result = random.Next(min, max);
        return result;
    }
    public static float RandomF(float min, float max)
    {
        count++;
        return (float)random.NextDouble() * (max - min) + min;
    }
    public static int GetCount()
    {
        return count;
    }
    public static int GetSeed()
    {
        return seed;
    }
}