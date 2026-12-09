using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(FXIdAttribute))]
public class FXIdDrawer : PropertyDrawer
{
    private List<FXObject> _vfxObjects;
    private string[] _options;
        
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        InitializeOptions();
        var selected = _vfxObjects.FindIndex(c => c.id == property.intValue);
        var prevSelected = selected;
        selected = EditorGUI.Popup(position, label.text, selected, _options);
        if (prevSelected != selected)
        {
            if (selected < _vfxObjects.Count)
            {
                property.intValue = _vfxObjects[selected].id;   
            }
            else
            {
                property.intValue = -1;
            }
        }
    }

    private void InitializeOptions()
    {
        if (_vfxObjects != null) return;
        _vfxObjects = new List<FXObject>();
        var assetPaths = AssetDatabase.FindAssets("t:Prefab", new string[]{"Assets/FX/IngamePrefab_VFX"});
        foreach (var path in assetPaths)
        {
            var asset = AssetDatabase.LoadAssetAtPath<FXObject>(AssetDatabase.GUIDToAssetPath(path));
            if (asset != null) _vfxObjects.Add(asset);
        }

        _vfxObjects.Sort((c1, c2) => c1.id - c2.id);
        
        _options = new string[_vfxObjects.Count + 1];
        for (var i = 0; i < _vfxObjects.Count; i++)
        {
            _options[i] = _vfxObjects[i].name;
        }
        _options[_options.Length - 1] = "NONE";
    }
}