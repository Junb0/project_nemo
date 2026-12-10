using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;

public class StageSkillTextPopup : MonoBehaviour
{
    [SerializeField] private Image skillIcon;
    [SerializeField] private TextMeshProUGUI skillNameText;
    [SerializeField] private TextMeshProUGUI effectText;
    [SerializeField] private TextMeshProUGUI skillCoolText;
    private bool _isClicked = false;

    static GameObject previousPopup = null;

    public void OnEnable()
    {
        if (previousPopup != null && previousPopup != gameObject && previousPopup.activeSelf)
        {
            StageSkillTextPopup popup;
            previousPopup.TryGetComponent<StageSkillTextPopup>(out popup);
            if (popup != null)
            {
                popup.OnClose();
            }
        }
        previousPopup = gameObject;
        transform.DOKill();
        transform.localScale = new Vector3(0, 1, 1);

        transform.DOScaleX(1, 0.2f).SetEase(Ease.OutBack);
    }

    public void SetText(int nemoId, int skillIndex, string skillName, string text, string cooltext)
    {
        transform.DOKill();
        transform.DOScaleX(1, 0.2f).SetEase(Ease.OutBack);
        Sprite sprite = AddressableLoader.GetSprite(string.Format("Skill/{0}/{1}", nemoId, skillIndex));
        skillNameText.text = skillName;
        effectText.text = text;
        skillCoolText.text = (cooltext=="99999"?"-":cooltext) + SteamText.T("stage.StageTimerUI.1");
        skillIcon.sprite = sprite;
    }

    public void OnClose()
    {
        transform.DOKill();
        transform.DOScaleX(0, 0.2f).SetEase(Ease.OutQuart).OnComplete(() => {
            gameObject.SetActive(false);
        });
    }


    // public void OnPointerDown(PointerEventData eventData)
    // {
    //     _isClicked = true;
    // }

    // public void Update()
    // {
    //     if(Input.GetMouseButtonUp(0))
    //     {
    //         if(_isClicked == true)
    //         {
    //             _isClicked = false;
    //         }
    //         else
    //         {
    //             OnClose();
    //         }
    //     }   
    // }
}
