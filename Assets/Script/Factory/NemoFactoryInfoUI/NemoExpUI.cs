using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Numerics;
public class NemoExpUI : MonoBehaviour
{
    [SerializeField] private SlicedFilledImage levelProgressImage;
    [SerializeField] private TextMeshProUGUI expText;
    private NemoInfoDatabase nemoInfoDatabase;
    private UserNemoDB userNemoDB;

    private int nemoId = 0;
    private int level = 0;
    private BigInteger exp = 0;

    private int requireExp = 0;
    public int RequireExp => requireExp;

    private int displayLevel = 0;
    private BigInteger displayExp = 0;
    public int DisplayLevel => displayLevel;
    public BigInteger DisplayExp => displayExp;
    public void SetLevel(int nemoId, int level)
    {
        nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        this.nemoId = nemoId;
        this.level = level;

        exp = userNemoDB.GetNemoData(nemoId).exp;
        requireExp = nemoInfoDatabase.GetRequireExp(level);
        expText.text = string.Format("{0}/{1}", exp, requireExp);

        levelProgressImage.fillAmount = (float)exp / requireExp;

        displayLevel = level;
        displayExp = exp;
    }

    public void SetJustValue(BigInteger count, int maxCount)
    {
        levelProgressImage.fillAmount = (float)count / maxCount;
        expText.text = count + "/" + maxCount;
    }
}
