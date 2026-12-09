using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using Zenject;

public class NemoAbilityInfoOpenButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private GameObject lockImage;
    [SerializeField] private TextMeshProUGUI abilityPointText;
    [Inject] private PopupAgent popupAgent;

    private int id = 0;

    public void Start()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.OnChangeGradeData.Subscribe((nemoId) =>
        {
            if(nemoId == id)
            {
                SetLock(userNemoDB.GetNemoGrade(id) <= 5);
                SetText();
            }
        }).AddTo(this);

        NemoAbilityDatabase nemoAbilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();
        nemoAbilityDatabase.OnChangeNemoAbilityData.Subscribe((nemoId) =>
        {
            if(nemoId == id)
            {
                SetText();
            }
        }).AddTo(this);

    }

    public void SetId(int id)
    {
        this.id = id;
        SetText();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        SetLock(userNemoDB.GetNemoGrade(id) <= 5);
    }

    public void SetLock(bool isLock)
    {
        lockImage.SetActive(isLock);
        button.interactable = !isLock;
    }

    public void SetText()
    {
        if(id == 0)
        {
            return;
        }

        NemoAbilityDatabase nemoAbilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();
        int point = nemoAbilityDatabase.GetMaxAbilityPoint(id);
        abilityPointText.text = string.Format("{0}/{1}", nemoAbilityDatabase.GetCurrentAbilityCount(id), point);   
    }

    public void OnClick()
    {
        NemoAbilityInfoPopup nemoAbilityInfoPopup = popupAgent.PushPopup("Popup/NemoAbilityPopup").GetComponent<NemoAbilityInfoPopup>();
        nemoAbilityInfoPopup.Initialize(id);
    }
}
