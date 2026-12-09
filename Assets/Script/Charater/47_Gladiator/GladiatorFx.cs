using UnityEngine;

/// <summary>
/// 검투사 결투 선언 연출(2026-10-22 사용자: "돌진 후 1타여도 되니 간지나게"). 전투 판정과는 상관없는 그림만 다룬다.
/// - Ghost: 돌진 중 남기는 잔상. 반투명으로 시작해 사라지면 스스로 지운다.
/// - Slash: 도착해 벨 때 대상 위에 펼쳐지는 초승달 베기 궤적. 빠르게 커지며 살짝 휘돌고 사라진다.
/// 스킬이 12초에 한 번이라 풀 없이 만들고 지운다.
/// </summary>
public class GladiatorFx : MonoBehaviour
{
    private enum Kind { Ghost, Slash }

    private Kind kind;
    private SpriteRenderer sr;
    private float time;
    private float life;
    private Vector3 baseScale;
    private float startAngle;
    private Color baseColor;

    public static void SpawnGhost(SpriteRenderer source)
    {
        if (source == null || source.sprite == null) return;
        var fx = Create("GladiatorGhost", source.sprite, source, -1);
        fx.transform.SetPositionAndRotation(source.transform.position, source.transform.rotation);
        fx.transform.localScale = source.transform.lossyScale;
        fx.Init(Kind.Ghost, 0.25f, new Color(1f, 0.9f, 0.6f, 0.55f));
    }

    public static void SpawnSlash(Sprite sprite, SpriteRenderer sortingSource, Vector3 position, Vector3 direction, float size)
    {
        if (sprite == null) return;
        var fx = Create("GladiatorSlash", sprite, sortingSource, 5);
        fx.transform.position = position;
        // 그림은 위쪽을 향한 초승달이라, 돌진 방향으로 눕힌다.
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        fx.transform.rotation = Quaternion.Euler(0, 0, angle + 35f);
        fx.transform.localScale = Vector3.one * size;
        fx.Init(Kind.Slash, 0.35f, Color.white);
    }

    private static GladiatorFx Create(string name, Sprite sprite, SpriteRenderer sortingSource, int orderOffset)
    {
        var go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        if (sortingSource != null)
        {
            sr.sortingLayerID = sortingSource.sortingLayerID;
            sr.sortingOrder = sortingSource.sortingOrder + orderOffset;
        }
        var fx = go.AddComponent<GladiatorFx>();
        fx.sr = sr;
        return fx;
    }

    private void Init(Kind kind, float life, Color color)
    {
        this.kind = kind;
        this.life = life;
        baseColor = color;
        sr.color = color;
        baseScale = transform.localScale;
        startAngle = transform.eulerAngles.z;
        time = 0f;
    }

    private void Update()
    {
        time += Time.deltaTime;
        float t = Mathf.Clamp01(time / life);
        if (kind == Kind.Ghost)
        {
            sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * (1f - t));
        }
        else
        {
            // 0.06초 만에 0.6배 → 1.15배로 '쫙' 펼치고, 그 뒤 1배로 가라앉으며 30도 휘돌고 흐려진다.
            float grow = time < 0.06f ? Mathf.Lerp(0.6f, 1.15f, time / 0.06f) : Mathf.Lerp(1.15f, 1f, Mathf.Clamp01((time - 0.06f) / 0.1f));
            transform.localScale = baseScale * grow;
            transform.rotation = Quaternion.Euler(0, 0, startAngle - 30f * Mathf.SmoothStep(0f, 1f, t));
            float fade = t < 0.5f ? 1f : 1f - (t - 0.5f) / 0.5f;
            sr.color = new Color(1f, 1f, 1f, fade);
        }
        if (time >= life) Destroy(gameObject);
    }
}
