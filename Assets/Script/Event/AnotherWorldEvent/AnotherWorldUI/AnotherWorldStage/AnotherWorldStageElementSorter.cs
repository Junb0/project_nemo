using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class AnotherWorldStageElementSorter : MonoBehaviour
{
    [Inject] private AnotherWorldEventSystem anotherWorldEventSystem;
    [SerializeField] private List<AnotherWorldStageElement> stageElements = new List<AnotherWorldStageElement>();
    [SerializeField] private float maxY;
    [SerializeField] private float minY;
    [SerializeField] private Transform lineParent;

    [SerializeField] private GameObject linePrefab;
    [SerializeField] private ScrollRect scrollRect;

    public void Start()
    {
        Sort();
        
        Observable.NextFrame().Subscribe(_ => SpawnLine()).AddTo(this);

        scrollRect.horizontalNormalizedPosition = anotherWorldEventSystem.StageSystem.GetLastClearStage() / (float)AnotherWorldStageSystem.MAX_STAGE;
    }
    public void Sort()
    {
        for(int i = 0; i < stageElements.Count; ++i)
        {
            float rate = i / (float)(stageElements.Count - 1);
            float sinY = Mathf.Sin(rate * 10 * i);
            float y = Mathf.Lerp(minY, maxY, (sinY + 1) / 2f);
            stageElements[i].transform.localPosition = new Vector3(stageElements[i].transform.localPosition.x, y, stageElements[i].transform.localPosition.z);
        }
    }

    public void SpawnLine()
    {
        for(int i = 0; i < stageElements.Count - 1; ++i)
        {
            if(stageElements.Count <= i + 1)
            {
                break;
            }

            GameObject line = ObjectPool.Spawn(linePrefab, lineParent);
            line.gameObject.SetActive(true);
            line.transform.SetAsFirstSibling();
            line.transform.localScale = Vector3.one;
            line.transform.position = (stageElements[i].transform.position + stageElements[i + 1].transform.position) / 2;
            
            line.transform.right = stageElements[i + 1].transform.position - stageElements[i].transform.position;
        }
    }
}
