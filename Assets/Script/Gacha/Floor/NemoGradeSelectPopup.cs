using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using UniRx;
using Zenject;
using UnityEngine.UI;
using BackEnd;

public class NemoGradeSelectPopup : MonoBehaviour
{
    [SerializeField] private NemoSelectList nemoSelectList;
    [SerializeField] private TextMeshProUGUI countText;

    [SerializeField] private NemoIcon nemoIconPrefab;
    [SerializeField] private Transform iconParent;
    [Inject] private PopupAgent popupAgent;
    private List<NemoIcon> icons = new List<NemoIcon>();

    private List<int> select = new List<int>();

    private CompositeDisposable disposables = new CompositeDisposable();

    [SerializeField] private Button claimButton;

    private int maxcount;
    private int useItemId;
    private System.Action<List<int>> onSelectComplete;
    public void Init(GachaRatioInfoDatabase.Rarity rarity, int maxCount, int useItemId, System.Action<List<int>> onSelectComplete = null)
    {
        this.onSelectComplete = onSelectComplete;
        ClearSelected();
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        this.maxcount = maxCount;
        this.useItemId = useItemId;
        int[] nemoIds = nemoInfoDatabase.GetNemoByRarity(rarity).Select(n => n.id).ToArray();
        nemoSelectList.OpenPopup(nemoIds, OnSelectNemo);

        SetUI();
    }

    public void OnSelectNemo(int nemoId)
    {
        if (select.Count < maxcount)
        {
            select.Add(nemoId);
        }

        SetUI();
    }

    public void SetUI()
    {
        countText.text = string.Format("{0}/{1}", select.Count, maxcount);

        disposables.Clear();
        foreach (var icon in icons)
        {
            Destroy(icon.gameObject);
        }

        icons.Clear();
        
        for(int i = 0; i < select.Count; i++)
        {
            var nemoIcon = Instantiate(nemoIconPrefab, iconParent);
            nemoIcon.transform.localScale = Vector3.one;
            nemoIcon.SetId(select[i], false);
            nemoIcon.OnClickSubject.Subscribe(id => 
            {
                select.Remove(id);
                SetUI();
            }).AddTo(disposables);
            icons.Add(nemoIcon);
        }

        claimButton.interactable = select.Count == maxcount;
    }

    public void ClearSelected()
    {
        select.Clear();
        SetUI();
    }

    public void OnClaim()
    {
        List<ItemArgs> items = new List<ItemArgs>();
        foreach (var id in select)
        {
            items.Add(new ItemArgs(id, 1));
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(items);

        if (useItemId > 0)
        {
            itemsDB.AddItem(useItemId, -maxcount);
        }

        popupAgent.ClosePopup();
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(items);

        onSelectComplete?.Invoke(select);
        Log(items);
        SaveDataManager.Instance.SaveImmediately();
    }

    public void Log(List<ItemArgs> items )
    {
        Param param = new Param();
        for (int i = 0; i < items.Count; ++i)
        {
            param.Add("item" + i, items[i].id);
        }
        Backend.GameLog.InsertLogV2("NemoGradeSelect", param);
    }
}
