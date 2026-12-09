// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using BackEnd;
// // using BackEnd.Tcp;

// public class MultiLobby : MonoBehaviour
// {
//     private string inDate;
//     // Start is called before the first frame update
//     void Start()
//     {
//         ErrorInfo errorInfo;
//         Backend.Match.JoinMatchMakingServer(out errorInfo);
//     }

//     // Update is called once per frame
//     void Update()
//     {
//         Backend.Match.Poll();
//         Backend.Match.OnJoinMatchMakingServer = (JoinChannelEventArgs args) =>
//         {
//             // TODO
//             inDate = "2023-08-25T09:30:49.466Z";
//             Backend.Match.CreateMatchRoom();
//         };
//         Backend.Match.OnMatchMakingRoomCreate = (MatchMakingInteractionEventArgs args) =>
//         {
//             // TODO
//             Backend.Match.RequestMatchMaking(MatchType.MMR, MatchModeType.OneOnOne, inDate);
//         };
//         Backend.Match.OnMatchMakingResponse = (MatchMakingResponseEventArgs args) => {

//             if (args.ErrInfo == ErrorCode.Match_InProgress)
//             {
//                 Debug.Log("����");
//             }
//             else if (args.ErrInfo == ErrorCode.Match_MatchMakingCanceled)
//             {
//                 Backend.Match.LeaveMatchRoom();
//             }
//             else if (args.ErrInfo == ErrorCode.Success)
//             {
//                 if (args.RoomInfo.m_enableSandbox)
//                 {
//                     Backend.Match.LeaveMatchMakingServer();
//                 }
//                 else
//                 {
//                 }
//             }
//             // TODO
//         };
//     }
// }
