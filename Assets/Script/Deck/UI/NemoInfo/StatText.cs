using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StatText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statText;
    [SerializeField] private string prefix = "";
    [SerializeField] private string suffix = "";
    [SerializeField] private string format = "";

    public void SetStat(int stat, int addStat)
    {
        if(addStat == 0)
            statText.text = stat.ToString(format) + suffix;
        else
            statText.text = stat.ToString(format) + suffix + "\n+ <color=\"blue\">" + addStat.ToString(format) + suffix + "</color>";
    }

    public void SetStat(float stat, float addStat)
    {
        if(addStat == 0)
            statText.text = stat.ToString(format) + suffix;
        else
            statText.text = stat.ToString(format) + suffix + "\n+ <color=\"blue\">" + addStat.ToString(format) + suffix + "</color>";
    }
    public void SetStat(int[] stat, int[] addStat)
    {
        if(stat == null)
        {
            statText.text = "0" + suffix;
            return;
        }
        if(addStat == null)
        {
            if(stat.Length >= 1)
                statText.text = stat[0].ToString(format) + suffix;
            return;
        }

        if(stat.Length >= 1 && addStat.Length >= 1)
        {
            if(addStat[0] == 0)
                statText.text = stat[0].ToString(format) + suffix;
            else
                statText.text = stat[0].ToString(format) + suffix + "\n+ <color=\"blue\">" + addStat[0].ToString(format) + suffix + "</color>";
        }
    }

    public void SetStat(float[] stat, float[] addStat)
    {
        if(stat == null)
        {
            statText.text = "0" + suffix;
            return;
        }
        if(addStat == null)
        {
            if(stat.Length >= 1)
                statText.text = stat[0].ToString(format) + suffix;
            return;
        }
        if(stat.Length >= 1 && addStat.Length >= 1)
        {
            if(addStat[0] == 0)
                statText.text = stat[0].ToString(format) + suffix;
            else
                statText.text = stat[0].ToString(format) + suffix + "\n+ <color=\"blue\">" + addStat[0].ToString(format) + suffix + "</color>";
        }
    }
}
