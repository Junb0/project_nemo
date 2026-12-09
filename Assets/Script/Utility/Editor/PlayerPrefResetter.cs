using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class PlayerPrefResetter
{
    [MenuItem("Game Tools/Clear PlayerPrefs")]
    private static void ResterPlayerPrefsData()
    {
        PlayerPrefs.DeleteAll();
    }
}
