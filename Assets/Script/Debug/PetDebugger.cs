using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PetDebugger : IDebugGUI
{
    public string Name => "Pet Debugger";
    public KeyCode OpenKey => KeyCode.Alpha5;
    private string _id;
    private string[] _levelStr = new string[10]
    {
        "","","","","","","","","",""
    };

    private Dictionary<int, string> _petId = new Dictionary<int, string>()
    {
        {1, ""}, {2, ""}, {3, ""}
    };
    
    public void OnGUI()
    {
        var screenWidth = Screen.width;
        var width = screenWidth - 100;
        var buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fixedHeight = 50;
        buttonStyle.fontSize = 30;
        
        var textFieldStyle = new GUIStyle(GUI.skin.textField);
        textFieldStyle.fontSize = 30;
        textFieldStyle.fixedHeight = 50;
        GUILayout.BeginArea(DebugGUIUtility.GetArea());
        SetRow(1, textFieldStyle, buttonStyle);
        SetRow(2, textFieldStyle, buttonStyle);
        SetRow(3, textFieldStyle, buttonStyle);
        GUILayout.EndArea();
    }

    public void SetRow(int index, GUIStyle textFieldStyle, GUIStyle buttonStyle)
    {
        GUILayout.BeginHorizontal();
        {
            _petId[index] = GUILayout.TextField(_petId[index].ToString(), textFieldStyle);
            // _levelStr[(int)statType] = GUILayout.TextField(_levelStr[(int)statType].ToString(), textFieldStyle);

            if (GUILayout.Button("SET " + index, buttonStyle))
            {
                int id = int.Parse(_petId[index]);
                // TowerUnitCardDatabase towerUnitCardDatabase = DatabaseCenter.Get<TowerUnitCardDatabase>();
                // towerUnitCardDatabase.SetCardData(index, id);
            }
        }
        GUILayout.EndHorizontal();
    }
}
