using UnityEngine;

public class PersistentInstance : MonoBehaviour
{
    private static PersistentInstance instance;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Debug.LogWarning("Duplicate PersistentInstance was destroyed");
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }
}