
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
public class VillageUnitImage : MonoBehaviour
{
    [SerializeField] private Image unitImage;
    private int unitId;

    private Transform[] pathPoints;
    private int currentPathIndex = 0;
    [SerializeField] private GameObject textBubble;
    [SerializeField] private TextMeshProUGUI textBubbleText;
    public void SetUnitImage(int unitId)
    {
        this.unitId = unitId;
        VillageNemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<VillageNemoInfoDatabase>();
        unitImage.sprite = nemoInfoDatabase.GetSprite(unitId);

        unitImage.SetNativeSize();
        textBubble.SetActive(false);
    }

    public void SetPathPoints(Transform[] pathPoints)
    {
        this.pathPoints = pathPoints;
        currentPathIndex = Random.Range(0, pathPoints.Length);
        transform.position = pathPoints[currentPathIndex].position;

        RandomMove();
    }

    public void OnClick()
    {
        if (unitId != 0)
        {
            VillageNemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<VillageNemoInfoDatabase>();
            string randomText = nemoInfoDatabase.GetRandomText(unitId);
            if(string.IsNullOrEmpty(randomText))
            {
                return;
            }
            textBubbleText.text = randomText;
            textBubble.SetActive(true);
            textBubble.transform.localScale = Vector3.zero;
            textBubble.transform.DOKill();
            textBubble.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                DOVirtual.DelayedCall(2f, () =>
                {
                    textBubble.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack).OnComplete(() =>
                    {
                        textBubble.SetActive(false);
                    });
                });
            });
        }
    }

    public void RandomMove()
    {
        if (pathPoints == null || pathPoints.Length == 0)
            return;

        currentPathIndex = (currentPathIndex + 1) % pathPoints.Length;

        Vector3 dir = pathPoints[currentPathIndex].position - transform.position;
        if (dir.x > 0)
        {
            unitImage.transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            unitImage.transform.localScale = new Vector3(1, 1, 1);
        }
        transform.DOKill();
        transform.DOLocalMove(pathPoints[currentPathIndex].localPosition, Random.Range(7f, 15f)).SetEase(Ease.Linear).OnComplete(RandomMove);
    }
}
