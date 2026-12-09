using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoCreateManager : MonoBehaviour
{
    [SerializeField]
    private GameObject namo;

    [SerializeField]
    private Transform white;
    [SerializeField]
    private Transform black;
    
    public Transform GetWhiteTransform()
    {
        return white;
    }
    public Transform GetBlackTransform()
    {
        return black;
    }

    public Namo CreateWhite(Vector2 pos, string name)
    {
        GameObject whitePrefab = AddressableLoader.Load<GameObject>(name);

        GameObject G = BattlePullingManager.InstantiatePulling(whitePrefab, white);
        G.transform.position = pos;
        return G.GetComponent<Namo>();
    }
    public Namo CreateBlack(Vector2 pos,string name)
    {
        GameObject whitePrefab = AddressableLoader.Load<GameObject>(name);

        GameObject G = BattlePullingManager.InstantiatePulling(whitePrefab, black);
        G.transform.position = pos;
        
        return G.GetComponent<Namo>();
    }
}
