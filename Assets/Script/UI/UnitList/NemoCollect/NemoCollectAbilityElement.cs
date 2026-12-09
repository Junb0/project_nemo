using UnityEngine;
using TMPro;
using UniRx;

public class NemoCollectAbilityElement : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI starText;
    [SerializeField] private TextMeshProUGUI abilityText;
    [SerializeField] private GameObject lockObject;
    [SerializeField] private GameObject canUnlockObject;
    [SerializeField] private GameObject notEnoughObject;
    public Subject<NemoCollectAbilityInfo> OnClickSubject = new Subject<NemoCollectAbilityInfo>();

    private NemoCollectAbilityInfo currentAbilityInfo;
    public void SetData(NemoCollectAbilityInfo abilityInfo, int maxStar)
    {
        OutGameValueInfoDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();
        currentAbilityInfo = abilityInfo;
        starText.text = abilityInfo.star.ToString();
        abilityText.text = outGameValueDatabase.GetOutGameValueText(abilityInfo.out_game_type, abilityInfo.out_game_value);
    }

    public void SetNotEnough(bool notEnough)
    {
        notEnoughObject.SetActive(notEnough);
    }

    public void SetLock(bool isLock)
    {
        lockObject.SetActive(isLock);
    }

    public void SetCanUnlock(bool canUnlock)
    {
        canUnlockObject.SetActive(canUnlock);
    }
    
    public void OnClick()
    {
        OnClickSubject.OnNext(currentAbilityInfo);
    }
}
