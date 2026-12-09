using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldDebugger : IDebugGUI
{
    public string Name => "Gold Debugger";
    public KeyCode OpenKey => KeyCode.Alpha2;
    private string _gold;
    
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
            _gold = GUILayout.TextField(_gold, textFieldStyle);

            if (GUILayout.Button("AddGold", buttonStyle))
            {
                ulong gold = ulong.Parse(_gold);
                // DatabaseCenter.Get<GoldDatabase>().Add(gold, true);
            }
        }
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }
}
