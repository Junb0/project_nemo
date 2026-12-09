using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class InstanceLoadAgentReceiver : MonoBehaviour
{
    [SerializeField]
    private UnityEvent<int> eventLoadCallback;

    private void Start()
    {
        InstanceLoadAgent agent = FindObjectOfType<InstanceLoadAgent>();

        if (agent != null)
            eventLoadCallback.Invoke(agent.GetLoadSceneIndex());
    }
}
