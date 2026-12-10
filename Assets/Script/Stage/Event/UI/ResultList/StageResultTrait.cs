using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;
using System.Linq;


public class StageResultTrait : MonoBehaviour
{
    public struct TraitData : IResultObj
    {
        public int id;
        public int level;
        public bool random;
    }
    //[SerializeField] private ArtifactIconButton artifactIconButton;
    
    [SerializeField] private TraitSlot traitSlot;
    [SerializeField] private TMP_Text text;

    public void Init(StageTrait data)
    {
        traitSlot.SetTrait(data);

        if (data == null)
        {
            text.text = SteamText.T("stage.StageResultTrait.1");
            return;
        }   
        text.text = "<color=red>" + data.trait.name + "</color>\n";
        text.text += data.level + SteamText.T("stage.StageResultTrait.2");
    }
}
