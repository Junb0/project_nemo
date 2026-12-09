using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;

public class BingoEventPatternSystem
{
    public enum BingoEventPattern
    {
        Row = 1,
        Column = 2,
        Cross = 3,
        X = 4,
    }

    public BingoEventSystem bingoEventSystem;

    private static int previewCount = 5;

    public Subject<int> OnUsePattern = new Subject<int>();

    public BingoEventPatternSystem(BingoEventSystem bingoEventSystem)
    {
        this.bingoEventSystem = bingoEventSystem;
        FillPatternQueue();
    }   

    public BingoEventPattern GetNowPattern()
    {
        if(bingoEventSystem.PatternQueue().Count <= 0)
        {
            FillPatternQueue();
        }
        return (BingoEventPattern)bingoEventSystem.PatternQueue().First();
    }

    public void FillPatternQueue()
    {
        while(bingoEventSystem.PatternQueue().Count < previewCount)
        {
            int pattern = Random.Range(1, 5);
            bingoEventSystem.PatternQueue().Add(pattern);
        }
    }

    public void UsePattern()
    {
        if(bingoEventSystem.PatternQueue().Count <= 0)
        {
            FillPatternQueue();
        }
        int pattern = bingoEventSystem.PatternQueue().First();
        
        bingoEventSystem.PatternQueue().RemoveAt(0);
        FillPatternQueue();

        OnUsePattern.OnNext(pattern);
    }
}
