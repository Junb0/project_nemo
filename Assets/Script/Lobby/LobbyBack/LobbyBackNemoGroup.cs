using System.Linq;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UniRx;

public class LobbyBackNemoGroup : MonoBehaviour
{
    [SerializeField] private Transform[] nemoPoints;
    [SerializeField] private VillageUnitImage[] villageUnitImages;

    public void Start()
    {
        SetNemos();

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        userDeckDB.OnDeckDataChange.Subscribe(_ =>
        {
            SetNemos();
        }).AddTo(this);
    }

    public void SetNemos()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();

        int[] nemos = userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType()).nemoPosition.Keys.ToArray();
        float[] yRandoms = new float[] { 20f, -20f, 30f, -30f};
        for(int i = 0; i < villageUnitImages.Length; i++)
        {
            if (i < nemos.Length)
            {
                villageUnitImages[i].SetUnitImage(nemos[i]);
                // villageUnitImages[i].SetPathPoints(new Transform[] { nemoPoints[i] });
                villageUnitImages[i].gameObject.SetActive(true);
                villageUnitImages[i].transform.DOKill();
                villageUnitImages[i]
                    .transform.DOLocalMoveY(villageUnitImages[i].transform.localPosition.y + yRandoms[Random.Range(0, yRandoms.Length)],
                        Random.Range(1f, 3f))
                        .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            }
            else
            {
                villageUnitImages[i].gameObject.SetActive(false);
                villageUnitImages[i].transform.DOKill();
            }
        }
    }
}
