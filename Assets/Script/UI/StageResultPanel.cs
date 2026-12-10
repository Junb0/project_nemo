using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI.Extensions;

public class StageResultPanel : MonoBehaviour
{
    public struct ResultFormat
    {
        public struct UnitFormat
        {
            public int unitID;
            public int preLevel;
            public int preExp;
            public int postLevel;
            public int postExp;
            public int totalDealt;
        }

        public UnitFormat[] unitFormats;
        public KeyValuePair<int, ItemsData>[] rewardItems;

        public bool isClear;

        public int prePlayerLevel;
        public int prePlayerExp;
        public int postPlayerLevel;
        public int postPlayerExp;
    }

    [SerializeField]
    private StageResultStatistics stageResultStatistics;

    [SerializeField]
    private GameObject[] objectStars;

    [SerializeField]
    private string[] starDescriptionTexts;

    [SerializeField]
    private GameObject[] objectRewards;

    [SerializeField]
    private GameObject objectPlayerLevel;
    [SerializeField]
    private GameObject[] objectUnits;

    [SerializeField]
    private GameObject rollingStar;
    [SerializeField]
    private NemoIcon nemoIcon;
    [SerializeField]
    StageResultIcon stageResultIcon;
    [SerializeField]
    private TMP_Text textPlayerNickname;
    private Animation cacheAnimation;

    private Coroutine sequenceHandler = null;

    private bool isSequencePaused = false;

    private ResultFormat resultFormat;

    private void Awake()
    {
        cacheAnimation = GetComponent<Animation>();
    }

    // This is for testing purpose, remove this function when the panel is used in the game
    private void Start()
    {
        // ResultFormat format = new ResultFormat();
        // format.unitFormats = new ResultFormat.UnitFormat[objectUnits.Length];
        // for (int i = 0; i < objectUnits.Length; ++i)
        // {
        //     format.unitFormats[i] = new ResultFormat.UnitFormat();
        //     format.unitFormats[i].unitID = 1001 + i;
        //     format.unitFormats[i].preLevel = 1;
        //     format.unitFormats[i].preExp = 0;
        //     format.unitFormats[i].postLevel = Random.Range(2, 10);
        //     format.unitFormats[i].postExp = 500;
        //     format.unitFormats[i].totalDealt = Random.Range(1000, 10000);
        // }
        // format.prePlayerLevel = 1;
        // format.prePlayerExp = 0;
        // format.postPlayerLevel = 3;
        // format.postPlayerExp = 100;
        // SetFormat(format);
    }

    private void OnEnable()
    {
        for (int i = 0; i < objectStars.Length; i++)
        {
            objectStars[i].GetComponent<TooltipTrigger>().text = starDescriptionTexts[i];
        }

        if (sequenceHandler != null)
        {
            StopCoroutine(sequenceHandler);
        }
        sequenceHandler = StartCoroutine(CoroutineShowSequence());
        if (SteamResult.ShouldShow) SteamResult.Show(this, resultFormat); // 스팀판: 이 창은 숨기고 판 번호 · 지역 · 훈장을 보여 준다
    }

    public void SetFormat(ResultFormat format)
    {
        resultFormat = format;
        StageResultUnit playerUnit = objectPlayerLevel.GetComponent<StageResultUnit>();
        playerUnit.SetUnit(0);
        playerUnit.SetExpFraction(ToPlayerFraction(resultFormat.prePlayerLevel, resultFormat.prePlayerExp));
        for (int i = 0; i < objectUnits.Length; ++i)
        {
            if (i >= format.unitFormats.Length)
            {
                objectUnits[i].SetActive(false);
                continue;
            }
            objectUnits[i].SetActive(true);
            StageResultUnit stageResultUnit = objectUnits[i].GetComponent<StageResultUnit>();
            stageResultUnit.SetUnit(format.unitFormats[i].unitID);
            Debug.Log($"Setting unit {format.unitFormats[i].unitID} with preLevel={format.unitFormats[i].preLevel}, preExp={format.unitFormats[i].preExp}, postLevel={format.unitFormats[i].postLevel}, postExp={format.unitFormats[i].postExp}");
            stageResultUnit.SetExpFraction(ToFraction(format.unitFormats[i].preLevel, format.unitFormats[i].preExp));
        }
        if (format.isClear)
        {
            rollingStar.SetActive(true);
        }
        else
        {
            rollingStar.SetActive(false);
        }
        stageResultIcon.Init(format.isClear);

        textPlayerNickname.text = OfflinePlayer.NickName;

        stageResultStatistics.SetResultFormat(format);
        PlayerIconDB playerIconDB = DatabaseCenter.Get<PlayerIconDB>();
        nemoIcon.SetId(playerIconDB.GetIconID()+1000);
    }

    public void PauseSequence()
    {
        isSequencePaused = true;
        foreach (AnimationState state in cacheAnimation)
        {
            state.speed = 0;
        }
    }

    public void ResumeSequence()
    {
        isSequencePaused = false;
        foreach (AnimationState state in cacheAnimation)
        {
            state.speed = 1;
        }
    }

    private IEnumerator WaitforPause()
    {
        return new WaitUntil(() => isSequencePaused);
    }

    private IEnumerator CoroutineShowSequence()
    {
        cacheAnimation.Play();

        ResumeSequence();
        /*yield return WaitforPause();

        // Showing Stars
        for (int i = 0; i < objectStars.Length; ++i)
        {
            objectStars[i].GetComponent<Animation>().Play();
            yield return new WaitForSeconds(0.5f);
        }

        yield return new WaitForSeconds(0.5f);

        ResumeSequence();*/
        yield return WaitforPause();

        yield return new WaitForSeconds(0.2f);
        float prePlayerFraction = ToPlayerFraction(resultFormat.prePlayerLevel, resultFormat.prePlayerExp);
        float postPlayerFraction = ToPlayerFraction(resultFormat.postPlayerLevel, resultFormat.postPlayerExp);
        float durationMax = objectPlayerLevel.GetComponent<StageResultUnit>().StartCoroutineExpBar(prePlayerFraction, postPlayerFraction);
    
        yield return new WaitForSeconds(durationMax + 0.5f);

        ResumeSequence();
        yield return WaitforPause();
        // Showing Rewards
        for (int i = 0; i < objectRewards.Length; ++i)
        {
            if (i >= resultFormat.rewardItems.Length )
            {
                objectRewards[i].SetActive(false);
                continue;
            }
            objectRewards[i].SetActive(true);
            objectRewards[i].GetComponent<Animation>().Play();
            if (objectRewards[i].TryGetComponent<ItemIconUI>(out ItemIconUI itemIconUI))
            {
                itemIconUI.SetItem(resultFormat.rewardItems[i].Key, resultFormat.rewardItems[i].Value.value);
            }
            yield return new WaitForSeconds(0.1f);
        }

        yield return new WaitForSeconds(0.5f);

        ResumeSequence();
        yield return WaitforPause();

        yield return new WaitForSeconds(0.2f);
        // Showing Experience Bars
        for (int i = 0; i < objectUnits.Length; ++i)
        {
            if(i >= resultFormat.unitFormats.Length)
            {
                continue;
            }

            float preFraction = ToFraction(resultFormat.unitFormats[i].preLevel, resultFormat.unitFormats[i].preExp);
            float postFraction = ToFraction(resultFormat.unitFormats[i].postLevel, resultFormat.unitFormats[i].postExp);
            float duration = objectUnits[i].GetComponent<StageResultUnit>().StartCoroutineExpBar(preFraction, postFraction);
            durationMax = duration;
        }

        yield return new WaitForSeconds(durationMax + 0.5f);

        ResumeSequence();
        yield return WaitforPause();

        // Showing Buttons
        yield return new WaitForSeconds(0.5f);
    }

    private float ToPlayerFraction(int level, int exp)
    {
        PlayerLevelInfoDatabase playerLevelInfoDatabase = DatabaseCenter.Get<PlayerLevelInfoDatabase>();
        int req = playerLevelInfoDatabase.GetRequireExp(level);
        return level + exp / (float)req;
    }

    private float ToFraction(int level, int exp)
    {
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        int totalExp = nemoInfoDB.GetRequireExp(level);
        Debug.Log($"ToFraction: level={level}, exp={exp}, totalExp={totalExp}");
        return level + (float)exp / totalExp;
    }

    public void OnLobby()
    {
        Time.timeScale = 1;
        Timer.StopAll();
            var list = AttObject.Instances;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                Destroy(list[i].gameObject);
            }
        UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(3);
        UnityEngine.SceneManagement.SceneManager.LoadScene(2, UnityEngine.SceneManagement.LoadSceneMode.Additive);
    }
}
