using System.Collections.Generic;
using UnityEngine;

public class StageEnemySkillUse
{
    private List<bool[]> unitSkillUseList;
    public bool[] UnitSkillUse(int id)
    {
        if(unitSkillUseList.Count>id)
        {
            return unitSkillUseList[id];
        }
        else
        {
            return new bool[]{false,false,false};
        }
    }
    public StageEnemySkillUse()
    {
        unitSkillUseList = new List<bool[]>();
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        unitSkillUseList.Clear();
        for (int i = 0; i <= nemoInfoDatabase.GetNemoCount()+10; i++)
        {
            unitSkillUseList.Add(new bool[] { false, false, false });
        }
        unitSkillUseList[0] = new bool[] { false, false, false };
        unitSkillUseList[1] = new bool[] { true, false, false };//파이터
        unitSkillUseList[2] = new bool[] { false, true, false };
        unitSkillUseList[3] = new bool[] { true, false, false };
        unitSkillUseList[4] = new bool[] { true, false, false };
        unitSkillUseList[5] = new bool[] { true, false, false };
        unitSkillUseList[6] = new bool[] { true, false, false };
        unitSkillUseList[7] = new bool[] { false, false, true };
        unitSkillUseList[8] = new bool[] { false, true, false };
        unitSkillUseList[9] = new bool[] { true, false, false };
        unitSkillUseList[10] = new bool[] { false, true, false };
        unitSkillUseList[11] = new bool[] { true, false, false };
        unitSkillUseList[12] = new bool[] { false, false, true };
        unitSkillUseList[13] = new bool[] { false, false, false };
        unitSkillUseList[14] = new bool[] { true, false, false };
        unitSkillUseList[15] = new bool[] { false, true, false };
        unitSkillUseList[16] = new bool[] { true, false, false };
        unitSkillUseList[17] = new bool[] { false, false, false };
        unitSkillUseList[18] = new bool[] { false, true, false };
        unitSkillUseList[19] = new bool[] { false, true, false };
        unitSkillUseList[20] = new bool[] { false, false, true };
        unitSkillUseList[21] = new bool[] { false, false, true };
        unitSkillUseList[22] = new bool[] { false, false, true };
        unitSkillUseList[23] = new bool[] { true, false, false };
        unitSkillUseList[24] = new bool[] { true, false, false };
        unitSkillUseList[25] = new bool[] { true, false, false };
        unitSkillUseList[26] = new bool[] { true, false, false };
        unitSkillUseList[27] = new bool[] { true, false, false };
        unitSkillUseList[28] = new bool[] { true, false, false };
        unitSkillUseList[29] = new bool[] { false, true, false };
        unitSkillUseList[30] = new bool[] { true, false, false };
        unitSkillUseList[31] = new bool[] { false, true, false };
        unitSkillUseList[32] = new bool[] { false, false, false };
        unitSkillUseList[33] = new bool[] { false, false, false };
        unitSkillUseList[34] = new bool[] { false, false, false };
        unitSkillUseList[35] = new bool[] { true, false, false };
        unitSkillUseList[36] = new bool[] { true, false, false };
        unitSkillUseList[37] = new bool[] { true, false, false };
        unitSkillUseList[38] = new bool[] { true, false, false };
        unitSkillUseList[39] = new bool[] { true, false, false };
        unitSkillUseList[40] = new bool[] { false, false, false };
    }
}