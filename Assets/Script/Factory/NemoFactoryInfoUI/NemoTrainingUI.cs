using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;
using System.Numerics;

public class NemoTrainingUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private DisplayUnitElement nemoIcon;
    [SerializeField] private NemoExpUI nemoExpUI;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI nextLevelText;

    [SerializeField] private Button upgradeButton;

    [SerializeField] private TextMeshProUGUI powerText;
    [SerializeField] private TextMeshProUGUI nextPowerText;

    [SerializeField] private TicketTableUI[] ticketTableUI;

    private System.IDisposable levelSimulationDisposable;

    private NemoInfoDatabase nemoInfoDatabase;
    private UserNemoDB userNemoDB;

    private int nemoId = 0;
    private int level = 0;
    private BigInteger exp = 0;
    private int requireExp = 0;

    private int displayLevel = 0;
    private BigInteger displayExp = 0;

    [SerializeField] private StatTextGroup statTextGroup;

    public void Awake()
    {
        nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        ticketTableUI.Select(t => t.OnChangeTicket).Merge().Subscribe(id =>
        {
            SimulateExp(GetAllExp());
        });
    }

    public BigInteger GetAllExp()
    {
        BigInteger value;
        for(int i = 0; i < ticketTableUI.Length; ++i)
        {
            value = ticketTableUI[i].GetExp();
        }

        return value;
    }

    public void SetLevel(int nemoId, int level)
    {
        nemoIcon.SetId(nemoId);
        this.nemoId = nemoId;
        this.level = level;

        nameText.text = nemoInfoDatabase.GetNemoInfo(nemoId).name;

        levelText.text = level.ToString();
        exp = userNemoDB.GetNemoData(nemoId).exp;
        requireExp = nemoInfoDatabase.GetRequireExp(level);

        nemoExpUI.SetLevel(nemoId, level);

        displayLevel = level;
        displayExp = exp;
        
        SetStatGroup();
        SimulateExp(GetAllExp());
    }
    
    public void SimulateExp(BigInteger addExp)
    {
        displayExp = exp;
        displayLevel = level;
        int req = nemoInfoDatabase.GetRequireExp(displayLevel);
        while(addExp > 0)
        {
            if((displayExp + addExp) >= req)
            {
                addExp -= req - displayExp;
                displayExp = 0;
                displayLevel++;
                req = nemoInfoDatabase.GetRequireExp(displayLevel);
            }
            else
            {
                displayExp += addExp;
                addExp = 0;
            }
        }

        // levelText.text = "LEVEL" + level + "->" + displayLevel;
        nemoExpUI.SetJustValue(displayExp, req);
        
        SetStatGroup();

        upgradeButton.interactable = addExp > 0;
    }

    public void SetStatGroup()
    {
        NemoInfoDatabase.NemoStatData defaultStat = NemoStatGetter.GetNemoStatData(nemoId);
        NemoInfoDatabase.NemoStatData addStat = NemoStatGetter.GetNemoStatData(nemoId, displayLevel);

        statTextGroup.SetStat(defaultStat, addStat);
        int beforePower = NemoStatGetter.GetTotalPower(defaultStat,nemoId);
        int afterPower = NemoStatGetter.GetTotalPower(addStat,nemoId);

        powerText.text = beforePower.ToString();
        nextPowerText.text = afterPower.ToString();
        
        levelText.text = level.ToString();
        nextLevelText.text = displayLevel.ToString();
    }

    public void OnUpgrade()
    {
        if(nemoId == 0)
        {
            return;
        }

        userNemoDB.SetExp(nemoId, displayExp);
        userNemoDB.SetLevel(nemoId, displayLevel);
        
        for(int i = 0; i < ticketTableUI.Length; ++i)
        {
            ticketTableUI[i].UseTicket();
        }
        
        SetLevel(nemoId, userNemoDB.GetNemoData(nemoId).level);
        
        SetStatGroup();
    }
}
