using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class Post
{
    public string content;
    public DateTime expirationDate;
    public string title;
    public string indate;
    public string author;

    
    public List<PostItem> items = new List<PostItem>();
}

public class PostItem
{
    public ItemType itemType;
    public int itemID;
    public int itemValue;
}
public enum ItemType
{
    None = 0,
    Item = 1,
    Title = 2
}
public class PostDB : WritableDatabase, IDatabaseLoad
{
    private List<Post> postList = new List<Post>();
    public List<Post> PostList { get => postList; }

    public string RedDotPath = "Lobby/Post";

    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get { return progress; }
        set { progress = value; }
    }


    public PostDB()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public override void Load()
    {
        
    }   

    public override void Save()
    {
        
    }

    public int LoadData(string dataKey)
    {
        return 0;
    }
    public void LoadDataAll()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }


    /// <summary>
    /// 우편을 받는다. 서버 수령이 성공했을 때만 보상을 지급하고, 실패하면 우편을 그대로 두고 null을 돌려준다.
    /// (예전에는 서버 결과와 상관없이 먼저 지급해서 같은 우편을 다시 받을 수 있었다. decisions.md 17)
    /// </summary>
    public List<ItemArgs> ReceivePost(Post post)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return default;
    }

    public void RestoreRedDot()
    {
        if (postList.Count > 0)
        {
            RedDotController.ActiveRedDot(RedDotPath);
        }
        else
        {
            RedDotController.DisableRedDot(RedDotPath);
        }
    }
    public void SaveData(string dataKey)
    {
    }
}
