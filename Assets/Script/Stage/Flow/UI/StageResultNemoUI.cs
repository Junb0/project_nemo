using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class StageResultNemoUI : MonoBehaviour
{
    [SerializeField] private StageResultNemoElement[] nemoElements;
    
    public void DoLevelSimulation(int[] nemoIds, int[] startLevels, int[] startExps, int[] addExps)
    {
        for(int i = 0; i < nemoElements.Length; ++i)
        {
            if(i >= nemoIds.Length)
            {
                nemoElements[i].gameObject.SetActive(false);
                continue;
            }
            nemoElements[i].gameObject.SetActive(true);
            nemoElements[i].SetNemo(nemoIds[i]);
            nemoElements[i].DoLevelSimulation(startLevels[i], startExps[i], addExps[i]);
        }
    }
}
