using Crystal;
using UnityEngine;

public class SafeAreaDismissObject : MonoBehaviour
{
    [SerializeField] private SafeArea safeArea;
    [SerializeField] private RectTransform rectTransform;

    public void Update()
    {
        RectTransform safeAreaRectTransform = safeArea.GetComponent<RectTransform>();
        rectTransform.offsetMin = -safeAreaRectTransform.offsetMin;
        rectTransform.offsetMax = -safeAreaRectTransform.offsetMax;

        // rectTransform.rect.Set()
    }
}
