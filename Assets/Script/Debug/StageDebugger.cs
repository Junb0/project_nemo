using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageDebugger : IDebugGUI
{
    public string Name => "Stage Debugger";
    public KeyCode OpenKey => KeyCode.Alpha3;
    private string _stage;
    
    public void OnGUI()
    {
        var screenWidth = Screen.width;
        var width = screenWidth - 100;
        var buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fixedHeight = 100;
        buttonStyle.fontSize = 30;
        
        var textFieldStyle = new GUIStyle(GUI.skin.textField);
        textFieldStyle.fontSize = 30;
        textFieldStyle.fixedHeight = 70;

        GUILayout.BeginArea(DebugGUIUtility.GetArea());
        GUILayout.BeginHorizontal();
        {
            _stage = GUILayout.TextField(_stage, textFieldStyle);

            if (GUILayout.Button("SetStage", buttonStyle))
            {
                int stage = int.Parse(_stage);
                // DatabaseCenter.Get<StageDatabase>().SetStage(stage, true);
            }
        }
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }
}
