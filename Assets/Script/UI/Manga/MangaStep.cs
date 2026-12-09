using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;


public class MangaStep : MonoBehaviour
{
    int index = 0;
    bool nextPage = false;
    int isSee;
    [SerializeField] private Button skipAllButton;
    public void Awake()
    {
        skipAllButton.gameObject.SetActive(true);
        isSee = PlayerPrefs.GetInt("Manga1", 0);
        if (isSee != 0)
        {
            gameObject.SetActive(false);
            skipAllButton.gameObject.SetActive(false);
        }
        GetComponent<Image>().color = new Color(1, 1, 1, 1f);
        ShowPage(0);
    }

    public void OnSkipAll()
    {
        PlayerPrefs.SetInt("Manga1", 1);
        gameObject.SetActive(false);
        skipAllButton.gameObject.SetActive(false);
    }

    public void NextPage()
    {
        if (index < transform.childCount - 1 && !nextPage)
        {
            ShowPage(index + 1);
        }
        else if (index == transform.childCount - 1 && !nextPage)
        {
            PlayerPrefs.SetInt("Manga1", 1);
            gameObject.SetActive(false);
            skipAllButton.gameObject.SetActive(false);
        }
    }
    void ShowPage(int page)
    {
            nextPage = true;
        StartCoroutine(ResetNextPage());

        index = page;
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf)
            {
                transform.GetChild(i).gameObject.SetActive(false);
            }
        }
        Transform pageTransform = transform.GetChild(index);
        pageTransform.gameObject.SetActive(true);
        pageTransform.GetComponent<Animator>().Play("P" + index+1, 0, 0);


    }
    IEnumerator ResetNextPage()
    {
        yield return new WaitForSeconds(5f);
        nextPage = false;
    }
}
