using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopCategory : MonoBehaviour
{
    [SerializeField] private GameObject[] shopUI;
    private Vector2[] shopUIPos;

    private Vector2 target;

    [SerializeField] private Transform objPos;
    private void Start()
    {
        shopUIPos = new Vector2[shopUI.Length];
        for(int i=0;i<shopUI.Length;i++)
        {
            shopUIPos[i] = shopUI[i].transform.position;
            shopUIPos[i] += (shopUIPos[0].x - shopUIPos[i].x) * Vector2.right * 2;
        }
        target = shopUIPos[0];
    }
    public void Change(int a)
    {
        target = shopUIPos[a];
    }
    private void Update()
    {
        if(target.x!= objPos.position.x)
        {
            objPos.position += Vector3.right * (target- (Vector2)objPos.position).x*Time.deltaTime*7;
        }
    }
}
