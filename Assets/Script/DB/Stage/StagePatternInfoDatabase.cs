using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class Form
{
    public List<int> posList;
    public Form()
    {
        posList = new List<int>();
    }
}



public class StagePatternInfoDatabase : Database
{
    public Form GetStagePattern(int stageName)
    {
        TextAsset textAsset = AddressableLoader.Load<TextAsset>("Stage/stage_pattern_" + stageName.ToString());

        Form stagePattern = new Form();

        string[] lines = textAsset.text.Split('/');

        for(int i = 0; i < lines.Length; ++i)
        {
            lines[i] = lines[i].Replace("\n", "");
            lines[i] = lines[i].Replace("\r", "");
            
            stagePattern.posList.Add(int.Parse(lines[i]));

        }
        return stagePattern;
    }

}
