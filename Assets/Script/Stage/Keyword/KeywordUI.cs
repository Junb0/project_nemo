using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
using UnityEngine.UI;

public class KeywordUI : MonoBehaviour
{
    private NamoDeckCreate namoDeckCreate;
    [SerializeField] private NemoIcon nemoIcon;

    [SerializeField] private Image[] artifact;
    [SerializeField] private int index;
    void Start()
    {
        namoDeckCreate = StageBinder.namoDeckCreate;
        namoDeckCreate.OnNamoDeckCreate.Subscribe((_) =>
        {
            if(namoDeckCreate.CreatedNamoList.Count > index)
            {
                gameObject.SetActive(true);
                //nemoIcon.SetId(namoDeckCreate.NamoKeyDic[namoDeckCreate.CreatedNamoList[index]]);
            }
            else
            {
                gameObject.SetActive(false);
            }
        });
        NemoStageStatGetter.OnChangeArtifactList[index].Subscribe(OnChangeArtifact);
        for(int i=0;i<artifact.Length;i++)
        {
            artifact[i].gameObject.SetActive(false);
        }
    }
    private void OnChangeArtifact(List<ArtifactIngameData> artifactList)
    {
        ArtifactInfoDB artifactInfoDatabase = DatabaseCenter.Get<ArtifactInfoDB>();
        for (int i = 0; i < artifactList.Count; i++)
        {
            artifact[i].gameObject.SetActive(true);
            artifact[i].sprite = AddressableLoader.GetSprite("Artifact/Sprite" + (artifactList[i].id));
            artifact[i].GetComponent<ArtifactIconButton>().SetId(artifactList[i].id, artifactList[i].enchantType);
            artifact[i].transform.parent.GetComponent<Image>().sprite = AddressableLoader.GetSprite("Equipment/Grade_" + (artifactInfoDatabase.GetArtifact(artifactList[i].id)).grade);
        }
    }
}
