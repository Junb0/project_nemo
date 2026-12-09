using UnityEngine;
using Zenject;
using UnityEngine.UI;
using UniRx;
using DG.Tweening;
using System.Collections.Generic;
using System.Collections;

public class NemoLandTourPopup : MonoBehaviour
{
    [Inject] private NemoLandTourSystem nemoLandTourSystem;

    [SerializeField] private NemoLandTourBoard board;
    [SerializeField] private Image playerImage;

    [SerializeField] private NemoLandTourDiceUI diceUI;
    [SerializeField] private NemoLandTourCycleRewardUI cycleRewardUI;

    [SerializeField] private Button rollButton;
    // [SerializeField] private Button exchangeButton;

    [SerializeField] private CanvasGroup toastCanvasGroup;
    [SerializeField] private NemoLandTourElement toastElement;

    private Queue<NemoLandTourSystem.MoveState> moveQueue = new Queue<NemoLandTourSystem.MoveState>();

    private bool isTweening = false;

    private int nowIndex = 0;
    private bool isSaving = false;

    private void Start()
    {
        board.SetBoardElements(nemoLandTourSystem);

        Observable.Timer(System.TimeSpan.FromSeconds(0.1f)).Subscribe(_ =>
        {
            playerImage.transform.position = board.BoardElements[nemoLandTourSystem.NowIndex].transform.position;
        }).AddTo(this);
        cycleRewardUI.SetCycleRewards(nemoLandTourSystem);

        nowIndex = nemoLandTourSystem.NowIndex;

        nemoLandTourSystem.ChangeIndex.Subscribe((newIndex) =>
        {
            Debug.Log("Change Index: " + newIndex);
            moveQueue.Enqueue(newIndex);
            TryMove();
        }).AddTo(this);

        SetButton();
        nemoLandTourSystem.OnChangeDiceCount.Subscribe(_ =>
        {
            SetButton();
        }).AddTo(this);
    }

    public void SetButton()
    {
        int diceCount = nemoLandTourSystem.GetDiceCount();
        if(diceCount > 0)
        {
            rollButton.gameObject.SetActive(true);
            // exchangeButton.gameObject.SetActive(false);
        }
        else
        {
            rollButton.gameObject.SetActive(false);
            // exchangeButton.gameObject.SetActive(true);
        }
    }

    public void OnRoll()
    {
        int beforeIndex = nemoLandTourSystem.NowIndex;
        int diceRoll = nemoLandTourSystem.RollDice();
        OnSaving(diceRoll);
    }

    private void OnSaving(int diceRoll)
    {
        isSaving = true;
        rollButton.interactable = false;
        Debug.Log("SAVE CALL");
        
        BackEndSaveWaiter.Instance.WaitCall(() =>
        {
            isSaving = false;
            diceUI.Roll(diceRoll, 0.1f);
            TryMove();
        });

        SaveDataManager.Instance.SaveImmediately();
    }

    public void OnExchangeDice()
    {
        nemoLandTourSystem.SwapTicket();
    }

    public void TryMove()
    {
        if(isSaving)
        {
            return;
        }
        if(isTweening)
        {
            return;
        }
        if (moveQueue.Count > 0)
        {
            rollButton.interactable = false;
            isTweening = true;
            Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
            {
                NemoLandTourSystem.MoveState moveState = moveQueue.Dequeue();
                StartCoroutine(MovePlayer(moveState.startIndex, moveState.endIndex, moveState.isRight));
                nowIndex = moveState.endIndex;
            }).AddTo(this);
        }
        else
        {
            cycleRewardUI.SetUI();
        }
    }

    public IEnumerator MovePlayer(int startIndex, int endIndex, bool isRight)
    {
        float totalTime = 0.6f;

        int count = 0;



        isTweening = true;
        int maxLength = board.BoardElements.Length;
        if(isRight)
        {
            for(int i = startIndex; i <= 100; i++)
            {
                count++;
                int index = i % maxLength;
                if(index == endIndex)
                {
                    break;
                }
            }

            for(int i = startIndex; i <= 100; i++)
            {
                int index = i % maxLength;
                yield return new WaitForSeconds(totalTime / count);
                playerImage.transform.DOMove(board.BoardElements[index].transform.position, totalTime / count * 0.8f);
                if(index == endIndex)
                {
                    break;
                }
            }
        }
        else
        {
            for(int i = startIndex; i >= -100; i--)
            {
                int index = (i + maxLength) % maxLength;
                yield return new WaitForSeconds(0.13f);
                playerImage.transform.DOMove(board.BoardElements[index].transform.position, 0.1f);
                if(index == endIndex)
                {
                    break;
                }
            }
        }

        
        yield return new WaitForSeconds(0.5f);
        Toast(board.BoardElements[endIndex].CurrentBoardElement);

        isTweening = false;
        rollButton.interactable = true;
        TryMove();
    }

    public void PlayerMoveTween(int startIndex, int endIndex, bool isRight)
    {
        if(isTweening)
        {
            return;
        }

        isTweening = true;
        int maxLength = board.BoardElements.Length;
        if(isRight)
        {
            for(int i = startIndex; i <= 100; i++)
            {
                int index = i % maxLength;
                Observable.Timer(System.TimeSpan.FromSeconds(0.1f * (i - startIndex))).Subscribe(_ =>
                {
                    Observable.Timer(System.TimeSpan.FromSeconds(0.05f)).Subscribe(__ =>
                    {
                        playerImage.transform.DOMove(board.BoardElements[index].transform.position, 0.2f).OnComplete(() =>
                        {
                            Toast(board.BoardElements[index].CurrentBoardElement);
                        });
                    }).AddTo(this);
                }).AddTo(this);
                if(index == endIndex)
                {
                    break;
                }
            }
        }
        else
        {
            for(int i = startIndex; i >= -100; i--)
            {
                int index = (i + maxLength) % maxLength;
                Observable.Timer(System.TimeSpan.FromSeconds(0.1f * (startIndex - i))).Delay(System.TimeSpan.FromSeconds(0.05f)).Subscribe(_ =>
                {
                    playerImage.transform.DOMove(board.BoardElements[index].transform.position, 0.2f).OnComplete(() =>
                    {
                        Toast(board.BoardElements[index].CurrentBoardElement);
                    });
                }).AddTo(this);
                if(index == endIndex)
                {
                    break;
                }
            }
        }

        Observable.Timer(System.TimeSpan.FromSeconds(0.1f * (endIndex - startIndex) + 0.3f)).Subscribe(_ =>
        {
            isTweening = false;
            TryMove();
        }).AddTo(this);
    }

    public void Toast(NemoLandTourSystem.BoardElement boardElement)
    {
        if(boardElement.type == NemoLandTourSystem.BoardType.None)
        {
            return;
        }

        if(boardElement.type == NemoLandTourSystem.BoardType.Goal)
        {
            return;
        }
        toastCanvasGroup.alpha = 1f;
        toastCanvasGroup.DOFade(0, 1f).SetEase(Ease.InBack);

        toastCanvasGroup.transform.localPosition = Vector3.zero;
        toastCanvasGroup.transform.DOLocalMoveY(100f, 1f).SetEase(Ease.OutCubic);

        toastElement.SetElement(boardElement);
    }
}
