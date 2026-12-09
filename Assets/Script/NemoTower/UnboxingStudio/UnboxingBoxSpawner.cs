using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class UnboxingBoxSpawner : MonoBehaviour
{
    [SerializeField] private UnboxingBox whiteBox;
    [SerializeField] private UnboxingBox greenBox;
    [SerializeField] private UnboxingBox blueBox;
    [SerializeField] private UnboxingBox specialBox;

    [SerializeField] private Transform spawnTransfrom;

    private List<UnboxingBox> unboxingBoxes = new List<UnboxingBox>();
    private CompositeDisposable disposables = new CompositeDisposable();

    public void ClearBox()
    {
        for (int i = 0; i < unboxingBoxes.Count; i++)
        {
            ObjectPool.Recycle(unboxingBoxes[i]);
        }
        unboxingBoxes.Clear();
    }

    public UnboxingBox GetBox(int index)
    {
        switch (index)
        {
            case 0:
                return whiteBox;
            case 1:
                return greenBox;
            case 2:
                return blueBox;
            case 3:
                return specialBox;
            default:
                return whiteBox;
        }
    }

    //15 5 3 1
    public UnboxingBox GetRandomBox()
    {
        int random = Random.Range(0, 24);

        if (random < 15)
        {
            return whiteBox;
        }
        else if (random < 20)
        {
            return greenBox;
        }
        else if (random < 23)
        {
            return blueBox;
        }
        else
        {
            return specialBox;
        }
    }

    public int GetDustCount(int id)
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        OutGameValueDatabase.OutGameValueData data = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.UnboxingDustAddPer);
        float addper = data.value1 / 100f;
        switch (id)
        {
            case 0:
                return (int)(50 + 50 * addper);
            case 1:
                return (int)(150 + 150 * addper);
            case 2:
                return (int)(500 + 500 * addper);
            case 3:
                return (int)(300 + 300 * addper);
            default:
                return 1;
        }
    }

    public int GetMaxHp(int id)
    {
        switch (id)
        {
            case 0:
                return 1;
            case 1:
                return 2;
            case 2:
                return 4;
            case 3:
                return 2;
            default:
                return 1;
        }
    }

    public void InitMap(UnboxingDatabase.BoxData[] inputData)
    {
        if(inputData == null)
        {
            ReLoadMap();
        }
        else
        {
            if(inputData.Length == 0)
            {
                ReLoadMap();
                return;
            }
            LoadMap(inputData);
        }
    }

    public void ReLoadMap()
    {
        unboxingBoxes.Clear();
        disposables.Clear();
        int randomCount = Random.Range(4, 9);

        for (int i = 0; i < randomCount; i++)
        {
            UnboxingBox box = GetRandomBox();
            SpawnBox(box, GetMaxHp(box.Id), new Vector3(Random.Range(-.5f, .5f), Random.Range(0, 1.5f), 0));
        }
    }

    public void SpawnBox(UnboxingBox boxPrefab, int hp, Vector3 pos)
    {
        UnboxingBox newBox = ObjectPool.Spawn(boxPrefab, spawnTransfrom);
        newBox.transform.localScale = boxPrefab.transform.localScale;
        newBox.transform.localPosition = pos;
        unboxingBoxes.Add(newBox);
        newBox.SetHp(hp);
        Rigidbody2D rigidbody2D = newBox.GetComponent<Rigidbody2D>();
        rigidbody2D.linearVelocity = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
        rigidbody2D.angularVelocity = Random.Range(-200f, 200f);

        disposables.Add(newBox.OnDead.Subscribe((box) =>
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.AddItem(51, GetDustCount(box.Id));

            DivideBox(box);
            unboxingBoxes.Remove(box);

            if(unboxingBoxes.Count == 0)
            {
                ReLoadMap();
            }
        }));
    }

    public void DivideBox(UnboxingBox box)
    {
        if(box.Id == 0 || box.Id == 3)
        {
            return;
        }
        
        int targetId = box.Id - 1;
        UnboxingBox targetBox = GetBox(targetId);
        SpawnBox(targetBox, GetMaxHp(targetBox.Id), box.transform.localPosition);
        SpawnBox(targetBox, GetMaxHp(targetBox.Id), box.transform.localPosition);
    }

    public void LoadMap(UnboxingDatabase.BoxData[] boxDatas)
    {
        unboxingBoxes.Clear();
        disposables.Clear();
        for (int i = 0; i < boxDatas.Length; i++)
        {
            if(boxDatas[i] == null)
            {
                continue;
            }
            UnboxingBox box = GetBox(boxDatas[i].id);
            SpawnBox(box, boxDatas[i].hp, new Vector3(Random.Range(-.5f, .5f), Random.Range(0, 1.5f), 0));
        }

        if(unboxingBoxes.Count == 0)
        {
            ReLoadMap();
        }
    }

    public void SaveMap()
    {
        UnboxingDatabase.BoxData[] boxDatas = new UnboxingDatabase.BoxData[unboxingBoxes.Count];
        for (int i = 0; i < unboxingBoxes.Count; i++)
        {
            boxDatas[i] = new UnboxingDatabase.BoxData();
            boxDatas[i].id = unboxingBoxes[i].Id;
            boxDatas[i].hp = unboxingBoxes[i].Hp;
        }
        UnboxingDatabase unboxingDatabase = DatabaseCenter.Get<UnboxingDatabase>();
        unboxingDatabase.SetMap(boxDatas);
    }
}
