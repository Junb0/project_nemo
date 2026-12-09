using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Febucci.UI;
using UniRx;

public class GardenShopPopup : MonoBehaviour
{  
    [System.Serializable]
    public class GardenShopTextData
    {
        public Vector2Int totalLevelRange;
        public string[] enableTexts;
        public string[] upgradeTexts;
        public string[] clickTexts;

        public string GetRandomEnableText()
        {
            if (enableTexts.Length == 0)
            {
                return null;
            }
            int randomIndex = Random.Range(0, enableTexts.Length);
            return enableTexts[randomIndex];
        }

        public string GetRandomUpgradeText()
        {
            if (upgradeTexts.Length == 0)
            {
                return null;
            }
            int randomIndex = Random.Range(0, upgradeTexts.Length);
            return upgradeTexts[randomIndex];
        }

        public string GetRandomClickText()
        {
            if (clickTexts.Length == 0)
            {
                return null;
            }
            int randomIndex = Random.Range(0, clickTexts.Length);
            return clickTexts[randomIndex];
        }
    }


    [Inject] private GardenShopSystem gardenShopSystem;
    [SerializeField] private GardenShopElement[] gardenShopElements;
    [SerializeField] private TypewriterByCharacter typewriterByCharacter;


    [SerializeField] private GardenShopTextData[] gardenShopTextDatas;

    public void Start()
    {
        int[] keys = gardenShopSystem.GetKeys();

        for (int i = 0; i < keys.Length; ++i)
        {
            int level = gardenShopSystem.GetLevel(keys[i]);
            int maxLevel = gardenShopSystem.GetMaxLevel(keys[i]);
            GardenShopInfo gardenShopInfo = gardenShopSystem.GetShopInfo(keys[i], level);
            GardenShopInfo nextGardenShopInfo = gardenShopSystem.GetShopInfo(keys[i], level + 1);

            gardenShopElements[i].SetInfo(gardenShopSystem, gardenShopInfo, nextGardenShopInfo, maxLevel);
        }

        DoRandomEnableText();

        gardenShopSystem.OnLevelUp.Subscribe(_ =>
        {
            DoRandomUpgradeText();
        }).AddTo(this);
    }

    public void OnEnable()
    {
        DoRandomEnableText();
    }

    public void OnClickAnyWhere()
    {
        GardenShopTextData random = GetRandomTextData();
        if(random != null)
        {
            string text = random.GetRandomClickText();
            if(!string.IsNullOrEmpty(text))
            {
                ShowMessage(text);
            }
        }
    }

    public void DoRandomEnableText()
    {
        GardenShopTextData random = GetRandomTextData();
        if(random != null)
        {
            string text = random.GetRandomEnableText();
            if(!string.IsNullOrEmpty(text))
            {
                ShowMessage(text);
            }
        }
    }

    public void DoRandomUpgradeText()
    {
        GardenShopTextData random = GetRandomTextData();
        if(random != null)
        {
            string text = random.GetRandomUpgradeText();
            if(!string.IsNullOrEmpty(text))
            {
                ShowMessage(text);
            }
        }
    }

    public GardenShopTextData GetRandomTextData()
    {
        if(gardenShopSystem == null)
        {
            return null;
        }
        
        List<GardenShopTextData> enableTextData = new List<GardenShopTextData>();
        int totalLevel = gardenShopSystem.GetTotalLevel();

        for (int i = 0; i < gardenShopTextDatas.Length; ++i)
        {
            if(totalLevel >= gardenShopTextDatas[i].totalLevelRange.x && totalLevel <= gardenShopTextDatas[i].totalLevelRange.y)
            {
                enableTextData.Add(gardenShopTextDatas[i]);
            }
        }

        if(enableTextData.Count > 0)
        {
            int randomIndex = Random.Range(0, enableTextData.Count);
            return enableTextData[randomIndex];
        }

        return null;
    }

    public void ShowMessage(string message)
    {
        typewriterByCharacter.ShowText(message);
        typewriterByCharacter.StartShowingText(false);
    }
}
