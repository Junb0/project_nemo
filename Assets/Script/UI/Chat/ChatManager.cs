// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using BackEnd;
// using BackEndChat;
// using LitJson;
// using System;
// using UnityEngine.UI;
// using TMPro;


// public class ChatManager : MonoBehaviour, BackEndChat.IChatClientListener
// {

//     private ChatClient ChatClient = null;

//     [SerializeField] private Transform chatContent;
//     [SerializeField] private GameObject chatPrefab;
//     [SerializeField] private TMP_InputField chatInputField;
//     [SerializeField] private Button sendButton;



//     public ChannelInfo channelInfo = null;
//     public ChannelInfo guildChannelInfo = null;

//     void Start()
//     {
//         // xxxx-xxxx-xxxxxx-xxxxxxx - 채팅 인증키
//         ChatClient = new ChatClient(this, OfflinePlayer.NickName);

//         // // 인스펙터를 설정하지 않았을 경우, 아래와 같이 인자값으로 Chat UUID를 등록할 수 있습니다.
//         // ChatClient = new ChatClient(this, "xxxx-xxxx-xxxxxx-xxxxxxx", "default"); 
//         //ChatClient.SendJoinOpenChannel("country","southkorea");
//         sendButton.onClick.AddListener(() =>
//         {
//             if (string.IsNullOrEmpty(chatInputField.text))
//                 return;

//             if (guildChannelInfo != null)
//             {
//                 ChatClient.SendChatMessage(guildChannelInfo.ChannelGroup,
//                     guildChannelInfo.ChannelName,
//                     guildChannelInfo.ChannelNumber, chatInputField.text);
//             }
//             ChatClient.SendChatMessage(channelInfo.ChannelGroup,
//                                channelInfo.ChannelName,
//                                channelInfo.ChannelNumber, chatInputField.text);
//             chatInputField.text = "";
//         });
//     }

//     void Update()
//     {
//         ChatClient?.Update();
//     }

//     public void OnJoinChannel(ChannelInfo channelInfo) 
//     {
//         Debug.Log("OnJoinChannel" + channelInfo.ChannelGroup);
//         if (channelInfo.ChannelGroup.ToString() == "guild")
//         {
//             Debug.Log("guild");
//             guildChannelInfo = channelInfo;
//         }
//         else
//         {
//             Debug.Log("not guild");
//             this.channelInfo = channelInfo;
//         }
//         foreach (var message in channelInfo.Messages)
//         {
//             GameObject chat = Instantiate(chatPrefab, chatContent);
//             chat.GetComponent<TMP_Text>().text = message.GamerName + " : " + message.Message;
//         }
//     }

//     public void OnLeaveChannel(ChannelInfo channelInfo) { }

//     public void OnJoinChannelPlayer(string channelGroup, string channelName, UInt64 channelNumber, string gamerName, string avatar) { }

//     public void OnLeaveChannelPlayer(string channelGroup, string channelName, UInt64 channelNumber, string gamerName, string avatar) { }

//     public void OnChatMessage(MessageInfo messageInfo) 
//     { 
//         GameObject chat = Instantiate(chatPrefab, chatContent);
//         chat.GetComponent<TMP_Text>().text = messageInfo.GamerName + " : " + messageInfo.Message;
//     }

//     public void OnWhisperMessage(WhisperMessageInfo messageInfo) { }

//     public void OnHideMessage(MessageInfo messageInfo) { }

//     public void OnDeleteMessage(MessageInfo messageInfo) { }

//     public void OnSuccess(SUCCESS_MESSAGE success, object param)
//     {
//         switch(success)
//         {
//             default:
//                 break;
//         }
//     }

//     public void OnError(ERROR_MESSAGE error, object param)
//     {
//         switch(error)
//         {
//             default:
//                 break;
//         }
//     }

//     private void OnDestroy()
//     {
//         ChatClient?.Dispose();
//     }

//     private void OnApplicationQuit()
//     {
//         ChatClient?.Dispose();
//     }


// }
