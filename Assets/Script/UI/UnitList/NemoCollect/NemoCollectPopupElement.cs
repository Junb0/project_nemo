using UnityEngine;
using TMPro;
using UniRx;

public class NemoCollectPopupElement : MonoBehaviour
{
    [SerializeField] private NemoIcon[] nemoIcons;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI starText;
    [SerializeField] private GameObject[] lockIcons;
    [SerializeField] private GameObject[] groupObject;

    [SerializeField] private RedDot redDot;
    public Subject<int> OnClickSubject = new Subject<int>();
    private int currentId;

    public void SetData(int id)
    {
        currentId = id;
        NemoCollectInfoDatabase nemoCollectInfoDatabase = DatabaseCenter.Get<NemoCollectInfoDatabase>();
        NemoCollectInfo collectInfo = nemoCollectInfoDatabase.GetNemoCollectInfo(id);
        NemoCollectDB nemoCollectDB = DatabaseCenter.Get<NemoCollectDB>();

        titleText.text = collectInfo.title;

        int[] targetNemoIDs = collectInfo.GetTargetNemoIDs();

        int star = nemoCollectDB.GetNemoStar(id);

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        for (int i = 0; i < targetNemoIDs.Length; i++)
        {
            nemoIcons[i].gameObject.SetActive(true);
            groupObject[i].SetActive(true);
            nemoIcons[i].SetId(targetNemoIDs[i]);

            lockIcons[i].SetActive(!userNemoDB.HasNemo(targetNemoIDs[i]));
        }

        for(int i = targetNemoIDs.Length; i < nemoIcons.Length; i++)
        {
            nemoIcons[i].gameObject.SetActive(false);
            groupObject[i].SetActive(false);
        }   

        NemoCollectAbilityInfo[] abilityInfos = nemoCollectInfoDatabase.GetAllCollectAbilityInfo(id);
        int maxStar = 0;
        for(int i = 0; i < abilityInfos.Length; i++)
        {
            if(abilityInfos[i].star > maxStar)
                maxStar = abilityInfos[i].star;
        }

        starText.text = star.ToString() + "/" + maxStar.ToString();
        redDot.SetPath(NemoCollectDB.REDDOT_PATH + id.ToString());
    }   

    public void OnClick()
    {
        OnClickSubject.OnNext(currentId);
    } 
}
