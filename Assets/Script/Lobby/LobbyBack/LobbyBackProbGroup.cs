using UnityEngine;
using UniRx;

public class LobbyBackProbGroup : MonoBehaviour
{
    [SerializeField] private QuickWorldButton quickWorldButton;
    [SerializeField] private Transform startYTransform;
    [SerializeField] private Transform peekYTransform;
    [SerializeField] private Transform endYTransform;

    [SerializeField] private Transform probFirstParent;
    [SerializeField] private Transform probLastParent;

    [SerializeField] private Vector2 leftXRange;
    [SerializeField] private Vector2 rightXRange;

    [SerializeField] private LobbyBackProbElement probElementPrefab;

    public void Start()
    {
        Observable.Timer(System.TimeSpan.FromSeconds(4f)).Repeat().Subscribe(_ =>
        {
            LobbyBackProbElement element = ObjectPool.Spawn<LobbyBackProbElement>(probElementPrefab, transform);
            element.SetWorld(quickWorldButton.TargetWorld);
            element.DoMove(GetRandomPos(true), 0, probFirstParent, probLastParent);
        }).AddTo(this);
        Observable.Timer(System.TimeSpan.FromSeconds(3f)).Repeat().Subscribe(_ =>
        {
            LobbyBackProbElement element = ObjectPool.Spawn<LobbyBackProbElement>(probElementPrefab, transform);
            element.SetWorld(quickWorldButton.TargetWorld);
            element.DoMove(GetRandomPos(false), 0, probFirstParent, probLastParent);
        }).AddTo(this);

        //spawn right
        for(int i = 0; i < 5; i++)
        {
            LobbyBackProbElement element = ObjectPool.Spawn<LobbyBackProbElement>(probElementPrefab, transform);
            element.SetWorld(quickWorldButton.TargetWorld);
            element.DoMove(GetRandomPos(true), i * 0.2f, probFirstParent, probLastParent);
        }

        //spawn left
        for (int i = 0; i < 5; i++)
        {
            LobbyBackProbElement element = ObjectPool.Spawn<LobbyBackProbElement>(probElementPrefab, transform);
            element.SetWorld(quickWorldButton.TargetWorld);
            element.DoMove(GetRandomPos(false), i * 0.2f, probFirstParent, probLastParent);
        }
    }

    public Vector3[] GetRandomPos(bool isRight)
    {
        float x = isRight ? Random.Range(rightXRange.x, rightXRange.y) : Random.Range(leftXRange.x, leftXRange.y);
        

        Vector3 startPos = new Vector3(x, startYTransform.localPosition.y, 0);
        Vector3 peekPos = new Vector3(isRight ? x + 50 : x - 50, peekYTransform.localPosition.y, 0);
        Vector3 endPos = new Vector3(isRight ? x + 270 : x - 270, endYTransform.localPosition.y, 0);
        return new Vector3[] { startPos, peekPos, endPos };
    }
}
