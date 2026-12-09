using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Facebook.Unity;
public class FacebookLogin : MonoBehaviour
{
    public void Start()
    { 
        GameObject.DontDestroyOnLoad(gameObject);

        if (FB.IsInitialized) 
        {
            FB.ActivateApp();
        } 
        else 
        {
            //Handle FB.Init
            FB.Init( () => {
                FB.ActivateApp();
            });
        }
    }
}
