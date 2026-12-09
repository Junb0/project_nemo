using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class SelfPlayerCurrectListTitle : MonoBehaviour
{
    [SerializeField] private Transform titleListContent;
    [SerializeField] private GameObject titleListPanel;

    private void Start()
    {
        PlayerTitleDB playerTitleDB = DatabaseCenter.Get<PlayerTitleDB>();

        playerTitleDB.OnTitleListChanged.Subscribe(_ => InitializeTitleList()).AddTo(this);

        // Initialize title list
        InitializeTitleList();
    }

    private void InitializeTitleList()
    {
        PlayerTitleDB playerTitleDB = DatabaseCenter.Get<PlayerTitleDB>();
        // Clear existing titles
        foreach (Transform child in titleListContent)
        {
            if (child.gameObject == titleListPanel) continue; // Keep the panel itself
            Destroy(child.gameObject);
        }
        foreach (var title in playerTitleDB.GetHasTitleDic())
        {
            if (!title.Value) continue;
            GameObject titleItem = Instantiate(titleListPanel, titleListContent);
            titleItem.gameObject.SetActive(true);
            PlayerTitlePanel titleImage = titleItem.GetComponent<PlayerTitlePanel>();
            Debug.Log("Adding title: " + title.Key);
            titleImage.SetTitle(title.Key);

            Button button = titleItem.GetComponent<Button>();
            button.onClick.AddListener(() =>
            {
                playerTitleDB.SetCurrentTitleId(title.Key);
            });
        }
    }


}