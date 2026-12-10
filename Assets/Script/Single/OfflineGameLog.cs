using System.Collections.Generic;

// 스팀판: 뒤끝 게임 로그(Backend.GameLog.InsertLogV2)를 대신한다. 아무것도 보내지 않는다.
public static class OfflineGameLog
{
    public static void InsertLogV2(string logType, Param param)
    {
    }
}

// 스팀판: 뒤끝 SDK의 Param을 대신한다. 게임 로그 인자를 모으는 데만 쓴다.
public class Param : Dictionary<string, object>
{
    public new Param Add(string key, object value)
    {
        this[key] = value;
        return this;
    }

    public Param Add(string key)
    {
        this[key] = null;
        return this;
    }
}
