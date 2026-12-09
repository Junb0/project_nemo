using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneMoveButton : MonoBehaviour
{
    [SerializeField] private string sceneName;

    public void OnClick()
    {
        SceneManager.LoadScene(sceneName);
    }
}
