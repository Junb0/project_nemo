using System.Collections;
using System.Collections.Generic;
// using BackEndChat.Message;
using UnityEngine;

public class PlayerTitle : MonoBehaviour
{
    [SerializeField] private Transform content;
    [SerializeField] private GameObject contentObj;

    private void Start()
    {
        PlayerTitleDB titleDB =  DatabaseCenter.Get<PlayerTitleDB>();
        PlayerTitleInfoDatabase titleInfoDB = DatabaseCenter.Get<PlayerTitleInfoDatabase>();

        foreach (int i in titleDB.GetHasTitleDic().Keys)
        {
            GameObject obj = Instantiate(contentObj, content);  
            obj.gameObject.SetActive(true);                     
            if(titleDB.GetHasTitleDic()[i])
            {
                obj.GetComponent<PlayerTitleObj>().SetTitleName(titleInfoDB.GetPlayerTitleInfoDic()[i].name, titleInfoDB.GetPlayerTitleInfoDic()[i].rarity);
            }
            else
            {
                obj.GetComponent<PlayerTitleObj>().SetTitleName(titleInfoDB.GetPlayerTitleInfoDic()[i].name+"없음", titleInfoDB.GetPlayerTitleInfoDic()[i].rarity);
            }
        }
    }
}
