using UnityEngine;
using Zenject;
using System.Collections.Generic;

public class SpringPicnicGuaidPopup : MonoBehaviour
{
    [Inject] private PicnicFoodSystem picnicFoodSystem;
    [SerializeField] private SpringPicnicGuaidRatio[] ratioUI;

    private void Start()
    {
        List<PicnicFoodSystem.PicnicData> picnicDataList = picnicFoodSystem.GetAllPicnicData();

        for(int i = 0; i < ratioUI.Length; i++)
        {
            if (i < picnicDataList.Count)
            {
                ratioUI[i].SetData(picnicDataList[i]);
            }
            else
            {
                ratioUI[i].gameObject.SetActive(false);
            }
        }

    }
}
