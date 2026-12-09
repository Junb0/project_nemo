using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NemoPieceInfoDatabase : Database
{
    public class NemoPieceInfo
    {
        public int grade;
        public int piece;
    }    

    private Dictionary<int, NemoPieceInfo> nemoPieceInfoDic = new Dictionary<int, NemoPieceInfo>();
    
    public NemoPieceInfoDatabase()
    {
        Load();
    }

    public void Load()
    {
        var table = ReadResource("Table/nemo_piece");

        for (int i = 0; i < table.Count; ++i)
        {
            NemoPieceInfo nemoPieceInfo = new NemoPieceInfo();
            nemoPieceInfo.grade = GetInt(table[i], "grade");
            nemoPieceInfo.piece = GetInt(table[i], "count");

            nemoPieceInfoDic.Add(nemoPieceInfo.grade, nemoPieceInfo);
        }
    }

    public int GetPieceCount(int id)
    {
        if (nemoPieceInfoDic.ContainsKey(id))
        {
            return nemoPieceInfoDic[id].piece;
        }

        return 0;
    }
}
