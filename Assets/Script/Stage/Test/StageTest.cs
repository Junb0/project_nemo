using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageTest : MonoBehaviour
{
    [System.Serializable]
    public struct NemoTestData
    {
        public int id;
        public bool[] isOnSkill;
        public Vector3 pos;
        public NemoInfoDatabase.NemoStatData nemoTestSet;   
    }

    [SerializeField] private NamoDeckCreate namoDeckCreate;
    [SerializeField] private NamoCreateManager namoCreateManager;
    // [SerializeField] private DealGraph dealGraph;

    private List<Namo> enemyList = new List<Namo>();

    [Header("TEST MODE")]
    [SerializeField] private StageTest.NemoTestData[] nemoTestData;
    [Header("Enemy Info")]
    [SerializeField] private NemoTestData enemyData;
    [Header("Enemy Count")]
    [SerializeField] private int enemyCount;
    

    private NemoInfoDatabase.NemoStatData temp;
    public void Awake()
    {
        NemoStageStatGetter.Init();
        temp = new NemoInfoDatabase.NemoStatData();
        temp.skillCoolTime = new float[3] { 0, 0, 0 };
        temp.skillDamage = new float[3] { 0, 0, 0 };
    }

    public void ClearAll()
    {
        namoDeckCreate.ClearNamo();
        ClearEnemy();
    }

    public void SpawnOwn()
    {
        namoDeckCreate.ClearNamo();
        SpawnOwnTest();
    }

    private void SpawnOwnTest()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();

        int[] ids = new int[enemyCount];
        for(int i = 0; i < nemoTestData.Length; ++i)
        {
            namoDeckCreate.Spawn(nemoTestData[i].id, nemoTestData[i].pos, nemoTestData[i].nemoTestSet, temp, nemoTestData[i].isOnSkill[0], nemoTestData[i].isOnSkill[1], nemoTestData[i].isOnSkill[2]);
        }

        // dealGraph.SetNemos(namoDeckCreate.CreatedNamoList.ToArray(), ids);
    }

    public void SpawnEnemy()
    {
        ClearEnemy();
        for(int i = 0; i < enemyCount; ++i)
        {
            Namo namo = namoCreateManager.CreateBlack(Vector3.up * 1.5f + Vector3.right * i * 0.2f + Vector3.right * -enemyCount / 2f * 0.2f, "Nemo/" + enemyData.id);
            enemyList.Add(namo);
            namo.SetStatData(enemyData.nemoTestSet, temp, -1,enemyData.isOnSkill[0], enemyData.isOnSkill[1], enemyData.isOnSkill[2], enemyData.id);
        }
    }

    public void ClearEnemy()
    {
        for(int i = 0; i < enemyList.Count; ++i)
        {
            if(enemyList[i].gameObject != null)
            {
                Destroy(enemyList[i].gameObject);
            }
        }
        enemyList.Clear();
    }
}
