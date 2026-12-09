using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

// 픽업 로테이션에 맞춰 뽑기 배너의 배경, 픽업 네모, 설명, 남은 시간을 갱신한다.
// 전환 일자와 기준일, 픽업 그룹 수는 gacha_info.csv 에서 관리한다.
//
// 서버시간은 배너가 켜질 때와 기간이 끝날 때만 조회한다.
// 매 초 카운트다운은 그때 잡아둔 오프셋 + 로컬 시계로 계산해 네트워크 호출을 만들지 않는다.
public class NemoGachaPickupBanner : MonoBehaviour
{
    [SerializeField] private int gachaId = 3;

    [Header("배경")]
    [SerializeField] private Image backgroundImage;
    // 기간마다 순서대로 순환 적용한다. 개수는 픽업 수와 달라도 된다.
    [SerializeField] private Sprite[] backgroundSprites;

    [Header("픽업 네모")]
    // 픽업 그룹 순서대로 연결한다. (화면 왼쪽부터)
    [SerializeField] private Image[] nemoImages;

    [Header("Nullable")]
    [SerializeField] private TextMeshProUGUI descriptionText;
    // {0} = 천장 횟수, {1} = 픽업 네모 이름 목록
    [SerializeField] private string descriptionFormat = "{0}회 뽑기 시 {1} 확정 획득!";
    [SerializeField] private string nameSeparator = " ";
    [SerializeField] private TextMeshProUGUI leftTimeText;
    // {0} 일 {1} 시 {2} 분 {3} 초
    [SerializeField] private string leftTimeFormat = "{0}일 {1}시 {2}분 {3}초";

    // 네모 스프라이트 캐시. NemoIcon.ICON 과 같은 목적
    private static Dictionary<int, Sprite> NEMO_SPRITE = new Dictionary<int, Sprite>();

    private int appliedStep = int.MinValue;
    private List<int> appliedPickupIds = new List<int>();

    // 현재 기간이 끝나는 시각 (서버시간 기준)
    private DateTime periodEndTime;
    // 서버시간 - 로컬 UTC. Refresh 때만 갱신한다.
    private TimeSpan serverTimeOffset;
    private bool hasTimeAnchor = false;

    private IDisposable timerDisposable;

    public List<int> PickupIds
    {
        get { return appliedPickupIds; }
    }

    public void OnEnable()
    {
        Refresh();

        if(timerDisposable != null)
        {
            timerDisposable.Dispose();
        }

        timerDisposable = Observable.Interval(TimeSpan.FromSeconds(1)).Subscribe(_ =>
        {
            Tick();
        });
    }

    public void OnDisable()
    {
        if(timerDisposable != null)
        {
            timerDisposable.Dispose();
            timerDisposable = null;
        }
    }

    public void OnDestroy()
    {
        OnDisable();
    }

    // 로컬 시계로 추정한 현재 서버시간. 네트워크를 타지 않는다.
    // DateTime.UtcNow 는 앱이 잠자는 동안에도 진행하므로 백그라운드 복귀에도 안전하다.
    private DateTime GetEstimatedNow()
    {
        return DateTime.UtcNow + serverTimeOffset;
    }

    private void Tick()
    {
        if(!hasTimeAnchor)
        {
            // DB 준비가 안 돼 있어 Refresh 가 실패했던 경우 재시도
            Refresh();
            return;
        }

        DateTime now = GetEstimatedNow();
        if(now >= periodEndTime)
        {
            // 기간이 끝났다. 서버시간을 다시 확인하는 건 여기뿐이다.
            Refresh();
            return;
        }

        SetLeftTimeText(periodEndTime - now);
    }

    public void Refresh()
    {
        GachaRatioInfoDatabase gachaRatioInfoDatabase = DatabaseCenter.Get<GachaRatioInfoDatabase>();
        if(gachaRatioInfoDatabase == null)
        {
            return;
        }

        GachaRatioInfoDatabase.GachaRatioInfo gachaRatioInfo = gachaRatioInfoDatabase.GetGachaRatioInfo(gachaId);
        if(gachaRatioInfo == null)
        {
            Debug.LogError($"NemoGachaPickupBanner : GachaRatioInfo 가 없습니다. gachaId : {gachaId}");
            return;
        }

        List<int> pickupIds = gachaRatioInfo.rotationPickupIds;
        if(pickupIds == null || pickupIds.Count == 0)
        {
            // 로테이션이 설정되지 않은 뽑기는 배너를 건드리지 않는다.
            return;
        }

        // 서버시간 조회는 여기 한 번뿐이다.
        DateTime now = GachaRatioInfoDatabase.GetRotationNow();
        serverTimeOffset = now - DateTime.UtcNow;
        periodEndTime = GachaRatioInfoDatabase.GetRotationEndTime(now, GachaRatioInfoDatabase.GetRotationDays(gachaRatioInfo));
        hasTimeAnchor = true;

        SetBackground(gachaRatioInfo, now);
        SetNemo(gachaRatioInfo, pickupIds);

        appliedStep = gachaRatioInfo.appliedRotationStep;
        appliedPickupIds = new List<int>(pickupIds);

        SetLeftTimeText(periodEndTime - now);
    }

    private void SetLeftTimeText(TimeSpan left)
    {
        if(leftTimeText == null)
        {
            return;
        }

        if(left.TotalSeconds < 0)
        {
            left = TimeSpan.Zero;
        }

        leftTimeText.text = string.Format(leftTimeFormat, left.Days, left.Hours, left.Minutes, left.Seconds);
    }

    private void SetBackground(GachaRatioInfoDatabase.GachaRatioInfo gachaRatioInfo, DateTime now)
    {
        if(backgroundImage == null || backgroundSprites == null || backgroundSprites.Length == 0)
        {
            return;
        }

        int index = GachaRatioInfoDatabase.GetRotationIndex(gachaRatioInfo, now, backgroundSprites.Length);
        if(index < 0 || backgroundSprites[index] == null)
        {
            return;
        }

        backgroundImage.sprite = backgroundSprites[index];
    }

    private void SetNemo(GachaRatioInfoDatabase.GachaRatioInfo gachaRatioInfo, List<int> pickupIds)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        if(nemoInfoDatabase == null)
        {
            return;
        }

        if(nemoImages != null)
        {
            for(int i = 0; i < nemoImages.Length; ++i)
            {
                if(nemoImages[i] == null)
                {
                    continue;
                }

                if(i >= pickupIds.Count)
                {
                    nemoImages[i].gameObject.SetActive(false);
                    continue;
                }

                NemoInfoDatabase.NemoInfoData nemoInfoData = nemoInfoDatabase.GetNemoInfo(pickupIds[i]);
                if(nemoInfoData.id == 0)
                {
                    Debug.LogError($"NemoGachaPickupBanner : NemoInfo 가 없습니다. id : {pickupIds[i]}");
                    continue;
                }

                Sprite sprite = GetNemoSprite(pickupIds[i], nemoInfoData.image);
                if(sprite != null)
                {
                    nemoImages[i].sprite = sprite;
                    nemoImages[i].gameObject.SetActive(true);
                }
            }
        }

        if(descriptionText != null)
        {
            List<string> names = new List<string>();
            for(int i = 0; i < pickupIds.Count; ++i)
            {
                NemoInfoDatabase.NemoInfoData nemoInfoData = nemoInfoDatabase.GetNemoInfo(pickupIds[i]);
                if(nemoInfoData.id != 0)
                {
                    names.Add(nemoInfoData.name);
                }
            }

            int floorCount = (int)NemoGachaFloorSystem.GetRewardGachaCount(gachaRatioInfo.floorStar);
            descriptionText.text = string.Format(descriptionFormat, floorCount, string.Join(nameSeparator, names));
        }
    }

    // NemoIcon.GetIcon 과 동일하게 Addressable 로 네모 스프라이트를 가져온다.
    public static Sprite GetNemoSprite(int id, string imagePath)
    {
        if(NEMO_SPRITE.ContainsKey(id))
        {
            return NEMO_SPRITE[id];
        }

        if(NemoIcon.ICON.ContainsKey(id))
        {
            return NemoIcon.ICON[id];
        }

        Sprite sprite = AddressableLoader.GetSprite(imagePath);
        if(sprite != null)
        {
            NEMO_SPRITE.Add(id, sprite);
        }
        return sprite;
    }
}
