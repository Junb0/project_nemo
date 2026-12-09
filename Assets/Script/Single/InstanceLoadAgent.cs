using UnityEngine;
using UnityEngine.SceneManagement;

public class InstanceLoadAgent : MonoBehaviour
{
    private static InstanceLoadAgent instance;

    private int loadSceneIndex;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        PersistentInstance persistentInstance = FindObjectOfType<PersistentInstance>();

        // If there is no PersistentInstance, load the first scene
        // (Assuming that the first scene is the login scene)

        if (persistentInstance == null)
        {
            loadSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(0);
        }
        else
            Destroy(gameObject);
    }

    public int GetLoadSceneIndex()
    {
        return loadSceneIndex;
    }
}
