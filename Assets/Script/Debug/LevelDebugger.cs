using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelDebugger : IDebugGUI
{
    public string Name => "Level Debugger";
    public KeyCode OpenKey => KeyCode.Alpha1;
    private string _id;
    private string _level;
    private string _shardId;
    private string _shardCount;
    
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
            _id = GUILayout.TextField(_id, textFieldStyle);
            _level = GUILayout.TextField(_level, textFieldStyle);

            if (GUILayout.Button("Set Level", buttonStyle))
            {
                int id = int.Parse(_id);
                int level = int.Parse(_level);
                // UnitLevelDatabase unitLevelDatabase = DatabaseCenter.Get<UnitLevelDatabase>();
                // unitLevelDatabase.SetLevel(id, level);

                // Debug.Log("SET LEVEL = ID: " + id + " LEVEL: " + unitLevelDatabase.GetLevel(id));
            }
        }
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        {
            _shardId = GUILayout.TextField(_shardId, textFieldStyle);
            _shardCount = GUILayout.TextField(_shardCount, textFieldStyle);

            if (GUILayout.Button("Set Shard", buttonStyle))
            {
                int shardId = int.Parse(_shardId);
                int shardCount = int.Parse(_shardCount);
                // UnitLevelDatabase unitLevelDatabase = DatabaseCenter.Get<UnitLevelDatabase>();
                // unitLevelDatabase.SetShard(shardId, shardCount);
            }
        }
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        {
            if (GUILayout.Button("GetTowerShard", buttonStyle))
            {
                // TowerSetupDatabase towerSetupDatabase = DatabaseCenter.Get<TowerSetupDatabase>();
                // towerSetupDatabase.SetGridShard(UnitDatabaseBase.UnitType.Single, towerSetupDatabase.GetGridShard(UnitDatabaseBase.UnitType.Single) + 1);
                // towerSetupDatabase.SetGridShard(UnitDatabaseBase.UnitType.Multiple, towerSetupDatabase.GetGridShard(UnitDatabaseBase.UnitType.Multiple) + 1);
                // towerSetupDatabase.SetGridShard(UnitDatabaseBase.UnitType.Support, towerSetupDatabase.GetGridShard(UnitDatabaseBase.UnitType.Support) +2);
            }
            if (GUILayout.Button("GetSlotShard", buttonStyle))
            {
                // TowerUnitCardDatabase towerUnitCardDatabase = DatabaseCenter.Get<TowerUnitCardDatabase>();
                // towerUnitCardDatabase.AddSlotShardCount(1);
            }
        }
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }
}
