using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Coffee.UIExtensions;

public class BingoEventPopupElement : MonoBehaviour
{
    private BingoEventSystem.BingoBoardInfo boardInfo;
    [SerializeField] private GameObject lockObject;
    [SerializeField] private ItemIconUI rewardIcon;

    [SerializeField] private UIParticle uIParticle;

    public Subject<BingoEventSystem.BingoBoardInfo> OnClickElement = new Subject<BingoEventSystem.BingoBoardInfo>();
    public void SetData(BingoEventSystem.BingoBoardInfo boardInfo)
    {
        this.boardInfo = boardInfo;
        ShowReward();
    }

    public void SetLock(bool isLock)
    {
        lockObject.SetActive(isLock);
    }

    public void UnlockEffect()
    {
        if(uIParticle != null)
        {
            uIParticle.Play();
        }
    }   

    public void ShowReward()
    {
        if(boardInfo == null)
        {
            return;
        }
        ItemArgs args = new ItemArgs(boardInfo.rewardId, boardInfo.rewardValue);
        rewardIcon.SetItem(args);
    }   

    public void OnClick()
    {
        if(boardInfo == null)
        {
            return;
        }
        OnClickElement.OnNext(boardInfo);
    }
}
