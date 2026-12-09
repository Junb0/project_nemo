using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;

public class DeckIcons : MonoBehaviour
{
    [SerializeField] private NemoIcon[] nemoIcons;
    public NemoIcon[] NemoIcons
    {
        get { return nemoIcons; }
    }
    
    private UserDeckDB.DeckType taretDeckType = UserDeckDB.DeckType.Stage_1;

    public void Start()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        userDeckDB.OnDeckDataChange.Subscribe(type => SetIcons()).AddTo(gameObject);
    }

    public void SetDeckType(UserDeckDB.DeckType deckType)
    {
        taretDeckType = deckType;
        SetIcons();
    }

    public void SetIcons()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(taretDeckType);

        if(deckData.nemoPosition == null)
        {
            for(int i = 0; i < nemoIcons.Length; ++i)
            {
                nemoIcons[i].SetId(0);
            }
            return;
        }

        int[] keys = deckData.nemoPosition.Keys.ToArray();

        for(int i = 0; i < nemoIcons.Length; ++i)
        {
            if (i < keys.Length)
            {
                int id = keys[i];
                nemoIcons[i].SetId(id);
            }
            else
            {
                nemoIcons[i].SetId(0);
            }
        }
    }

    public void AddAtNull(int id)
    {
        for(int i = 0; i < nemoIcons.Length; i++)
        {
            if(nemoIcons[i].Id == 0)
            {
                nemoIcons[i].SetId(id);
                break;
            }
        }
    }

    public void OnAutoDeck()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        userDeckDB.ApplyAutoDeck(taretDeckType);
    }
}
