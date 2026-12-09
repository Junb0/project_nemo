using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

public static class DebugGUIUtility
{
    public static Rect GetArea()
    {
        var screenWidth = Screen.width;
        var width = screenWidth - 100;
        return new Rect(50, Screen.safeArea.y + 50, width, 600);
    }
}

public class DebugGUILoader : MonoBehaviour
{
    private List<IDebugGUI> _debugGuis;
    private IDebugGUI _currentDebugGUI;

    private bool _isPanelOn;
    private float _debugModeEnableTimer;
    
    public void Awake()
    {
        DontDestroyOnLoad(gameObject);
        _debugGuis = new List<IDebugGUI>();
        _currentDebugGUI = null;
        _isPanelOn = false;
        _debugModeEnableTimer = 0f;
        SetUp(new List<IDebugGUI>()
        {
            new GoodsDebugger()
        });
    }

    public void SetUp(List<IDebugGUI> debugGuis)
    {
        _debugGuis = debugGuis;
    }
    
    private void Update()
    {
    //     if (_debugGuis == null) return;
        
    // #if UNITY_EDITOR
    
    //     if (Input.GetKeyDown(KeyCode.Alpha0))
    //     {
    //         _isPanelOn = true;
    //         // GameContext.EnterDebugOnce = true;
    //     }
    //     foreach (var debugGui in _debugGuis)
    //     {
    //         if (Input.GetKeyDown(debugGui.OpenKey) && _currentDebugGUI != debugGui)
    //         {
    //             _currentDebugGUI = debugGui;
    //             // GameContext.EnterDebugOnce = true;
    //             return;
    //         }
    //     }

    // #endif

    //     if (Input.GetKeyDown(KeyCode.Escape) ||
    //         (_currentDebugGUI != null && Input.GetKeyDown(_currentDebugGUI.OpenKey)))
    //     {
    //         _currentDebugGUI = null;
    //         _isPanelOn = false;
    //     }
        
        // if (Application.isMobilePlatform)
        // {
        //     if (Input.touchCount == 4 && _debugModeEnableTimer <= 5f)
        //     {
        //         _debugModeEnableTimer += Time.deltaTime;
        //     }
        //     if (Input.touchCount == 2 && _debugModeEnableTimer > 5f)
        //     {
        //         if (Input.GetTouch(0).phase == TouchPhase.Began && Input.GetTouch(1).phase == TouchPhase.Began)
        //         {
        //             ShowMobileDebug();
        //         }
        //     }
        // }
    }

    public void ShowMobileDebug()
    {
        _currentDebugGUI = null;
        _isPanelOn = !_isPanelOn;   
        // GameContext.EnterDebugOnce = true;
    }

    void OnGUI()
    {
        if (_isPanelOn && _currentDebugGUI == null)
        {
            var screenWidth = Screen.width;
            var width = screenWidth - 100;
            var buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fixedWidth = width / 3 - 30;
            buttonStyle.fixedHeight = 50;
            buttonStyle.fontSize = 30;

            GUILayout.BeginArea(DebugGUIUtility.GetArea());
            var i = 0;
            for (; i < _debugGuis.Count; i++)
            {
                if (i % 3 == 0)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.FlexibleSpace();
                }
                if (GUILayout.Button(_debugGuis[i].Name, buttonStyle))
                {
                    _isPanelOn = false;
                    _currentDebugGUI = _debugGuis[i];
                }
                if (i % 3 == 2)
                {
                    GUILayout.FlexibleSpace();
                    GUILayout.EndHorizontal();
                }
            }
            if ((i - 1) % 3 != 2)
            {
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
            }
            GUILayout.EndArea();
        }
        else
        {
            _currentDebugGUI?.OnGUI();
        }
    }

    public void Register(IDebugGUI debugGui)
    {
        _debugGuis.Add(debugGui);
    }

    public void Unregister(IDebugGUI debugGui)
    {
        _debugGuis.Remove(debugGui);
    }
}

public interface IDebugGUI
{
    string Name { get; }
    KeyCode OpenKey { get; }
    void OnGUI();
}