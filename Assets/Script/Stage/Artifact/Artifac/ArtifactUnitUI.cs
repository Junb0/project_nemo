using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
using UnityEngine.UI;
using TMPro;

public class ArtifactUnitUI : MonoBehaviour
{
    private NamoDeckCreate namoDeckCreate;
    [SerializeField] private NemoIcon nemoIcon;

    [SerializeField] private List<Image> artifact;
    [SerializeField] private int index;
    [SerializeField] private Transform content;
    [SerializeField] private TMP_Text artifactCountText;
    void Start()
    {
        namoDeckCreate = StageBinder.namoDeckCreate;
        //gameObject.SetActive(true);
        /*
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
        });*/
        NemoStageStatGetter.OnChangeArtifactList[index].Subscribe(OnChangeArtifact);
        for(int i=0;i<artifact.Count;i++)
        {
            artifact[i].gameObject.SetActive(false);
        }
        OnChangeArtifact(NemoStageStatGetter.GetArtifactList(index));
    }
    private void OnChangeArtifact(List<ArtifactIngameData> artifactList)
    {
        if(content.childCount < artifactList.Count)
        {
            for(int i=content.childCount;i<artifactList.Count;i++)
            {
                GameObject G = Instantiate(artifact[0].transform.parent.gameObject, content);
                G.SetActive(true);
                artifact.Add(G.transform.GetChild(0).GetComponent<Image>());
            }
        }
        ArtifactInfoDB artifactInfoDatabase = DatabaseCenter.Get<ArtifactInfoDB>();
        for (int i = 0; i < artifactList.Count; i++)
        {
            artifact[i].gameObject.SetActive(true);
            artifact[i].sprite = AddressableLoader.GetSprite("Artifact/Sprite" + (artifactList[i].id));
            artifact[i].GetComponent<ArtifactIconButton>().SetId(artifactList[i].id, artifactList[i].enchantType);
            artifact[i].transform.parent.GetComponent<Image>().sprite = AddressableLoader.GetSprite("Equipment/Grade_" + (artifactInfoDatabase.GetArtifact(artifactList[i].id)).grade);
        }
        artifactCountText.text = artifactList.Count + "/" + NemoStageStatGetter.GetArtifactMax(index);
    }
}
