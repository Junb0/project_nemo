using UnityEngine;
using UnityEngine.UI;
using UniRx;
using System.Collections.Generic;
using TMPro;
using Zenject;
using System.Linq;

public class PvpDeck
{
    public List<PvpDeckNemo> nemoList = new List<PvpDeckNemo>();
    public int[] ids;
    public Vector2[] positions;


}
public class PvpDeckNemo
{
    public NemoInfoDatabase.NemoStatData nemoStatData;
    public bool skill2Active;
    public bool skill3Active;

    public int grade;
    public int battlePoint;
    public int level;
    // 각성(NemoAwakening). 유닛 값 26번째(인덱스 25). 예전 클라이언트는 25개까지만 읽어서 덧붙여도 깨지지 않는다.
    public bool awakened;

}
public class PvpDeckConvert : MonoBehaviour
{
    public static PvpDeck ConvertToPvpDeck(string PVP_DECK)
    {

        PvpDeck pvpDeck = new PvpDeck();
        if(PVP_DECK == null || PVP_DECK == "")
        {
            Debug.LogError("PvpDeckConvert : PVP_DECK is null or empty");
            return pvpDeck;
        }
        string[] deck = PVP_DECK.Split('|');
        int[] id = deck[0].Split(',').Where(s => !string.IsNullOrWhiteSpace(s)).Select(int.Parse).ToArray();
        Vector2[] pos = deck[1].Split(')')
    .Where(x => x.Contains('(')) // '('를 포함한 것만 처리
    .Select(x => x.Split('(')[1])
    .Select(x => x.Split(','))
    .Select(x => new Vector2(float.Parse(x[0]), float.Parse(x[1])))
    .ToArray();
        NemoInfoDatabase.NemoStatData[] stat = new NemoInfoDatabase.NemoStatData[id.Length];
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        bool skill2 = false;
        bool skill3 = false;
        int grade = 0;
        int battlePoint = 0;
        int level = 0;
        bool awakened = false;
        for (int i = 0; i < id.Length; i++)
        {
            int idx = 2 + i;
            float[] statData = deck[idx].Split(',').Where(s => !string.IsNullOrWhiteSpace(s)).Select(float.Parse).ToArray();
            stat[i] = new NemoInfoDatabase.NemoStatData();
            stat[i].attackSpeed = statData[0];
            stat[i].attFactor = nemoInfoDatabase.GetNemoDefaultStat(id[i]).attFactor;
            stat[i].criticalChance = statData[1];
            stat[i].criticalDamage = statData[2];
            stat[i].damage = statData[3];
            stat[i].finalDamage = statData[4];
            stat[i].finalHp = statData[5];
            stat[i].guard = statData[6];
            stat[i].hp = statData[7];
            stat[i].hpDrain = statData[8];
            stat[i].hpRegen = statData[9];
            stat[i].ignoreGuard = statData[10];
            stat[i].range = statData[11];
            stat[i].size = statData[12];
            stat[i].skillCoolTime = new float[3];
            stat[i].skillCoolTime[0] = statData[13];
            stat[i].skillCoolTime[1] = statData[14];
            stat[i].skillCoolTime[2] = statData[15];
            stat[i].skillDamage = new float[3];
            stat[i].skillDamage[0] = statData[16];
            stat[i].skillDamage[1] = statData[17];
            stat[i].skillDamage[2] = statData[18];
            stat[i].speed = statData[19];
            skill2 = statData[20] == 1 ? true : false;
            skill3 = statData[21] == 1 ? true : false;
            Debug.Log("개수 : " + statData.Length);
            if (statData.Length > 22)
            {
                grade = (int)statData[22];
                battlePoint = (int)statData[23];
                level = (int)statData[24];
            }
            else
            {
                grade = 1;
                battlePoint = 0;
                level = 0;
            }
            awakened = statData.Length > 25 && statData[25] == 1;
            stat[i].hpFactor = nemoInfoDatabase.GetNemoDefaultStat(id[i]).hpFactor;

            PvpDeckNemo pvpDeckNemo = new PvpDeckNemo();
            pvpDeckNemo.nemoStatData = stat[i];
            pvpDeckNemo.skill2Active = skill2;
            pvpDeckNemo.skill3Active = skill3;
            pvpDeckNemo.grade = grade;
            pvpDeckNemo.battlePoint = battlePoint;
            pvpDeckNemo.level = level;
            pvpDeckNemo.awakened = awakened;
            pvpDeck.nemoList.Add(pvpDeckNemo);
        }

        pvpDeck.ids = id;
        pvpDeck.positions = pos;

        return pvpDeck;
    }
    public static string ConvertToString(PvpDeck pvpDeck)
    {
        string deck = string.Join(",", pvpDeck.ids);
        string positions = string.Join("),(", pvpDeck.positions.Select(p => $"({p.x},{p.y})"));
        List<string> statList = new List<string>();
        foreach (var nemo in pvpDeck.nemoList)
        {
            statList.Add($"{nemo.nemoStatData.attackSpeed},{nemo.nemoStatData.criticalChance},{nemo.nemoStatData.criticalDamage}," +
                $"{nemo.nemoStatData.damage},{nemo.nemoStatData.finalDamage},{nemo.nemoStatData.finalHp}," +
                $"{nemo.nemoStatData.guard},{nemo.nemoStatData.hp},{nemo.nemoStatData.hpDrain}," +
                $"{nemo.nemoStatData.hpRegen},{nemo.nemoStatData.ignoreGuard},{nemo.nemoStatData.range}," +
                $"{nemo.nemoStatData.size},{string.Join(",", nemo.nemoStatData.skillCoolTime)},{string.Join(",", nemo.nemoStatData.skillDamage)}," +
                $"{nemo.nemoStatData.speed},{(nemo.skill2Active ? 1 : 0)},{(nemo.skill3Active ? 1 : 0)}" +
                $",{nemo.grade},{nemo.battlePoint},{nemo.level},{(nemo.awakened ? 1 : 0)}");
        }
        return $"{deck}|{positions}|{string.Join("|", statList)}";
    }
    
    public static int GetPvpDeckPower(string deckData)
    {
        PvpDeck pvpDeck = ConvertToPvpDeck(deckData);
        int totalPower = 0;
        foreach (var nemo in pvpDeck.nemoList)
        {
            totalPower += nemo.battlePoint;
        }
        return totalPower;
    }
    public static string CreatePvpDeck(UserDeckDB.DeckType deckType)
    {

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        string deckData = "";
        foreach (var data in userDeckDB.GetDeckData(deckType).nemoPosition)
        {
            deckData += data.Key.ToString() + ",";
        }
        deckData += "|";
        foreach (var data in userDeckDB.GetDeckData(deckType).nemoPosition)
        {
            deckData += data.Value.ToString() + ",";
        }
        deckData += "|";
        foreach (var data in userDeckDB.GetDeckData(deckType).nemoPosition)
        {
            NemoInfoDatabase.NemoStatData stat = NemoStatGetter.GetNemoStatData(data.Key);
            deckData += stat.attackSpeed.ToString() + ",";
            deckData += stat.criticalChance.ToString() + ",";
            deckData += stat.criticalDamage.ToString() + ",";
            deckData += stat.damage.ToString() + ",";
            deckData += stat.finalDamage.ToString() + ",";
            deckData += stat.finalHp.ToString() + ",";
            deckData += stat.guard.ToString() + ",";
            deckData += stat.hp.ToString() + ",";
            deckData += stat.hpDrain.ToString() + ",";
            deckData += stat.hpRegen.ToString() + ",";
            deckData += stat.ignoreGuard.ToString() + ",";
            deckData += stat.range.ToString() + ",";
            deckData += stat.size.ToString() + ",";
            deckData += stat.skillCoolTime[0].ToString() + ",";
            deckData += stat.skillCoolTime[1].ToString() + ",";
            deckData += stat.skillCoolTime[2].ToString() + ",";
            deckData += stat.skillDamage[0].ToString() + ",";
            deckData += stat.skillDamage[1].ToString() + ",";
            deckData += stat.skillDamage[2].ToString() + ",";
            deckData += stat.speed.ToString() + ",";
            deckData += userNemoDB.GetNemoGrade(data.Key) >= 2 ? "1" + "," : "0" + ",";
            deckData += userNemoDB.GetNemoGrade(data.Key) >= 3 ? "1" + "," : "0" + ",";
            deckData += userNemoDB.GetNemoGrade(data.Key).ToString() + ",";
            deckData += NemoStatGetter.GetTotalPower(data.Key).ToString() + ",";
            deckData += userNemoDB.GetNemoData(data.Key).level.ToString();
            deckData += NemoAwakening.IsAwakenedId(data.Key) ? ",1" : ",0";
            deckData += "|";
        }
        return deckData;
    }
}