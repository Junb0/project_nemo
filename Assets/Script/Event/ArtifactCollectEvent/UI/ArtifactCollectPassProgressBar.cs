using UnityEngine;
using TMPro;
using Zenject;
using UniRx;

public class ArtifactCollectPassProgressBar : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private SlicedFilledImage progressBar;

    [Inject] private ArtifactCollectEventPass _artifactCollectEventPass;
    [Inject] private PopupAgent popupAgent;
    private void Start()
    {
        _artifactCollectEventPass.OnPointChanged.Subscribe(_ => UpdateProgress()).AddTo(this);
        UpdateProgress();
    }

    public void UpdateProgress()
    {
        int point = _artifactCollectEventPass.GetTotalPoint();
        int level = _artifactCollectEventPass.GetTotalLevel();

        progressText.text = $"{point % 100}/100";
        levelText.text = $"LV.{level}";
        progressBar.fillAmount = (float)(point % 100) / 100f;
    }

    public void OnOpenPassPopup()
    {
        PassPopup_Ruby passPopup_Ruby = popupAgent.PushPopup("Popup/ArtifactCollectPass").GetComponent<PassPopup_Ruby>();
        passPopup_Ruby.SetProduct("artifact_collect_pass", _artifactCollectEventPass.CurrentPass, _artifactCollectEventPass);
    }
}
