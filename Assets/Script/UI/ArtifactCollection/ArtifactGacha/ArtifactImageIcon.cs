using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;

public class ArtifactImageIcon : MonoBehaviour
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image artifactImage;

    public void SetId(int id, EnchantType enchantType)
    {
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        ArtifactInfoDB.Artifact artifact = artifactInfoDB.ArtifactDic[id];
        backgroundImage.sprite  = AddressableLoader.GetSprite("ArtifactBack/" + artifact.grade);
        artifactImage.sprite = AddressableLoader.GetSprite("Artifact/Sprite" + id);
    }
}
//Equipment/Grade_4