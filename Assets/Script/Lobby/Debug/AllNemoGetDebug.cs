using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllNemoGetDebug : MonoBehaviour
{
    public void OnClick()
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        UserNemoDB userNemoDatabase = DatabaseCenter.Get<UserNemoDB>();

        var allNemoInfo = nemoInfoDatabase.GetNemoInfoDatas();
    
        for(int i = 0; i < allNemoInfo.Length; ++i)
        {
            var nemoInfo = allNemoInfo[i];
            userNemoDatabase.GetNemo(nemoInfo.id);
        }
    }
}
