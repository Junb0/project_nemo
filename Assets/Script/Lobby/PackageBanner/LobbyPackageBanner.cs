using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;
using Zenject;
using DG.Tweening;


public class LobbyPackageBanner : MonoBehaviour
{
    private int index = 0;

    private List<GameObject> bannerElements = new List<GameObject>();
    private Dictionary<string, GameObject> bannerElementDictionary = new Dictionary<string, GameObject>();
    [SerializeField] private RectTransform centerPosition;
    [SerializeField] private RectTransform leftPosition;
    [SerializeField] private RectTransform rightPosition;

    [SerializeField] private Transform content;
    [SerializeField] private Transform circleContent;

    [SerializeField] private LobbyBannerCircle circlePrefab;
    private List<LobbyBannerCircle> circles = new List<LobbyBannerCircle>();

    private LimitTimePackageSystem limitTimePackageSystem;
    private MemberShipSystem memberShipSystem;
    [Inject] private DiContainer diContainer;
    [Inject] private PopupAgent popupAgent;

    private CompositeDisposable sliderDispose = new CompositeDisposable();
    private System.IDisposable moveTimer;

    public void Start()
    {
    }

    [Inject]
    public void Inject(LimitTimePackageSystem limitTimePackageSystem, MemberShipSystem memberShipSystem)
    {
        this.limitTimePackageSystem = limitTimePackageSystem;
        this.memberShipSystem = memberShipSystem;

        RestoreLimitTimePackageBanner();
        RestoreMembershipBanner();
    
        moveTimer = Observable.Timer(System.TimeSpan.FromSeconds(3f)).Repeat().Subscribe(_ =>
        {
            MoveRight();
        }).AddTo(this);
    
        UpdateBannerPositions();

        limitTimePackageSystem.OnActivePackage.Subscribe(package =>
        {
            RestoreLimitTimePackageBanner();
        }).AddTo(this);

        limitTimePackageSystem.OnDisablePackage.Subscribe(id =>
        {
            RemoveElemet(id);
        }).AddTo(this);

        memberShipSystem.MemberShips.Select(mem => mem.OnActiveMemberShip)
            .Merge()
            .Subscribe(_ =>
            {
                RestoreMembershipBanner();
            }).AddTo(this);
    }

    public void UpdateSlideInput()
    {
        sliderDispose.Clear();

        for(int i = 0; i < bannerElements.Count; i++)
        {
            int index = i;
            sliderDispose.Add(bannerElements[i].GetComponent<LobbyBannerSlideInput>().OnDragEnd
                .Subscribe(delta =>
                {
                    if(delta.x > 0)
                        MoveLeft();
                    else if(delta.x < 0)
                        MoveRight();

                    moveTimer?.Dispose();
                    
                    moveTimer = Observable.Timer(System.TimeSpan.FromSeconds(3f)).Repeat().Subscribe(_ =>
                    {
                        MoveRight();
                    }).AddTo(this);
                }));
        }
    }

    public void RestoreCircle()
    {
        for (int i = 0; i < bannerElements.Count; i++)
        {
            if (i >= circles.Count)
            {
                LobbyBannerCircle circle = ObjectPool.Spawn(circlePrefab, circleContent);
                circle.transform.localScale = Vector3.one;
                circles.Add(circle);
            }
            circles[i].SetSelected(i == index);
        }

        for (int i = bannerElements.Count; i < circles.Count; i++)
        {
            ObjectPool.Recycle(circles[i]);
        }
        circles.RemoveRange(bannerElements.Count, circles.Count - bannerElements.Count);
        SetCircleIndex(index);
    }

    public void SetCircleIndex(int index)
    {
        this.index = index;

        for(int i = 0; i < circles.Count; i++)
        {
            circles[i].SetSelected(i == index);
        }
    }

    public void RestoreLimitTimePackageBanner()
    {
        if(limitTimePackageSystem.ActiveLimitTimePackage == null)
        {
            return;
        }
        if(limitTimePackageSystem.ActiveLimitTimePackage.Count == 0)
        {
            return;
        }
        List<LimitTimePackage> limitTimePackages = limitTimePackageSystem.ActiveLimitTimePackage.ToList();
        foreach (var package in limitTimePackages)
        {
            LobbyLimitTimeBanner banner = SpawnElement<LobbyLimitTimeBanner>("Banner/LimitTimePack", package.LimitTimePackageData.package_id);
            banner.SetPackage(package);
            banner.SetBannerIndex(bannerElements.Count);
        }
    }

    public void RestoreMembershipBanner()
    {
        if(!memberShipSystem.IsActiveMemberShip(MemberShipType.VIP))
        {
            SpawnElement<LobbyMemberShipBanner>("Banner/VIP", "VIP");
        }
        else
        {
            RemoveElemet("VIP");
        }
        if(!memberShipSystem.IsActiveMemberShip(MemberShipType.Garden))
        {
            SpawnElement<LobbyMemberShipBanner>("Banner/Garden", "Garden");
        }
        else
        {
            RemoveElemet("Garden");
        }
        if(!memberShipSystem.IsActiveMemberShip(MemberShipType.NoAdsPermanent))
        {
            SpawnElement<LobbyMemberShipBanner>("Banner/NoAdsPermanent", "NoAdsPermanent");
            
            if(!memberShipSystem.IsActiveMemberShip(MemberShipType.NoAds))
            {
                SpawnElement<LobbyMemberShipBanner>("Banner/NoAds", "NoAds");
            }
            else
            {
                RemoveElemet("NoAds");
            }
        }
        else
        {
            RemoveElemet("NoAds");
            RemoveElemet("NoAdsPermanent");
        }
    }

    public T SpawnElement<T>(string address, string key) where T : MonoBehaviour
    {
        if(bannerElementDictionary.ContainsKey(key))
        {
            return bannerElementDictionary[key].GetComponent<T>();
        }

        GameObject element = AddressableLoader.Load<GameObject>(address);
        Debug.Log("SpawnElement: " + element.name);
        T bannerElement = diContainer.InstantiatePrefabForComponent<T>(element, content);
        // GameObject bannerElement = diContainer.InstantiatePrefab(element, content);
        bannerElement.gameObject.transform.localPosition = rightPosition.localPosition;
        bannerElements.Add(bannerElement.gameObject);

        bannerElementDictionary.Add(key, bannerElement.gameObject);

        RestoreCircle();
        UpdateSlideInput();
        return bannerElement;
    }

    public void RemoveElemet(string key)
    {
        if (bannerElementDictionary.TryGetValue(key, out GameObject elementToRemove))
        {
            bannerElements.Remove(elementToRemove);
            bannerElementDictionary.Remove(key);
            Destroy(elementToRemove);
            if (index >= bannerElements.Count)
            {
                index = 0;
            }
            UpdateBannerPositions();
        }
        RestoreCircle();
        UpdateSlideInput();
    }

    public void MoveLeft()
    {
        index--;
        if (index < 0)
        {
            index = bannerElements.Count - 1;
        }
        UpdateBannerPositions();
        SetCircleIndex(index);
    }
    public void MoveRight()
    {
        index++;

        if (index >= bannerElements.Count)
        {
            index = 0;
        }

        UpdateBannerPositions();
        SetCircleIndex(index);
    }

    private void UpdateBannerPositions()
    {
        for (int i = 0; i < bannerElements.Count; i++)
        {
            if (i == index)
            {
                // bannerElements[i].transform.localPosition = centerPosition.localPosition;
                bannerElements[i].transform.DOLocalMoveX(centerPosition.localPosition.x, 0.5f).SetEase(Ease.OutBack);
            }
            else if (i < index)
            {
                // bannerElements[i].transform.localPosition = leftPosition.localPosition;
                bannerElements[i].transform.DOLocalMoveX(leftPosition.localPosition.x, 0.5f).SetEase(Ease.OutBack);
            }
            else
            {
                // bannerElements[i].transform.localPosition = rightPosition.localPosition;
                bannerElements[i].transform.DOLocalMoveX(rightPosition.localPosition.x, 0.5f).SetEase(Ease.OutBack);
            }
        }
    }
}
