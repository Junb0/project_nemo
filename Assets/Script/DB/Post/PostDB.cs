using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using LitJson;
using BackEnd;

public class Post
{
    public string content;
    public DateTime expirationDate;
    public string title;
    public string indate;
    public string author;

    public PostType type;
    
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
        if (OfflineMode.Enabled) return;
        LoadDataAll();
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
        if (OfflineMode.Enabled) return;
        postList.Clear();
        SendQueue.Enqueue(Backend.UPost.GetPostList,PostType.Admin, 10, bro =>
        { 
            JsonData jsonData = bro.GetReturnValuetoJSON()["postList"];
            if (jsonData == null)
            {
                return;
            }
            for (int i = 0; i < jsonData.Count; i++)
            {
                AddPost(jsonData[i], PostType.Admin);
            }

            Debug.Log("Succsess Post DB");
            RestoreRedDot();
        });    

        SendQueue.Enqueue(Backend.UPost.GetPostList,PostType.Rank, 10, bro =>
        { 
            JsonData jsonDatas = bro.GetReturnValuetoJSON()["postList"];

            if (jsonDatas == null)
            {
                return;
            }
            for (int i = 0; i < jsonDatas.Count; i++)
            {
                AddPost(jsonDatas[i], PostType.Rank);
            }

            RestoreRedDot();
        });    
        SendQueue.Enqueue(Backend.UPost.GetPostList,PostType.Coupon, 10, bro =>
        { 
            JsonData jsonDatas = bro.GetReturnValuetoJSON()["postList"];

            if (jsonDatas == null)
            {
                return;
            }
            for (int i = 0; i < jsonDatas.Count; i++)
            {
                Debug.Log("Add Coupon Post: " + jsonDatas[i].ToString());
                AddPost(jsonDatas[i], PostType.Coupon);
            }

            RestoreRedDot();
        });    
    }

    public void AddPost(JsonData jsonData, PostType postType)
    {
        Post post = new Post();
        if(jsonData.ContainsKey("content"))
        {
            post.content = jsonData["content"].ToString();
        }
        else
        {
            post.content = "";
        }

        if(jsonData.ContainsKey("author"))
        {
            post.author = jsonData["author"].ToString();
        }
        if(jsonData.ContainsKey("rankType")) {
            post.author = jsonData["rankType"].ToString();
        }
        post.title = jsonData["title"].ToString();
        post.indate = jsonData["inDate"].ToString();

        if(jsonData.ContainsKey("expirationDate"))
        {
            post.expirationDate = DateTime.Parse(jsonData["expirationDate"].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("KO-KR"));
        }
        else
        {
            post.expirationDate = DateTime.MaxValue; // No expiration date
        }
        post.type = postType;
        for(int i = 0; i < jsonData["items"].Count; i++)
        {
            PostItem postItem = new PostItem();
            if (jsonData["items"][i]["chartName"].ToString() == "items")
            {
                postItem.itemID = int.Parse(jsonData["items"][i]["item"]["item_id"].ToString());
                postItem.itemType = ItemType.Item;
                postItem.itemValue = int.Parse(jsonData["items"][i]["itemCount"].ToString());
            }
            else if (jsonData["items"][i]["chartName"].ToString() == "titles")
            {
                postItem.itemID = int.Parse(jsonData["items"][i]["item"]["title_id"].ToString());
                postItem.itemType = ItemType.Title;
                postItem.itemValue = 1; // Titles are usually given as a single item
            }
            else //fallback
            {
                postItem.itemID = int.Parse(jsonData["items"][i]["item"]["item_id"].ToString());
                postItem.itemType = ItemType.Item;
                postItem.itemValue = int.Parse(jsonData["items"][i]["itemCount"].ToString());
            }
            post.items.Add(postItem);
        }

        postList.Add(post);

        Debug.Log("POST COUNT: " + postList.Count);
    }

    /// <summary>
    /// 우편을 받는다. 서버 수령이 성공했을 때만 보상을 지급하고, 실패하면 우편을 그대로 두고 null을 돌려준다.
    /// (예전에는 서버 결과와 상관없이 먼저 지급해서 같은 우편을 다시 받을 수 있었다. decisions.md 17)
    /// </summary>
    public List<ItemArgs> ReceivePost(Post post)
    {
        if (OfflineMode.Enabled) return default;
        BackendReturnObject bro = Backend.UPost.ReceivePostItem(post.type, post.indate);
        if (!bro.IsSuccess())
        {
            Debug.LogError($"ReceivePostItem 실패: {bro.GetStatusCode()} {bro.GetMessage()}");
            return null;
        }

        List<ItemArgs> itemArgsList = new List<ItemArgs>();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        if (post.items.Count > 0)
        {
            foreach (var item in post.items)
            {
                if (item.itemType == ItemType.Item)
                {
                    itemArgsList.Add(new ItemArgs(item.itemID, item.itemValue));
                }
                else if (item.itemType == ItemType.Title)
                {
                    DatabaseCenter.Get<PlayerTitleDB>().AddTitle(item.itemID);
                }
            }
        }

        itemsDB.AddItem(itemArgsList);
        postList.Remove(post);
        RestoreRedDot();
        SaveDataManager.Instance.SaveImmediately();
        return itemArgsList;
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
