using System.Collections;
using System.Collections.Generic;
using BackEnd;
using TMPro;
using UnityEngine.UI;
using UnityEngine;
using Zenject;
using System.Linq;

public class PostList : MonoBehaviour
{
    [SerializeField] private PostListElement postPanelPrefab;
    private List<PostListElement> postPanels = new List<PostListElement>();
    [Inject] private PopupAgent popupAgent;
    void OnEnable()
    {
        ItemPanelInit();
    }
    public void ItemPanelInit()
    {
        List<Post> postList = DatabaseCenter.Get<PostDB>().PostList;

        Transform parent = postPanelPrefab.transform.parent;

            for(int i = 0; i < postPanels.Count; i++)
            {
                postPanels[i].gameObject.SetActive(false);
            }

            for(int i = 0; i < postList.Count; i++)
            {
                PostListElement postElement = null;
                if(i >= postPanels.Count)
                {
                    postElement = Instantiate(postPanelPrefab, parent);
                    postPanels.Add(postElement);
                }
                else
                {
                    postElement = postPanels[i];
                }

                postElement.gameObject.SetActive(true);
                postElement.SetPost(postList[i], popupAgent);
            }
        }
}