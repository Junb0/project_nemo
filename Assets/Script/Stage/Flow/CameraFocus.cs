using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CameraFocus : MonoBehaviour
{
    [SerializeField]
    private Transform target;

    [SerializeField]
    private StageBackGround stageBackGround;

    [SerializeField]
    private GameObject backObj;

    private bool isFocus = false;
    private Camera mainCamera;
    private float size;

    private Tween moveTween;
    private Tween zoomTween;

    private bool enableEffect;

    private void Start()
    {
        GraphicSystemDB graphicSystemDB = DatabaseCenter.Get<GraphicSystemDB>();
        enableEffect = graphicSystemDB.expansionEffect;
        mainCamera = GetComponent<Camera>();

        // 스팀판: 가로 전장이면 카메라를 90도 돌리고 전장 전체가 들어오게(SteamLandscape). 모바일 식은 orthographicSize * (1080/1920) / 화면 비율.
        mainCamera.orthographicSize = SteamLandscape.OrthoSize(mainCamera.orthographicSize);
        transform.rotation = SteamLandscape.ViewRotation;
        SteamBattleLayout.Apply();
        size = mainCamera.orthographicSize;
    }

    public void SetFocus(bool isFocus)
    {
        if (this.isFocus == isFocus) return;

        this.isFocus = isFocus;

        // 트윈 중복 방지
        moveTween?.Kill();
        zoomTween?.Kill();

        if (isFocus)
        {
            // 카메라 이동
            if (enableEffect)
            {
                moveTween = transform.DOMove(target.position - Vector3.forward * 5, 0.3f)
                    .SetEase(Ease.OutQuad);

                // 줌인
                zoomTween = mainCamera.DOOrthoSize(size * 5 / 8f, 0.3f)
                    .SetEase(Ease.OutQuad);


                stageBackGround.down = true;
            }
        }
            else
            {
                
                if (enableEffect)
                {
                    // 카메라 이동
                    moveTween = transform.DOMove(Vector3.zero - Vector3.forward * 5, 0.3f)
                    .SetEase(Ease.OutQuad);

                    // 줌아웃
                    zoomTween = mainCamera.DOOrthoSize(size, 0.3f)
                        .SetEase(Ease.OutQuad);

                    stageBackGround.down = false;
                }

            }
    }
}