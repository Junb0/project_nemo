using System.Collections;
using System.Collections.Generic;
using BackEnd;
using UnityEngine;

public class CheatReader : MonoBehaviour
{
    public static CheatReader Instance { get; private set; }
    public void Start()
    {
        Instance = this;
        DontDestroyOnLoad(this);
    }
    public void FindCheating(string message)
    {
        // This method is intentionally left empty.
        // It can be used to implement logic for detecting cheating in the game.
        // For example, you could check for unexpected changes in player stats,
        // or look for modifications in the game files.

        Debug.Log("Cheat detection logic can be implemented here.");
        Param param = new Param();
        param.Add("message", "치팅 발견 : " + message);
        Backend.GameLog.InsertLogV2("CheatReader", param);
    }
}
