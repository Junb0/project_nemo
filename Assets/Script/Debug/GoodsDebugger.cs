using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class GoodsDebugger : IDebugGUI
{
    public string Name => "Goods Debugger";
    public KeyCode OpenKey => KeyCode.Alpha1;
    private string _id;
    private string[] _levelStr = new string[10]
    {
        "","","","","","","","","",""
    };
    
    private string itemId = "";
    private string itenCount = "";

    public void OnGUI()
    {
        var screenWidth = Screen.width;
        var width = screenWidth - 100;
        var buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fixedHeight = 50;
        buttonStyle.fontSize = 30;
        
        var textFieldStyle = new GUIStyle(GUI.skin.textField);
        textFieldStyle.fontSize = 30;
        textFieldStyle.fixedHeight = 100;
        textFieldStyle.fixedWidth = 200;

        // GUILayout.BeginArea(DebugGUIUtility.GetArea());
        // SetRow<GoldData>(textFieldStyle, buttonStyle, 0);
        AddItem(textFieldStyle, buttonStyle);
        // GUILayout.EndArea();
    }

    public void AddItem(GUIStyle textFieldStyle, GUIStyle buttonStyle)
    {
        GUILayout.BeginHorizontal();
        itemId = GUILayout.TextField(itemId.ToString(), textFieldStyle);
        itenCount = GUILayout.TextField(itenCount.ToString(), textFieldStyle);
        ItemsDB db = DatabaseCenter.Get<ItemsDB>();

        if (GUILayout.Button("Add Item", buttonStyle))
        {
            int id = int.Parse(itemId);
            int count = int.Parse(itenCount);
            db.AddItem(id, count);
        }
        GUILayout.EndHorizontal();
    }

    public void SetRow<T>(GUIStyle textFieldStyle, GUIStyle buttonStyle, int index) where T : GoodsDataBase
    {
        GUILayout.BeginHorizontal();
        _levelStr[index] = GUILayout.TextField(_levelStr[index].ToString(), textFieldStyle);
        Type type = typeof(GoodsDBBase<T>);
        Database[] databases = DatabaseCenter.GetAll().ToArray();

        for(int i = 0; i < databases.Length; i++)
        {
            if(databases[i] is GoodsDBBase<T>)
            {
                GoodsDBBase<T> goodsDBBase = databases[i] as GoodsDBBase<T>;
                if (GUILayout.Button("Add " + type.ToString(), buttonStyle))
                {
                    int addCount = int.Parse(_levelStr[index]);
                    goodsDBBase.Data.Add(addCount);
                }
            }
        }
        GUILayout.EndHorizontal();
    }
}
