using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;
using System.Linq;


public class StageResultArtifact : MonoBehaviour
{
    public struct ArtifactData : IResultObj
    {
        public int id;
        public int grade;
        public EnchantType enchantType;
    }
    [SerializeField] private ArtifactIconButton artifactIconButton;
    [SerializeField] private ArtifactImageIcon artifactImageIcon;
    [SerializeField] private TMP_Text text;

    public void Init(ArtifactData data)
    {
        artifactIconButton.SetId(data.id, data.enchantType);
        artifactImageIcon.SetId(data.id, data.enchantType);
        ArtifactInfoDB db = DatabaseCenter.Get<ArtifactInfoDB>();
        text.text = SteamText.T("stage.StageResultArtifact.1");
    }
    public void SelectInit(int grade)
    {
        artifactIconButton.gameObject.SetActive(false);
        artifactImageIcon.gameObject.SetActive(false);
        text.text = SteamText.T("stage.StageResultArtifact.2");
    }
}
