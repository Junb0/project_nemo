using UnityEngine;
using UniRx;
public class AnotherStoryPopup : MonoBehaviour
{
    [SerializeField] private AnotherStorySelectPopup themaSelectGroup;
    [SerializeField] private AnotherStoryStagePopup anotherStoryStagePopup;

    private void Start()
    {
        themaSelectGroup.OnClickAnotherStorySelectButton.Subscribe(id =>
        {
            OnSelectAnotherStoryThema(id);
        }).AddTo(this);
    }

    public void OnEnable()
    {
        OnViewThemaSelect();
    }

    public void OnSelectAnotherStoryThema(int id)
    {
        themaSelectGroup.gameObject.SetActive(false);
        anotherStoryStagePopup.gameObject.SetActive(true);
        anotherStoryStagePopup.SetId(id);
    }

    public void OnViewThemaSelect()
    {
        anotherStoryStagePopup.gameObject.SetActive(false);
        themaSelectGroup.gameObject.SetActive(true);
    }
}