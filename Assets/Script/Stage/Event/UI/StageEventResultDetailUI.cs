using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface IResultObj
{

}
public class StageEventResultDetailUI : MonoBehaviour
{
    [SerializeField] private Transform resultObjParent;
    public void Init(List<IResultObj> resultList)
    {
        Init();
        for (int i = 0; i < resultList.Count; i++)
        {
            if (resultList[i] is StageResultNemo.NemoData)
            {
                GameObject G = Instantiate(AddressableLoader.Load<GameObject>("Result/Obj/Namo"), resultObjParent);
                G.GetComponent<StageResultNemo>().Init((StageResultNemo.NemoData)resultList[i]);

                // 실제 스탯 적용
                StageResultNemo.NemoData data = (StageResultNemo.NemoData)resultList[i];
                
                if (data.isAll)
                {
                    if (data.type == StatType.Damage || data.type == StatType.Hp)
                    {
                        if (data.plus)
                            NemoStageStatGetter.AddStat(data.type, data.value);
                        else
                            NemoStageStatGetter.AddStat(data.type, -data.value);
                    
                        
                    }
                    else
                    {
                            if (data.plus)
                                NemoStageStatGetter.AddStat(data.type, data.value);
                            else
                                NemoStageStatGetter.AddStat(data.type, -data.value);
                        
                    }
                }
                else
                {
                    if (data.type == StatType.Damage || data.type == StatType.Hp)
                    {
                        if (data.plus)
                            NemoStageStatGetter.AddStat(data.type, data.value);
                        else
                            NemoStageStatGetter.AddStat(data.type, -data.value);
                    
                    }
                    else
                    {
                        if (data.plus)
                            NemoStageStatGetter.AddStat( data.type, data.value);
                        else
                            NemoStageStatGetter.AddStat(data.type, -data.value);
                    }
                }

            }
            else if (resultList[i] is StageResultArtifact.ArtifactData)
            {
                StageResultArtifact.ArtifactData artifactData = (StageResultArtifact.ArtifactData)resultList[i];
                if(artifactData.id >= 0)
                {
                    GameObject G = Instantiate(AddressableLoader.Load<GameObject>("Result/Obj/Artifact"), resultObjParent);
                    G.GetComponent<StageResultArtifact>().Init(artifactData);

                    //실제 아티팩트 적용
                }
                else
                {
                    GameObject G = Instantiate(AddressableLoader.Load<GameObject>("Result/Obj/Artifact"), resultObjParent);
                    G.GetComponent<StageResultArtifact>().SelectInit(artifactData.grade);
                }
            }
            else if (resultList[i] is StageResultBlessing.BlessingData)
            {
                GameObject G = Instantiate(AddressableLoader.Load<GameObject>("Result/Obj/Blessing"), resultObjParent);
                G.GetComponent<StageResultBlessing>().Init((StageResultBlessing.BlessingData)resultList[i]);

                //실제 축복 적용
                StageResultBlessing.BlessingData data = (StageResultBlessing.BlessingData)resultList[i];
                StageBinder.stageBlessingController.UseBlessing(data.id);
            }
            else if (resultList[i] is StageResultTrait.TraitData)
            {
                //실제 속성 적용
                StageResultTrait.TraitData data = (StageResultTrait.TraitData)resultList[i];
                int id = data.id;
                if (id >= 0)
                {
                    if (data.random)
                        id = StageBinder.stageTraitController.RandomLevelUp();
                    else
                        StageBinder.stageTraitController.LevelUp(data.id);
                    for (int j = 1; j < data.level; j++)
                    {
                        StageBinder.stageTraitController.LevelUp(id);
                    }
                }
                
                
                GameObject G = Instantiate(AddressableLoader.Load<GameObject>("Result/Obj/Trait"), resultObjParent);
                if(id < 0)
                {
                    G.GetComponent<StageResultTrait>().Init(null);
                }
                else
                G.GetComponent<StageResultTrait>().Init(StageBinder.stageTraitController.StageTraits[id]);
            }
        }
    }
    public void Init()
    {
        for (int i = 0; i < resultObjParent.childCount; i++)
        {
            Destroy(resultObjParent.GetChild(i).gameObject);
        }
    }
}
