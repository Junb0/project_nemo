using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NemoTypeGroup : MonoBehaviour
{
    [SerializeField] private NemoTypeText attackTypeText;
    [SerializeField] private NemoTypeText roleTypeText;
    [SerializeField] private NemoRaceText raceText;

    public void SetId(int id)
    {
        NemoTypeInfoDatabase database = DatabaseCenter.Get<NemoTypeInfoDatabase>();
        NemoTypeInfoDatabase.NemoTypeInfo nemoTypeInfo = database.GetNemoTypeInfo(id);

        if (nemoTypeInfo != null)
        {
            attackTypeText.SetType(nemoTypeInfo.attackType);
            roleTypeText.SetType(nemoTypeInfo.roleType);
            raceText.SetRace(nemoTypeInfo.RaceType);
        }
        else
        {
            Debug.LogError($"Nemo type info for ID {id} not found.");
        }
    }
}
