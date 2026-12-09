using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Extensions;
using UniRx;
using System.Linq;

public class FireStoreManager : MonoBehaviour
{

    private static FireStoreManager instance;
    public static FireStoreManager Instance
    {
        get
        {
            return instance;
        }
    }

    public void Awake()
    {
        if (instance != null)
            return;

        DontDestroyOnLoad(gameObject);
        instance = this;
    }
    
}
