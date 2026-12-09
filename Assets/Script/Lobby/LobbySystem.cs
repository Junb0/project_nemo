using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;

public class LobbySystem : MonoBehaviour
{
    public void Start()
    {
        EventBroadcaster.Broadcast(new PlayBGM(1));
        
        CheckGradeUp();

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.OnNemoPeiceChanged.Subscribe(id =>
        {
            CheckGradeUp();
        }).AddTo(this);

        ArtifactCollectionDB userArtifactDB = DatabaseCenter.Get<ArtifactCollectionDB>();
    }

    public void CheckGradeUp()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();

        int[] keys = nemoInfoDatabase.NemoInfoDataDic.Keys.ToArray();


        for(int i = 0; i < keys.Length; ++i)
        {
            int grade = userNemoDB.GetNemoGrade(keys[i]);
            int maxPiece = nemoInfoDatabase.GetReqPieceForGradeUp(keys[i], grade);
            int nowPiece = userNemoDB.GetNemoPiece(keys[i]);
            if(grade >= UserNemoDB.MAX_GRADE)
            {
                RedDotController.DisableRedDot("Nemo/Grade/" + keys[i]);
                continue;
            }
            if(nowPiece >= maxPiece)
            {
                RedDotController.ActiveRedDot("Nemo/Grade/" + keys[i]);
            }
            else
            {
                RedDotController.DisableRedDot("Nemo/Grade/" + keys[i]);
            }
        }
    }
}
