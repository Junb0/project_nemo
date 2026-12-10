using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using System.Linq;

public class BlessingSelect : MonoBehaviour
{
    public class ShopBlessing
    {
        public int id;
        public int price;
        public BlessingInfoDB.Blessing blessing;

        public ShopBlessing(int id, int price, BlessingInfoDB.Blessing blessing)
        {
            this.id = id;
            this.price = price;
            this.blessing = blessing;
        }
    }
    [SerializeField] BlessingObj[] blessingObjs;

    public Subject<int> OnBlessingSelectSubject = new Subject<int>();

    [SerializeField] TMP_Text buttonReload;

    private void Start()
    {
        for (int i = 0; i < blessingObjs.Length; i++)
        {
            int index = i;
            blessingObjs[i].OnClickBlessingSubject.Subscribe(id => BuyBlessing(id));
        }
    }
    public void Open()
    {
        //모든 자식 오브젝트를 찾아서 활성화 시킨다.
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(true);
        }
        SetBlessing(3);
    }
    public void Close()
    {
        //모든 자식 오브젝트를 찾아서 비활성화 시킨다.
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
        GetComponentInParent<ManaShopSystem>().OnCloseBlessingSelectSubject.OnNext(Unit.Default);
    }

    public void SetSelectBlessing(int[] ids)
    {
        DisplayReload();
        // Set blessing
        BlessingInfoDB blessingInfoDB = DatabaseCenter.Get<BlessingInfoDB>();
        for (int i = 0; i < ids.Length; i++)
        {
            int id = ids[i];
            blessingObjs[i].SetBlessing(blessingInfoDB.BlessingDic[id]);
        }
    }

    public void SetBlessing(int num)
    {
        DisplayReload();
        // Set blessing
        BlessingInfoDB blessingInfoDB = DatabaseCenter.Get<BlessingInfoDB>();
        for(int j=0;j<1000;j++)
        {
        int[] arr = StageBinder.stageBlessingController.StageBlessingDic.Keys.ToArray();
        arr = ShuffleArray(arr);
        bool check = true;
        for(int i=0;i<num;i++)
        {
            if(!StageBinder.stageBlessingController.StageBlessingDic[arr[i]].CanUse())
            {
                check = false;
                break;
            }
        }
        if(!check)continue;
        for(int i=0;i<num;i++)
        {
            int id = arr[i];
            blessingObjs[i].SetBlessing(blessingInfoDB.BlessingDic[id]);

            //int id = 100 + Random.Range(1, blessingInfoDB.BlessingDic.Count);
            //ShopBlessing shopBlessing = new ShopBlessing(id, 100, blessingInfoDB.BlessingDic[id]);
            //blessingObjs[i].SetBlessing(shopBlessing);
        }
        break;
        }
    }
    public void ReLoad()
    {
        if(StageBinder.normalStageSystem.stageReload.GetBlessingReloadCount() == 0)return;
        StageBinder.normalStageSystem.stageReload.AddBlessingReloadCount(-1);
        // Reload blessing
        SetBlessing(3);
    }
    public void DisplayReload()
    {
        buttonReload.text = SteamText.T("stage.BlessingSelect.1") + StageBinder.normalStageSystem.stageReload.GetBlessingReloadCount().ToString();
    }

    public void BuyBlessing(int id)
    {
        // Buy blessing
        OnBlessingSelectSubject.OnNext(id);
        Close();
    }

    private T[] ShuffleArray<T>(T[] array)
{
    int random1, random2;
    T temp;

    for (int i = 0; i < array.Length; ++i)
    {
        random1 = Random.Range(0, array.Length);
        random2 = Random.Range(0, array.Length);

        temp = array[random1];
        array[random1] = array[random2];
        array[random2] = temp;
    }

    return array;
}

}

