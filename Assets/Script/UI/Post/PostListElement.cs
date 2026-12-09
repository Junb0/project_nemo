using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using BackEnd;
using System;

public class PostListElement : MonoBehaviour
{
    private Post currentPost;
    [SerializeField] private ItemIconUI[] itemIcons;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI contentText;
    [SerializeField] private PlayerTitlePanel playerTitlePanel;
    [SerializeField] private TextMeshProUGUI leftTimeText;
    [SerializeField] private Button claimButton;
    private PopupAgent popupAgent;
    public void SetPost(Post post, PopupAgent popupAgent)
    {
        this.popupAgent = popupAgent;
        currentPost = post;
        UpdateUI();
    }

    public void ReceivePost()
    {
        gameObject.SetActive(false);
        List<ItemArgs> items = DatabaseCenter.Get<PostDB>().ReceivePost(currentPost);
        if (items == null)
        {
            // 서버 수령 실패. 우편을 다시 보여 주고 나중에 받게 한다.
            gameObject.SetActive(true);
            popupAgent.ShowMessage("우편을 받지 못했습니다.\n잠시 후 다시 시도해 주세요.");
            return;
        }
        if (items.Count == 0)
        {
            Debug.LogError("No items to receive from post.");
            return;
        }

        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(items);
    }

    public void UpdateUI()
    {
        titleText.text = currentPost.title;
        contentText.text = currentPost.content;

        if(currentPost.expirationDate == DateTime.MaxValue)
        {
            leftTimeText.text = "";
        }
        else
        {
            System.TimeSpan leftTime = currentPost.expirationDate - BackEndManager.Instance.GetCurrentServerTime();
            leftTimeText.text = leftTime.ToString("d'일 'h'시간'");
        }

        for(int i = 0; i < itemIcons.Length; ++i)
        {
            itemIcons[i].gameObject.SetActive(false);
        }
        playerTitlePanel.gameObject.SetActive(false);

        for(int i = 0; i < currentPost.items.Count; ++i)
        {
            if(currentPost.items[i].itemType == ItemType.Title)
            {
                playerTitlePanel.gameObject.SetActive(true);
                playerTitlePanel.SetTitle(currentPost.items[i].itemID);
                continue;
            }

            itemIcons[i].gameObject.SetActive(true);
            ItemArgs item = new ItemArgs(currentPost.items[i].itemID, currentPost.items[i].itemValue);
            itemIcons[i].SetItem(item);
        }

        claimButton.onClick.RemoveAllListeners();

        claimButton.onClick.AddListener(() => {
            ReceivePost();
        });
    }
}
