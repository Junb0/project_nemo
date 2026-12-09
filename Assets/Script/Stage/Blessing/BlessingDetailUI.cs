using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using TMPro;


public class BlessingDetailUI : MonoBehaviour
{
    [SerializeField] private BlessingObj obj;

    private StageBlessingController stageBlessingController;

    private Transform pos;

    private void Awake()
    {
        pos = obj.transform.parent;
        stageBlessingController = StageBinder.stageBlessingController;
        stageBlessingController.OnChangeBlessing.Subscribe(stageBlessing =>
        {
            Show(stageBlessing);
        });
        Show(stageBlessingController.SelectBlendingList);
    }
    public void Show(List<int> stageBlessing)
    {
        for (int i = 1; i < pos.childCount; i++)
        {
            Destroy(pos.GetChild(i).gameObject);
        }
        for (int i = 0; i < stageBlessing.Count; i++)
        {
            BlessingObj G = Instantiate(obj, pos);
            G.SetBlessing(stageBlessing[i]);
            G.gameObject.SetActive(true);
        }   
    }


}