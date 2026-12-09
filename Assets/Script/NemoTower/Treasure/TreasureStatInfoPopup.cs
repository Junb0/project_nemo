using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreasureStatInfoPopup : MonoBehaviour
{
    [SerializeField] private RectTransform content;

    [SerializeField] private TreasureStatRow[] statRows;

    public void SetTreasure(int id)
    {
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        TreasureInfoDatabase treasureInfo = DatabaseCenter.Get<TreasureInfoDatabase>();
        OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();
        TreasureInfo info = treasureInfo.GetTreasureInfo(id);

        int[] doubleLevels = info.GetDoubleLevelArray();
        int maxLevel = TreasureInfoDatabase.MAX_LEVEL;

        for(int i = 0; i < statRows.Length; i++)
        {
            statRows[i].gameObject.SetActive(false);
        }

        for (int i = 1; i < statRows.Length; i++)
        {
            if (i <= maxLevel)
            {
                statRows[i].gameObject.SetActive(true);
                string valueText = outGameValueInfoDatabase.GetOutGameValueText(info.key_world, treasureDB.GetValue(id, i));
                if (i == 0)
                {
                    statRows[i].SetRow(i, "미적용");
                }
                else
                {
                    statRows[i].SetRow(i, valueText);
                }
            }
            else
            {
                statRows[i].gameObject.SetActive(false);
            }
        }
    }
}
