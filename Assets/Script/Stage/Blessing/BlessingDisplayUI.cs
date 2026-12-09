using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
public class BlessingDisplayUI : MonoBehaviour
{
    [SerializeField] private BlessingIcon blessingElements;
    [SerializeField] private Transform content;
    public void Start()
    {
        StageBinder.stageBlessingController.OnUseBlessing.Subscribe(SetBlessing);
    }
    public void SetBlessing(int blessingId)
    {
        GameObject obj = Instantiate(blessingElements.gameObject, content);
        obj.gameObject.SetActive(true);
        obj.GetComponent<BlessingIcon>().SetIcon(blessingId);
    }
}