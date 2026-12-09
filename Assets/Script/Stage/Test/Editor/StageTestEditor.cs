using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(StageTest))]
public class StageTestEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        StageTest stageTest = target as StageTest;

        if(GUILayout.Button("SpawnOwn"))
        {
            stageTest.SpawnOwn();
        }

        if(GUILayout.Button("SpawnEnemy"))
        {
            stageTest.SpawnEnemy();
        }

        if(GUILayout.Button("ClearAll"))
        {
            stageTest.ClearAll();
        }
    }
}
