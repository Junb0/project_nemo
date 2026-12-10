using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class StageBackgroundImage : MonoBehaviour
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private SpriteRenderer backgroundSprite;
    [SerializeField] private SpriteRenderer leftWall;
    [SerializeField] private SpriteRenderer rightWall;
    [SerializeField] private SpriteRenderer bottomWall;
    [SerializeField] private SpriteRenderer topWall;

    [Inject]
    public void Construct()
    {
        backgroundSprite.gameObject.SetActive(false);
        if (backgroundImage != null)
        {
            Sprite sprite = AddressableLoader.Load<Sprite>("StageBackground/" + GetThemeKey());
            backgroundImage.sprite = sprite;
        }

        if (leftWall != null)
        {
            //Sprite sprite = AddressableLoader.Load<Sprite>("Wall/" + NormalStageSystem.GetStageWorld());
            //leftWall.sprite = sprite;
            Sprite sprite = AddressableLoader.Load<Sprite>("Wall/" + GetThemeKey());
            leftWall.sprite = sprite;
        }

        if (rightWall != null)
        {
            //Sprite sprite = AddressableLoader.Load<Sprite>("Wall/" + NormalStageSystem.GetStageWorld());
            //rightWall.sprite = sprite;
            Sprite sprite = AddressableLoader.Load<Sprite>("RWall/" + GetThemeKey());
            rightWall.sprite = sprite;
            rightWall.flipX = true;
        }

        if (bottomWall != null)
        {
            //Sprite bottomSprite = AddressableLoader.Load<Sprite>("BottomWall/" + 1);
            //bottomWall.sprite = bottomSprite;
            //bottomWall.drawMode = SpriteDrawMode.Tiled;
            //bottomWall.size = new Vector2(1.5f, 0.9019869f);
            Sprite bottomSprite;
            //if (NormalStageSystem.STAGE_TYPE == StageType.STAGE || NormalStageSystem.STAGE_TYPE == StageType.STAGE_CONTINUE)
            // {
            //    bottomSprite = AddressableLoader.Load<Sprite>("BottomWall/" + NormalStageSystem.GetStageWorld());
            //}
            //else
            {
                bottomSprite = AddressableLoader.Load<Sprite>("BottomWall/1");
            }
            bottomWall.sprite = bottomSprite;
            bottomWall.drawMode = SpriteDrawMode.Tiled;
            bottomWall.size = new Vector2(1.5f, 0.9019869f);
            if (SteamLandscape.Enabled) ExtendBottomWall();
        }

        if (topWall != null)
        {
            //Sprite topSprite = AddressableLoader.Load<Sprite>("TopWall/" + NormalStageSystem.GetStageWorld());
            //topWall.sprite = topSprite;
            //topWall.drawMode = SpriteDrawMode.Tiled;
            //topWall.size = new Vector2(1.32f, 0.7169362f);
            Sprite topSprite;
            Vector2 size = new Vector2(1.32f, 0.7169362f);
            int depth = -5;
            if (NormalStageSystem.STAGE_TYPE == StageType.STAGE || NormalStageSystem.STAGE_TYPE == StageType.STAGE_CONTINUE)
            {
                if (NormalStageSystem.GetStageWorld() == 2 || NormalStageSystem.GetStageWorld() == 1100)
                {
                    topSprite = AddressableLoader.Load<Sprite>("TopWall/1");
                }
                else if (NormalStageSystem.GetStageWorld() == 1000)
                {
                    topSprite = null;
                    //AddressableLoader.Load<Sprite>("TopWall/1000");
                    size = new Vector2(1.5f, 0.7169362f);
                    depth = -7;
                }
                else if(NormalStageSystem.GetStageWorld() == 3)
                {
                    size = new Vector2(1.6f, 0.7169362f);
                    topSprite = AddressableLoader.Load<Sprite>("TopWall/3");
                }
                else if (NormalStageSystem.GetStageWorld() == 4)
                {
                    topSprite = AddressableLoader.Load<Sprite>("TopWall/1");
                }
                else
                {
                    topSprite = AddressableLoader.Load<Sprite>("TopWall/" + NormalStageSystem.GetStageWorld());
                }
                //+ NormalStageSystem.GetStageWorld());
            }
            else if (NormalStageSystem.STAGE_TYPE == StageType.RANKPVP)
            {
                depth = -7;
                topSprite = AddressableLoader.Load<Sprite>("TopWall/arena");
                size = new Vector2(1.6f, 0.7169362f);
            }
            else if(NormalStageSystem.STAGE_TYPE == StageType.TOWER)
            {
                topSprite = AddressableLoader.Load<Sprite>("TopWall/TOWER");
                size = new Vector2(1.6f, 0.7169362f);
            }
            else if(NormalStageSystem.STAGE_TYPE == StageType.QUIZ)
            {
                topSprite = null;
                size = new Vector2(1.6f, 0.7169362f);
            }
            else
            {
                topSprite = AddressableLoader.Load<Sprite>("TopWall/1");
            }
            topWall.sortingOrder = depth;
            topWall.sprite = topSprite;
            topWall.drawMode = SpriteDrawMode.Tiled;
            topWall.size = size;
        }
        
        if(NormalStageSystem.STAGE_TYPE == StageType.STAGE || NormalStageSystem.STAGE_TYPE == StageType.STAGE_CONTINUE)
        {
            /*
            if (NormalStageSystem.GetStageWorld() == 1000)
            {
                leftWall.GetComponent<SpriteRenderer>().sprite = null;
                rightWall.GetComponent<SpriteRenderer>().sprite = null;
                bottomWall.GetComponent<SpriteRenderer>().sprite = null;
                topWall.GetComponent<SpriteRenderer>().sprite = null;
                backgroundImage.gameObject.SetActive(false);
                if (backgroundSprite != null)
                {
                    backgroundSprite.gameObject.SetActive(true);
                    backgroundSprite.sprite = AddressableLoader.Load<Sprite>("StageBackground/1000");
                }
            }*/
        }
    }

    // 21:9처럼 옆으로 긴 화면은 왼쪽 판넬(전장 아래쪽 벽)보다 더 왼쪽까지 보인다. 같은 벽을 뒤집어 한 장 더 이어 붙인다.
    private void ExtendBottomWall()
    {
        var more = Instantiate(bottomWall);
        more.name = "Bottom wall (wide screen)";
        Destroy(more.GetComponent<NamoOutLine>()); // 전장 경계 표시는 원래 벽만
        more.flipY = !bottomWall.flipY;
        more.transform.SetParent(bottomWall.transform, false);
        float pivot = bottomWall.sprite.pivot.y / bottomWall.sprite.rect.height; // 뒤집기는 기준점을 축으로 돈다
        more.transform.localPosition = new Vector3(0, -2 * pivot * bottomWall.size.y, 0);
        more.transform.localScale = Vector3.one;
    }

    /// <summary>
    /// 배경, 왼쪽 벽, 오른쪽 벽 스프라이트 주소의 뒷부분. "StageBackground/", "Wall/", "RWall/" 뒤에 붙는다.
    /// 일반 스테이지는 월드 번호(하드 모드는 "h", 단 하드 4월드는 "4"), 그 외 모드는 모드별 고정 이름.
    /// </summary>
    private static string GetThemeKey()
    {
        string devTheme = SteamDevRun.ThemeKey; // 스팀판 개발용 판이 켜져 있으면 그 판의 지역 배경
        if (devTheme != null) return devTheme;
        if (NormalStageSystem.STAGE_TYPE == StageType.STAGE || NormalStageSystem.STAGE_TYPE == StageType.STAGE_CONTINUE)
        {
            int world = NormalStageSystem.GetStageWorld();
            if (world == ColosseumConfig.WORLD) return "4"; // 차원 콜로세움은 4월드(우주) 배경
            if (NormalStageSystem.stageInfo.isHardMode)
            {
                return world == 4 ? "4" : world + "h";
            }
            return world.ToString();
        }
        switch (NormalStageSystem.STAGE_TYPE)
        {
            case StageType.RANKPVP: return "arena";
            case StageType.TOWER: return "TOWER";
            case StageType.QUIZ: return "1000";
            case StageType.INFINITY_STAGE: return "Inf";
            default: return "1";
        }
    }
}
