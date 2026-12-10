using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;
using System.Linq;


public class StageResultBlessing : MonoBehaviour
{
    public struct BlessingData : IResultObj
    {
        public int id;
    }
    //[SerializeField] private ArtifactIconButton artifactIconButton;
    
    [SerializeField] private BlessingImageIcon BlessingImageIcon;
    [SerializeField] private BlessingIconButton blessingIconButton;
    [SerializeField] private TMP_Text text;

    public void Init(BlessingData data)
    {
        BlessingImageIcon.SetId(data.id);
        blessingIconButton.SetId(data.id);
        BlessingInfoDB db = DatabaseCenter.Get<BlessingInfoDB>();
        BlessingInfoDB.Blessing blessing = db.BlessingDic[data.id];
        if (blessing.rarity == BlessingRarity.Legendary)
            text.text = "<color=yellow>";
        else if (blessing.rarity == BlessingRarity.Epic)
            text.text = "<color=#30c8ff>";
        else text.text = "<color=white>"; 
        
        text.text += blessing.name + "</color>\n";
        text.text += SteamText.T("stage.StageResultArtifact.1");
    }
}
