using UnityEngine;

public class SpringPicnicGuaidRatio : MonoBehaviour
{
    [SerializeField] private SpringPicnicGuaidItem[] normalItems;
    [SerializeField] private SpringPicnicGuaidItem[] specialItems;

    public void SetData(PicnicFoodSystem.PicnicData data)
    {
        var normalRewards = data.GetNormalRewards();
        for(int i = 0; i < normalItems.Length; i++)
        {
            if (i < normalRewards.Length)
            {
                normalItems[i].SetData(normalRewards[i].reward, normalRewards[i].ratio);
            }
            else
            {
                normalItems[i].gameObject.SetActive(false);
            }
        }

        var specialRewards = data.GetSpecialRewards();
        for (int i = 0; i < specialItems.Length; i++)
        {
            if (i < specialRewards.Length)
            {
                specialItems[i].SetData(specialRewards[i].reward, specialRewards[i].ratio);
            }
            else
            {
                specialItems[i].gameObject.SetActive(false);
            }
        }
    }
}
