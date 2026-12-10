using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class FindGuild : MonoBehaviour
{
    [SerializeField] GameObject guildPanel;
    [SerializeField] TMP_InputField searchInput;
    public void OnEnable()
    {
        SearchGuild();
    }

    public void SearchGuild()
    { }
    void DestroyGuildPanel()
    {
        for(int i=1;i<guildPanel.transform.parent.childCount;i++)
        {
            Destroy(guildPanel.transform.parent.GetChild(i).gameObject);
        }
    }
    public void SearchGuildToName()
    { }
}
