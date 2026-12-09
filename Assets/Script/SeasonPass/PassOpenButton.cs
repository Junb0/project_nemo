using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassOpenButton : MonoBehaviour
{
    private static SeasonPassUIController seasonPassUIController;

    public void OnOpenPass()
    {
        if(seasonPassUIController != null)
        {
            seasonPassUIController.gameObject.SetActive(true);
        }
        SeasonPassUIController seasonPassUIControllerPrefab
            = AddressableLoader.Load<GameObject>("Pass").GetComponent<SeasonPassUIController>();
        
        seasonPassUIController = GameObject.Instantiate(seasonPassUIControllerPrefab);
        seasonPassUIController.gameObject.SetActive(true);
    }
}
