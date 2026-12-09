using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Numerics;
using Coffee.UIExtensions;
using System.Linq;

public class NemoInfoUI : MonoBehaviour
{
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private NemoExpUI nemoExpUI;
    [SerializeField] private EquipmentIcon[] equipmentIcons;
    public EquipmentIcon[] EquipmentIcons => equipmentIcons;

    [SerializeField] private TextMeshProUGUI totalPowerText;
    [SerializeField] private NemoTypeGroup nemoTypeGroup;

    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private StatTextGroup statTextGroup;
    [SerializeField] private Star star;

    [SerializeField] private SkillRow[] skillRows;
    [SerializeField] private EquipmentShortRowList equipmentShortRowList;
    public EquipmentShortRowList EquipmentShortRowList => equipmentShortRowList;
    private NemoInfoDatabase nemoInfoDatabase;
    private NemoInfoDatabase.NemoStatData nemoStatData;
    private NemoInfoDatabase.NemoInfoData nemoInfoData;

    [SerializeField] private RedDot levelRedDot;
    [SerializeField] private RedDot gradeRedDot;

    [SerializeField] private UIParticle levelUpParticle;

    [SerializeField] private GameObject[] hasNemoObjects;

    private UserNemoDB userNemoDB;

    [SerializeField] private NemoLevelUpButton nemoLevelUpButton;

    [SerializeField] private NemoGradeUpButton nemoGradeUpButton;
    [SerializeField] private NemoAbilityInfoOpenButton nemoAbilityInfoOpenButton;
    [SerializeField] private UIParticle unlockParticle;

    private int nowTotalPower = 0;

    private DG.Tweening.Core.TweenerCore<int, int, DG.Tweening.Plugins.Options.NoOptions> expSetter;

    private int targetId;

    public void Start()
    {
        userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.OnChangeExpData.Subscribe(id =>
        {
            if(targetId == id)
            {
                RestoreLevel(id, userNemoDB.GetNemoData(id).level, userNemoDB.GetLevel(id));
            }
        }).AddTo(this);

        userNemoDB.OnChangeLevelData.Subscribe(id =>
        {
            if(targetId == id)
            {
                LevelUpSequence();
            }
        }).AddTo(this);

        userNemoDB.OnChangeGradeData.Subscribe(id =>
        {
            if(targetId == id)
            {
                GradeUpSequence();
            }
        }).AddTo(this);

        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        userEquipmentDB.EquipmentingNemoChange.Subscribe(tuple =>
        {
            if(tuple.nemoId == targetId)
            {
                RestoreStat();
            }
            SetEquipment();
        }).AddTo(this);

        NemoAbilityDatabase nemoAbilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();
        nemoAbilityDatabase.OnChangeNemoAbilityData.Subscribe(id =>
        {
            if(targetId == id)
            {
                RestoreStat();
            }
        }).AddTo(this);
    }

    public void RestoreLevel(int id, int realLevel, int specLevel)
    {

        levelText.text = "Lv." + specLevel.ToString();
        nemoExpUI.SetLevel(id, realLevel);
        nemoIcon.SetId(id);
        RestoreStat();
    }

    public void SetId(int id, int realLevel, int specLevel)
    {
        targetId = id;

        RestoreLevel(id, realLevel, specLevel);

        nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();

        nemoIcon.SetId(id);

        nemoInfoData = nemoInfoDatabase.GetNemoInfo(id);
        
        star.SetNemo(id);

        nameText.text = nemoInfoData.name;
        // descriptionText.text = nemoInfoData.description;
        SetEquipment();


        for(int i = 0; i < skillRows.Length; ++i)
        {
            skillRows[i].SetSkill(id, i);
        }
    
        nemoLevelUpButton.SetNemo(id);
        nemoGradeUpButton.SetNemo(id);

        Debug.Log("EQUIPLIST SET : " + id);
        equipmentShortRowList.Init(id);

        levelRedDot.SetPath("Nemo/Level/" + id);
        gradeRedDot.SetPath("Nemo/Grade/" + id);

        RestoreStat();
        userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        bool hasNemo = userNemoDB.HasNemo(targetId);
        for(int i = 0; i < hasNemoObjects.Length; ++i)
        {
            hasNemoObjects[i].SetActive(hasNemo);
        }

        nemoTypeGroup.SetId(id);
        nemoAbilityInfoOpenButton.SetId(id);
    }

    public void SetEquipment()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        int[] equipmentIndex = userEquipmentDB.GetEquipmentingEquipIndex(targetId);

        if(equipmentIndex != null)
        {
            for(int i = 0; i < equipmentIcons.Length; ++i)
            {
                if(equipmentIndex.Length <= i)
                {
                    equipmentIcons[i].SetEquipmentData(null);
                    continue;
                }
                equipmentIcons[i].SetEquipmentData(userEquipmentDB.GetEquipmentData(equipmentIndex[i]));
            }
        }
    }

    public void OnClcikAutoEquipment()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();

        userEquipmentDB.AutoEquip(targetId);

        SetEquipment();
    }

    public void RestoreStat()
    {
        SetDamageText(NemoStatGetter.GetNemoStatData(targetId));
    }

    public void SetDamageText(NemoInfoDatabase.NemoStatData nemoStatData)
    {
        
        statTextGroup.SetStat(nemoStatData, new NemoInfoDatabase.NemoStatData());

        if(expSetter != null)
        {
            expSetter.Kill();
            expSetter = null;
        }

        int textPower = nowTotalPower;
        nowTotalPower = NemoStatGetter.GetTotalPower(targetId);
        expSetter = DG.Tweening.DOTween.To(() => textPower, x => textPower = x, nowTotalPower, 0.2f).OnUpdate(() =>
        {
            totalPowerText.text = textPower.ToString("N0");
        }).OnComplete(() =>
        {
            totalPowerText.text = nowTotalPower.ToString("N0");
        });
    }

    public void LevelUpSequence()
    {
        int displayExp = (int)nemoExpUI.DisplayExp;
        int displayMaxExp = nemoExpUI.RequireExp;

        int nowExp = (int)userNemoDB.GetNemoData(targetId).exp;
        int nowRequireExp = nemoInfoDatabase.GetRequireExp(userNemoDB.GetNemoData(targetId).level);
        
        levelText.text = "Lv." + userNemoDB.GetLevel(targetId).ToString();

        DG.Tweening.DOTween.To(() => displayExp, x => displayExp = x, displayMaxExp, 0.2f).OnUpdate(() =>
        {
            nemoExpUI.SetJustValue(displayExp, displayMaxExp);
        }).OnComplete(() =>
        {
            int expTemp = 0;
            levelUpParticle.Play();
            RestoreStat();
            DG.Tweening.DOTween.To(() => expTemp, x => expTemp = x, nowExp, 0.2f).OnUpdate(() =>
            {
                nemoExpUI.SetJustValue(expTemp, nowRequireExp);
            });
        });
    }

    public void GradeUpSequence()
    {
        UnityEngine.Vector3 nowScale = star.transform.localScale;
        
        star.transform.DOScale(nowScale * 1.1f, 0.2f).OnComplete(() =>
        {
            star.SetNemo(this.targetId);
            nemoIcon.SetId(this.targetId);
            star.transform.DOScale(nowScale, 0.2f).OnComplete(() =>
            {
                RestoreStat();
            });
            levelUpParticle.Play();
            RestoreStat();
        });

        for(int i = 0; i < skillRows.Length; ++i)
        {
            if(skillRows[i].CheckUnlock(targetId, i))
            {
                unlockParticle.transform.position = skillRows[i].transform.position;
                unlockParticle.Play();
            }
        }
    }

    public void OnNextId()
    {
        int maxId = nemoInfoDatabase.NemoInfoDataDic.Values.Max(x => x.id);
        int nextId = targetId + 1;
        if(nextId > maxId)
        {
            nextId = 1001;
        }
        if(nextId > 0)
        {
            SetId(nextId, userNemoDB.GetNemoData(nextId).level, userNemoDB.GetLevel(nextId));
        }
    }

    public void OnPrevId()
    {
        int maxId = nemoInfoDatabase.NemoInfoDataDic.Values.Max(x => x.id);
        int minId = nemoInfoDatabase.NemoInfoDataDic.Values.Min(x => x.id);
        int prevId = targetId - 1;
        if(prevId < minId)
        {
            prevId = maxId;
        }
        if(prevId > 0)
        {
            SetId(prevId, userNemoDB.GetNemoData(prevId).level, userNemoDB.GetLevel(prevId));
        }
    }
}
