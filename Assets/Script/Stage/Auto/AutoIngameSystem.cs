using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using UniRx;
using Unity.VisualScripting;

public class AutoIngameSystem : MonoBehaviour
{
    public Subject<AutoReturnData> onAutoReturnSubject = new Subject<AutoReturnData>();

    private IAutoData currentAutoData;

    public void OnOffAuto()
    {
        AutoSystem.SetAuto(!AutoSystem.IsAuto());
        if(AutoSystem.IsAuto())
        {
            if(currentAutoData != null)
            {
                switch(currentAutoData.GetAutoDataType())
                {
                    case AutoDataType.ARTIFACT:
                        StartCoroutine(AutoArtifactReturn((AutoDataArtifact)currentAutoData));
                        break;
                    case AutoDataType.EVENT:
                        StartCoroutine(AutoEventReturn((AutoDataEvent)currentAutoData));
                        break;
                    case AutoDataType.EVENT_END:
                        StartCoroutine(AutoEventEndReturn((AutoDataEventEnd)currentAutoData));
                        break;
                    case AutoDataType.BLESSING:
                        StartCoroutine(AutoBlessingReturn((AutoDataBlessing)currentAutoData));
                        break;
                    case AutoDataType.TRAIT:
                        StartCoroutine(AutoTraitReturn((AutoDataTrait)currentAutoData));
                        break;
                    case AutoDataType.UNIT:
                        StartCoroutine(AutoUnitReturn((AutoDataUnit)currentAutoData));
                        break;
                    case AutoDataType.EVENT_ARTIFACT:
                        StartCoroutine(AutoArtifactEventReturn((AutoDataEventArtifact)currentAutoData));
                        break;
                    case AutoDataType.EVENT_OTHER:
                        StartCoroutine(AutoEventOtherReturn((AutoDataEventOther)currentAutoData));
                        break;
                }
            }
        }
    }
    public void Awake()
    {
        AutoSystem.SetAutoIngameSystem(this); 
        EventBroadcaster.GetSubject<AutoDataArtifact>().Subscribe(data =>
        {
            currentAutoData = data;
            if(!AutoSystem.IsAuto())
            {
                return;
            }
            StartCoroutine(AutoArtifactReturn(data));
        }).AddTo(this);

        EventBroadcaster.GetSubject<AutoDataEventArtifact>().Subscribe(data =>
        {
            currentAutoData = data;
            if(!AutoSystem.IsAuto())
            {
                return;
            }
            StartCoroutine(AutoArtifactEventReturn(data));
        }).AddTo(this);

        EventBroadcaster.GetSubject<AutoDataTrait>().Subscribe(data =>
        {
            currentAutoData = data;
            if(!AutoSystem.IsAuto())
            {
                return;
            }
            StartCoroutine(AutoTraitReturn(data));
        }).AddTo(this);

        EventBroadcaster.GetSubject<AutoDataBlessing>().Subscribe(data =>
        {
            currentAutoData = data;
            if(!AutoSystem.IsAuto())
            {
                return;
            }
            StartCoroutine(AutoBlessingReturn(data));
        }).AddTo(this);

        EventBroadcaster.GetSubject<AutoDataEvent>().Subscribe(data =>
        {
            currentAutoData = data;
            if(!AutoSystem.IsAuto())
            {
                return;
            }
            StartCoroutine(AutoEventReturn(data));
        }).AddTo(this);

        EventBroadcaster.GetSubject<AutoDataEventEnd>().Subscribe(data =>
        {
            currentAutoData = data;
            if(!AutoSystem.IsAuto())
            {
                return;
            }
            StartCoroutine(AutoEventEndReturn(data));
        }).AddTo(this);

        EventBroadcaster.GetSubject<AutoDataUnit>().Subscribe(data =>
        {
            currentAutoData = data;
            if(!AutoSystem.IsAuto())
            {
                return;
            }
            StartCoroutine(AutoUnitReturn(data));
        }).AddTo(this);

        EventBroadcaster.GetSubject<AutoDataEventOther>().Subscribe(data =>
        {
            currentAutoData = data;
            if(!AutoSystem.IsAuto())
            {
                return;
            }
            StartCoroutine(AutoEventOtherReturn(data));
        }).AddTo(this);
    }

    public IEnumerator AutoEventOtherReturn(AutoDataEventOther data)
    {
        yield return new WaitForSeconds(0.5f);
        AutoReturnData returnData = new AutoReturnData();
        returnData.type = data.GetAutoDataType();
        //이벤트 선택
        returnData.id = 0;
        onAutoReturnSubject.OnNext(returnData);
        yield return null;
    }
    public IEnumerator AutoUnitReturn(AutoDataUnit data)
    {
        yield return new WaitForSeconds(0.5f);
        AutoReturnData returnData = new AutoReturnData();
        returnData.type = data.GetAutoDataType();

        int attPos = -1;
        int defPos = -1;
        float attPower = 0;
        float defPower = 0;
        for(int i=0;i<NemoStageStatGetter.GetNemoCount();i++)
        {
            if (NemoStageStatGetter.GetArtifactCount(i)>=NemoStageStatGetter.GetArtifactMax(i))
            {
                continue;
            }
            if(StageBinder.namoDeckCreate.DeckNamoList[i].GetAttDamage() > attPower + 1)
            {
                attPower = StageBinder.namoDeckCreate.DeckNamoList[i].GetAttDamage();
                attPos = i;
            }
            if(StageBinder.namoDeckCreate.DeckNamoList[i].GetHpm() > defPower + 1)
            {
                defPower = StageBinder.namoDeckCreate.DeckNamoList[i].GetHpm();
                defPos = i;
            }
        }
        if(data.unitType == AutoUnitType.ATTKING)
        {
            returnData.id = attPos;
        }
        else if(data.unitType == AutoUnitType.HPKING)
        {
            returnData.id = defPos;
        }
        returnData.type = AutoDataType.UNIT;
        onAutoReturnSubject.OnNext(returnData);
        yield return null;
    }
    public IEnumerator AutoEventEndReturn(AutoDataEventEnd data)
    {
        yield return new WaitForSeconds(0.5f);
        AutoReturnData returnData = new AutoReturnData();
        returnData.type = data.GetAutoDataType();
        returnData.id = 0;
        onAutoReturnSubject.OnNext(returnData);
        yield return null;
    }
    public IEnumerator AutoEventReturn(AutoDataEvent data)
    {
        yield return new WaitForSeconds(0.5f);
        AutoReturnData returnData = new AutoReturnData();
        returnData.type = data.GetAutoDataType();
        //이벤트 선택
        returnData.id = 0;
        onAutoReturnSubject.OnNext(returnData);
        yield return null;
    }
    public IEnumerator AutoArtifactEventReturn(AutoDataEventArtifact data)
    {
        yield return new WaitForSeconds(0.5f);
        AutoReturnData returnData = new AutoReturnData();
        int attPos = -1;
        int defPos = -1;
        float attPower = 0;
        float defPower = 0;
        for(int i=0;i<NemoStageStatGetter.GetNemoCount();i++)
        {
            if (NemoStageStatGetter.GetArtifactCount(i)>=NemoStageStatGetter.GetArtifactMax(i))
            {
                continue;
            }
            if(StageBinder.namoDeckCreate.DeckNamoList[i].GetAttDamage() > attPower + 1)
            {
                attPower = StageBinder.namoDeckCreate.DeckNamoList[i].GetAttDamage();
                attPos = i;
            }
            if(StageBinder.namoDeckCreate.DeckNamoList[i].GetHpm() > defPower + 1)
            {
                defPower = StageBinder.namoDeckCreate.DeckNamoList[i].GetHpm();
                defPos = i;
            }
        }
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        if(artifactInfoDB.GetArtifact(data.artifactIds[0]).weaponStyle == ArtifactInfoDB.WeaponStyle.Attack)
        {
            returnData.id = attPos;
        }
        else
        {
            returnData.id = defPos;
        }
        returnData.type = AutoDataType.UNIT;
        onAutoReturnSubject.OnNext(returnData);
        yield return null;
    }
    public IEnumerator AutoArtifactReturn(AutoDataArtifact data)
    {
        yield return new WaitForSeconds(0.5f);
        AutoReturnData returnData = new AutoReturnData();
        returnData.type = data.GetAutoDataType();
        //아티팩트 선택
        returnData.id = 0;
        onAutoReturnSubject.OnNext(returnData);
        yield return new WaitForSeconds(0.5f);

        returnData = new AutoReturnData();//누구한테 줄지

        int attPos = -1;
        int defPos = -1;
        float attPower = 0;
        float defPower = 0;
        for(int i=0;i<NemoStageStatGetter.GetNemoCount();i++)
        {
            if (NemoStageStatGetter.GetArtifactCount(i)>=NemoStageStatGetter.GetArtifactMax(i))
            {
                continue;
            }
            bool have = false;
            foreach(var artifact in NemoStageStatGetter.GetArtifactList(i))
            {
                if(artifact.id == data.artifactIds[0])
                {
                    have = true;
                    break;
                }
            }
            if(have)
            {
                continue;
            }
            if(StageBinder.namoDeckCreate.DeckNamoList[i].GetAttDamage() > attPower + 1)
            {
                attPower = StageBinder.namoDeckCreate.DeckNamoList[i].GetAttDamage();
                attPos = i;
            }
            if(StageBinder.namoDeckCreate.DeckNamoList[i].GetHpm() > defPower + 1)
            {
                defPower = StageBinder.namoDeckCreate.DeckNamoList[i].GetHpm();
                defPos = i;
            }
        }
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        if(artifactInfoDB.GetArtifact(data.artifactIds[0]).weaponStyle == ArtifactInfoDB.WeaponStyle.Attack)
        {
            returnData.id = attPos;
        }
        else
        {
            returnData.id = defPos;
        }
        returnData.type = AutoDataType.UNIT;
        onAutoReturnSubject.OnNext(returnData);
    }

    public IEnumerator AutoTraitReturn(AutoDataTrait data)
    {
        yield return new WaitForSeconds(0.5f);
        AutoReturnData returnData = new AutoReturnData();
        returnData.type = data.GetAutoDataType();
        //특성 선택
        returnData.id = 0;
        onAutoReturnSubject.OnNext(returnData);
        yield return null;
    }
    public IEnumerator AutoBlessingReturn(AutoDataBlessing data)
    {
        yield return new WaitForSeconds(0.5f);
        AutoReturnData returnData = new AutoReturnData();
        returnData.type = data.GetAutoDataType();
        //축복 선택
        returnData.id = 0;
        onAutoReturnSubject.OnNext(returnData);
        yield return null;
    }
}