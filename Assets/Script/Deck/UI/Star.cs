using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Star : MonoBehaviour
{
    [SerializeField] private Image[] starPool;
    [SerializeField] private Sprite defaultStarSprite;
    [SerializeField] private Sprite addStarSprite;
    [SerializeField] private Sprite redStarSprite;

    public void SetStar(int defaultStar, int addStar)
    {
        int totalStars = defaultStar + addStar;
        bool isRedStar = false;
        if(totalStars > 5)
        {
            defaultStar = 1;
            addStar = totalStars % 5 - 1;
            isRedStar = true;
        }

        if(addStar < 0)
        {
            addStar = 4;
        }

        for (int i = 0; i < starPool.Length; i++)
        {
            starPool[i].gameObject.SetActive(i < defaultStar + addStar);


            if (i < defaultStar)
            {
                if(isRedStar)
                {
                    starPool[i].sprite = redStarSprite;
                }
                else
                {
                    starPool[i].sprite = defaultStarSprite;
                }
            }
            else if (i < defaultStar + addStar)
            {
                if(isRedStar)
                {
                    starPool[i].sprite = redStarSprite;
                }
                else
                {
                    starPool[i].sprite = addStarSprite;
                }
            }
            else
            {
                starPool[i].sprite = null;
            }
        }
    }

    public void SetNemo(int id)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData infoData = nemoInfoDatabase.GetNemoInfo(id);
        
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int defaultStar = infoData.grade;
        int addStar = userNemoDB.GetNemoGrade(id) - infoData.grade;
        SetStar(defaultStar, addStar);
    }
}
