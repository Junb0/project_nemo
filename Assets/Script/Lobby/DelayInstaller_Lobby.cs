using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

[DefaultExecutionOrder(-100)]
public class DelayInstaller_Lobby : MonoBehaviour
{
    [SerializeField] private SceneContext sceneContext;

    public void Start()
    {
        sceneContext.ParentContractNames = new List<string> { "System" };
        sceneContext.Run();
    }    
}
