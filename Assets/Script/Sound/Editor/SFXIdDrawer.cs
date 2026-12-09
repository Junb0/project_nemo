using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SFXIdAttribute))]
public class SFXIdDrawer : PropertyDrawer
{
    private List<SFXObject> _sfxObjects;
    private string[] _options;
        
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        InitializeOptions();
        var selected = GetSelectedIndex(property) + 1;
        var prevSelected = selected;
        selected = EditorGUI.Popup(position, label.text, selected, _options);
        if (prevSelected != selected)
        {
            if (selected != 0)
            {
                property.intValue = _sfxObjects[selected - 1].id;   
            }
            else
            {
                property.intValue = -1;
            }
        }
    }

    private int GetSelectedIndex(SerializedProperty property)
    {
        return _sfxObjects.FindIndex(c => c.id == property.intValue);
    }

    private void InitializeOptions()
    {
        if (_sfxObjects != null) return;
        _sfxObjects = new List<SFXObject>();
        var assetPaths = AssetDatabase.FindAssets("t:ScriptableObject", new string[]{"Assets/Sound/SFXObjects"});
        foreach (var path in assetPaths)
        {
            var asset = AssetDatabase.LoadAssetAtPath<SFXObject>(AssetDatabase.GUIDToAssetPath(path));
            if (asset != null) _sfxObjects.Add(asset);
        }

        _sfxObjects.Sort((c1, c2) => c1.id - c2.id);
        
        _options = new string[_sfxObjects.Count + 1];
        _options[0] = "None";
        for (var i = 0; i < _sfxObjects.Count; i++)
        {
            _options[i + 1] = _sfxObjects[i].name;
        }
    }
}