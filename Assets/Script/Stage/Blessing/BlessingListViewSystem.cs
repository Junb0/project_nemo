using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using System.Collections.Generic;

public class BlessingListViewSystem : MonoBehaviour
{
    [SerializeField] private BlessingObj blessingObj;
    [SerializeField] private Transform contentTransform;
    [SerializeField] private BlessingIcon blessingIconPrefab;


    public Subject<int> OnBlessingSelectedSubject = new Subject<int>();

    private StageBlessingController stageBlessingController;
    private List<int> currentBlessings = new List<int>();

    private void Awake()
    {
        stageBlessingController = StageBinder.stageBlessingController;
        stageBlessingController.OnChangeBlessing.Subscribe(stageBlessing =>
        {
            Show(stageBlessing);
        });
        Show(stageBlessingController.SelectBlendingList);
    }
    public void Show(List<int> stageBlessing)
    {
        for (int i = 1; i < contentTransform.childCount; i++)
        {
            Destroy(contentTransform.GetChild(i).gameObject);
        }
        for (int i = 0; i < stageBlessing.Count; i++)
        {
            BlessingIcon G = Instantiate(blessingIconPrefab.gameObject, contentTransform).GetComponent<BlessingIcon>();
            G.SetIcon(stageBlessing[i]);
            G.gameObject.SetActive(true);
            int index = i;
            G.GetComponent<Button>().onClick.AddListener(() =>
            {
                blessingObj.SetBlessing(stageBlessing[index]);
            });
        }
        if(stageBlessing.Count > 0)
        {
            blessingObj.SetBlessing(stageBlessing[0]);
        }
        else
        {
            blessingObj.SetBlessing(null);
        }
    }
}