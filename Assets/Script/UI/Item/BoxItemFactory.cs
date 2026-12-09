using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxItemFactory
{
    public static bool IsBoxItem(int id)
    {
        BoxItemInfoDatabase boxItemInfoDatabase = DatabaseCenter.Get<BoxItemInfoDatabase>();
        if (boxItemInfoDatabase.IsBoxItem(id))        
        {
            return true;
        }

        return id >= 105 && id <= 113 || id >= 116 && id <= 123 || id == 127 || id == 128 || id >= 129 && id <= 147;
    }

    public static IUseableItem CreateBoxItem(int id, ItemsData itemsData)
    {
        switch (id)
        {
            case 105:
                return new BoxItem(id, itemsData, SMEventRankRewardPopup.GetRankReward(1), new List<int> { 186 });
            case 106:
                return new BoxItem(id, itemsData, SMEventRankRewardPopup.GetRankReward(2), new List<int> { 187 });
            case 107:
                return new BoxItem(id, itemsData, SMEventRankRewardPopup.GetRankReward(3), new List<int> { 188 });
            case 108:
                return new BoxItem(id, itemsData, SMEventRankRewardPopup.GetRankReward(4), new List<int> { 189 });
            case 109:
                return new BoxItem(id, itemsData, SMEventRankRewardPopup.GetRankReward(5), new List<int> { 190 });
            case 110:
                return new BoxItem(id, itemsData, SMEventRankRewardPopup.GetRankReward(6), new List<int> { 191 });
            case 111:
                return new BoxItem(id, itemsData, SMEventRankRewardPopup.GetRankReward(7), new List<int> { 192 });
            case 112:
                return new BoxItem(id, itemsData, SMEventRankRewardPopup.GetRankReward(8));
            case 113:
                return new BoxItem(id, itemsData, SMEventRankRewardPopup.GetRankReward(9));
            case 129:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(1));
            case 130:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(2));
            case 131:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(3));
            case 132:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(4));
            case 133:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(5));
            case 134:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(6));
            case 135:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(7));
            case 136:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(8));
            case 137:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(9));
            case 138:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(10));
            case 139:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(1), new List<int> { 307 });
            case 140:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(2), new List<int> { 308 });
            case 141:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(3), new List<int> { 309 });
            case 142:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(4), new List<int> { 310 });
            case 143:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(5), new List<int> { 311 });
            case 144:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(6), new List<int> { 312 });
            case 145:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(7), new List<int> { 313 });
            case 146:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(8), new List<int> { 314 });
            case 147:
                return new BoxItem(id, itemsData, PvpRankRewardPopup.GetRankReward(9), new List<int> { 315 });
            default:
                BoxItemInfoDatabase boxItemInfoDatabase = DatabaseCenter.Get<BoxItemInfoDatabase>();
                if (boxItemInfoDatabase.IsBoxItem(id))
                {
                    return boxItemInfoDatabase.GetBoxItem(id, itemsData);
                }
                else
                {
                return CreateGuildBoxItem(id, itemsData);
            }
        }
    }



    /*
1위 길드 상자 (신화)(1위)
다이아 1000개, 혼돈의 수정 120개
1위 길드

2위 길드 상자 (신화)(2위)
다이아 900개, 혼돈의 수정 110개

3위 길드 상자(신화)(3위)
다이아 750개 혼돈의 수정 90개

4위 길드 상자(유물)(4위)
다이아 600개 혼돈의 수정 75개

5위 길드 상자(유물)(5위)
다이아 500개 혼돈의 수정 60개

전설 길드 상자(전설)(6,7위)
다이아 400개 혼돈의 수정 45개

희귀 길드 상자(희귀)(8,9,10위)
다이아 300개 혼돈의 수정 30개

일반 길드 상자(일반)(순위밖)
다이아 200개, 혼돈의 수정 10개
    */

    public static IUseableItem CreateGuildBoxItem(int id, ItemsData itemsData)
    {
        switch (id)
        {
            case 116:
                return new BoxItem(id, itemsData, GuildRankRewardPopup.GetRankReward(1));
            case 117:
                return new BoxItem(id, itemsData, GuildRankRewardPopup.GetRankReward(2));
            case 118:
                return new BoxItem(id, itemsData, GuildRankRewardPopup.GetRankReward(3));
            case 119:
                return new BoxItem(id, itemsData, GuildRankRewardPopup.GetRankReward(4));
            case 120:
                return new BoxItem(id, itemsData, GuildRankRewardPopup.GetRankReward(5));
            case 121:
                return new BoxItem(id, itemsData, GuildRankRewardPopup.GetRankReward(6));
            case 122:
                return new BoxItem(id, itemsData, GuildRankRewardPopup.GetRankReward(7));
            case 123:
                return new BoxItem(id, itemsData, GuildRankRewardPopup.GetRankReward(10));
            case 127:
                return new BoxItem(id, itemsData, GuildRankRewardPopup.GetRankReward(8));
            case 128:
                return new BoxItem(id, itemsData, GuildRankRewardPopup.GetRankReward(9));
            default:
                return null;
        }
    }
}
