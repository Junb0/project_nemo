using System.Collections.Generic;
using System.Numerics;

public struct MissionData
{
    public int id;
    public MissionType type;
    public int var;
    public BigInteger objective;
    public List<ItemArgs> rewards;
    public List<IExtendedMissionData> extendedDatas;
    
    public T GetExtendedData<T>() where T : IExtendedMissionData
    {
        foreach (var extendedData in extendedDatas)
        {
            if (extendedData is T data)
            {
                return data;
            }
        }

        return default;
    }
}