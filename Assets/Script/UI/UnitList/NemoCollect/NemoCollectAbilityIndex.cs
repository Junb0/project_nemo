using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UniRx;
using System.Linq;

public class NemoCollectAbilityIndex : MonoBehaviour
{
    [SerializeField] private NemoCollectAbilityElement[] abilityElements;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI totalStarText;
    [SerializeField] private NemoIcon[] nemoIcons;
    [SerializeField] private GameObject[] lockObject;
    [SerializeField] private GameObject starObject;

    private int currentId;
    private CompositeDisposable disposables = new CompositeDisposable();
    public void Start()
    {
        
    }

    public void OnEnable()
    {
        SetEmpty();
    }

    public void SetEmpty()
    {
        titleText.text = "";
        totalStarText.text = "0";
        foreach (var icon in nemoIcons)
        {
            icon.gameObject.SetActive(false);
        }
        foreach (var element in abilityElements)
        {
            element.gameObject.SetActive(false);
        }
        starObject.SetActive(false);
        disposables.Clear();
    }

    public void SetId(int id)
    {
        currentId = id;
        starObject.SetActive(true);
        NemoCollectInfoDatabase nemoCollectInfoDatabase = DatabaseCenter.Get<NemoCollectInfoDatabase>();
        NemoCollectInfo collectInfo = nemoCollectInfoDatabase.GetNemoCollectInfo(id);
        NemoCollectDB nemoCollectDB = DatabaseCenter.Get<NemoCollectDB>();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        titleText.text = collectInfo.title;

        int[] targetNemoIDs = collectInfo.GetTargetNemoIDs();
        for (int i = 0; i < nemoIcons.Length; i++)
        {
            if (i < targetNemoIDs.Length)
            {
                nemoIcons[i].SetId(targetNemoIDs[i]);
                nemoIcons[i].gameObject.SetActive(true);
                lockObject[i].SetActive(!userNemoDB.HasNemo(targetNemoIDs[i]));
            }
            else
            {
                nemoIcons[i].gameObject.SetActive(false);
            }
        }

        SetData(nemoCollectInfoDatabase.GetAllCollectAbilityInfo(id));
        totalStarText.text = nemoCollectDB.GetNemoStar(id).ToString();

        disposables.Clear();

        disposables.Add(abilityElements.Select(element => element.OnClickSubject).Merge().Subscribe(_ =>
        {
            NemoCollectDB nemoCollectDB = DatabaseCenter.Get<NemoCollectDB>();
            if(nemoCollectDB.TryUnlockOption(currentId, _.star))
            {
                SetData(nemoCollectInfoDatabase.GetAllCollectAbilityInfo(id));
           
                EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(25, UnityEngine.Vector3.zero));
            }
        }));
    }

    public void SetData(NemoCollectAbilityInfo[] abilityInfos)
    {
        int maxStar = abilityInfos.Max(info => info.star);
        for (int i = 0; i < abilityElements.Length; i++)
        {
            if (i < abilityInfos.Length)
            {
                abilityElements[i].SetData(abilityInfos[i], maxStar);
                abilityElements[i].gameObject.SetActive(true);
            
                NemoCollectDB nemoCollectDB = DatabaseCenter.Get<NemoCollectDB>();
                bool isLock = !nemoCollectDB.HasOption(currentId, abilityInfos[i].star);
                abilityElements[i].SetLock(isLock);

                bool canUnlock = isLock && nemoCollectDB.IsStarMeet(currentId, abilityInfos[i].star);
                abilityElements[i].SetCanUnlock(canUnlock);

                abilityElements[i].SetNotEnough(nemoCollectDB.IsStarMeet(currentId, abilityInfos[i].star) == false);
            }
            else
            {
                abilityElements[i].gameObject.SetActive(false);
            }
        }
    }
}
