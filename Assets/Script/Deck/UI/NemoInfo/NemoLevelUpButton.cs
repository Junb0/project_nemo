using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class NemoLevelUpButton : MonoBehaviour
{
    private int nemoId = 0;
    [SerializeField] private Button levelUpButton;
    [SerializeField] private ItemIconUI reqNormalTicketIcon;
    [SerializeField] private ItemIconUI reqSpecialTicketIcon;
    [SerializeField] private ItemIconUI reqDefaultTicketIcon;

    [SerializeField] private GameObject successionImage;
    private int specialUseCount = 0;
    private int normalUseCount = 0;
    private int defaultUseCount = 0;

    public void Start()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.OnChangeGradeData.Subscribe(id =>
        {
            NemoLevelSuccessionDB successionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
            if(successionDB.HasSuccessionNemo(nemoId))
            {
                return;
            }
            if(nemoId == id)
            {
                RestoreTicket();
            }
        }).AddTo(this);   
    }

    public void SetNemo(int nemoId)
    {
        this.nemoId = nemoId;

        
        NemoLevelSuccessionDB successionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
        if(successionDB.HasSuccessionNemo(nemoId))
        {
            successionImage.SetActive(true);
            levelUpButton.interactable = false;
            reqNormalTicketIcon.gameObject.SetActive(false);
            reqSpecialTicketIcon.gameObject.SetActive(false);
            reqDefaultTicketIcon.gameObject.SetActive(false);
        }
        else
        {
            successionImage.SetActive(false);
            levelUpButton.interactable = true;
            RestoreTicket();
        }
    }

    public void RestoreTicket()
    {
        specialUseCount = 0;
        normalUseCount = 0;
        defaultUseCount = 0;
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int reqExp = userNemoDB.GetLeftExp(nemoId);
        int calculateExp = reqExp;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        BigInteger specialCount = itemsDB.GetItem(15).value; // exp500
        BigInteger normalCount = itemsDB.GetItem(14).value; // exp100
        BigInteger defaultCount = itemsDB.GetItem(17).value; // exp10
        
        while(calculateExp > 0)
        {
            if(defaultCount > 0)
            {
                calculateExp -= 10;
                defaultUseCount++;
                defaultCount--;
            }
            else if(normalCount > 0)
            {
                calculateExp -= 100;
                normalUseCount++;
                normalCount--;
            }
            else if(specialCount > 0)
            {
                calculateExp -= 500;
                specialUseCount++;
                specialCount--;
            }
            else
            {
                break;
            }
        }

        if(calculateExp > 0)
        {
            specialUseCount = 0;
            normalUseCount = 0;
            defaultUseCount = 0;
            reqNormalTicketIcon.gameObject.SetActive(false);
            reqSpecialTicketIcon.gameObject.SetActive(false);
            reqDefaultTicketIcon.gameObject.SetActive(false);
            levelUpButton.interactable = false;
            return;
        }
        reqNormalTicketIcon.gameObject.SetActive(normalUseCount > 0);
        reqSpecialTicketIcon.gameObject.SetActive(specialUseCount > 0);
        reqDefaultTicketIcon.gameObject.SetActive(defaultUseCount > 0);

        reqNormalTicketIcon.SetItem(14, normalUseCount);
        reqSpecialTicketIcon.SetItem(15, specialUseCount);
        reqDefaultTicketIcon.SetItem(17, defaultUseCount);

        reqNormalTicketIcon.SetText(itemsDB.GetItem(14).value.ToString() + "/" + normalUseCount.ToString());
        reqSpecialTicketIcon.SetText(itemsDB.GetItem(15).value.ToString() + "/" + specialUseCount.ToString());
        reqDefaultTicketIcon.SetText(itemsDB.GetItem(17).value.ToString() + "/" + defaultUseCount.ToString());


        bool hasTicket = true;
        hasTicket = hasTicket && itemsDB.GetItem(14).value >= normalUseCount;
        hasTicket = hasTicket && itemsDB.GetItem(15).value >= specialUseCount;
        hasTicket = hasTicket && itemsDB.GetItem(17).value >= defaultUseCount;

        if(hasTicket)
        {
            levelUpButton.interactable = !userNemoDB.IsMaxLevel(nemoId);
        }
        else
        {
            levelUpButton.interactable = false;
        }
    }

    public void OnLevelUp()
    {
        int exp = specialUseCount * 500 + normalUseCount * 100 + defaultUseCount * 10;
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.AddNemoExp(nemoId, exp);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        if(normalUseCount > 0)
            itemsDB.AddItem(14, -normalUseCount);
    
        if(specialUseCount > 0)
            itemsDB.AddItem(15, -specialUseCount);
    
        if(defaultUseCount > 0)
            itemsDB.AddItem(17, -defaultUseCount);
        RestoreTicket();
        EventBroadcaster.Broadcast(new PlaySFX(101, UnityEngine.Vector2.zero));
    }
}
