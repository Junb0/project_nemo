using UnityEngine;

/// <summary>
/// 보석술사(1048, 클래스 이름은 NamoWiseSage) 공격 오브젝트의 움직임. 보석술사 전용 공격 프리팹에만 붙인다.
/// 처음엔 말랑한 젤리(Wobble·Pop)였다가, 이름을 보석술사로 바꾸며 각진 보석 느낌(Twinkle·Snap)으로 바꿨다(2026-10-22 사용자).
/// - Wobble: 날아가는 동안 가로·세로가 번갈아 늘었다 줄었다 한다.
/// - Pop: 생기자마자 '퐁' 하고 커졌다가 출렁이며 가라앉고, 끝에 흐려지며 사라진다. 끝나면 DestorySelf로 회수한다.
/// - Twinkle(투사체): 크기가 부드럽게가 아니라 계단식으로 번쩍인다(1 ↔ 1.2). 맞는 범위는 그대로 두려고 BoxCollider2D 크기를 거꾸로 맞춘다.
/// - Snap(결정 파열): 순간적으로 커졌다 멈추고(출렁임 없음), 끝에 3단계로 끊기며 사라진다. 끝나면 DestorySelf로 회수한다.
///   피해 판정은 원래 폭발 애니메이션(ExplodeAnimator: 0.33~0.5초에만 콜라이더를 켜고 반지름을 줄인다)이 그대로 맡는다.
///   그 애니메이션이 이번 프레임에 쓴 크기·반지름을 읽어, 보이는 크기를 바꿔도 실제 판정 반지름(크기 × 반지름)이 원래와 같도록 반지름을 다시 맞춘다.
/// Wobble은 소환 코드가 정한 localScale을 첫 프레임에 읽어 그 위에 곱한다. Pop은 원래 폭발 애니메이션처럼 절대 크기(popScale)를 쓴다(크기 = 공격 범위).
/// </summary>
public class JellyMotion : MonoBehaviour
{
    public enum Mode { Wobble, Pop, Twinkle, Snap }

    [SerializeField] private Mode mode = Mode.Wobble;
    [SerializeField] private float amount = 0.16f;
    [SerializeField] private float frequency = 14f;
    [SerializeField] private float popDuration = 1f;
    // Pop 크기(절대값). 원래 쓰던 폭발 애니메이션(Explode: 1초 동안 크기 0→6→8)과 공격 범위가 비슷하도록 7로 둔다.
    [SerializeField] private float popScale = 7f;
    // Pop 투명도: 젤리처럼 살짝 비치게 해서 뒤의 유닛이 가려지지 않게 한다.
    [SerializeField] private float popOpacity = 0.8f;

    private Vector3 baseScale;
    private bool hasBase;
    private float time;
    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private BoxCollider2D box;
    private Vector2 boxSize;
    private CircleCollider2D circle;
    private Quaternion baseRotation;

    private void OnEnable()
    {
        hasBase = false;
        time = 0f;
    }

    private void LateUpdate()
    {
        if (!hasBase)
        {
            baseScale = transform.localScale;
            hasBase = true;
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null) baseColor = spriteRenderer.color;
            baseRotation = transform.localRotation;
            if (box == null) { box = GetComponent<BoxCollider2D>(); if (box != null) boxSize = box.size; }
            if (circle == null) circle = GetComponent<CircleCollider2D>();
        }
        time += Time.deltaTime;

        if (mode == Mode.Twinkle)
        {
            float f = ((int)(time / 0.07f)) % 2 == 1 ? 1.2f : 1f;
            transform.localScale = baseScale * f;
            if (box != null) box.size = boxSize / f;
            return;
        }
        if (mode == Mode.Snap)
        {
            // 0.06초에 0 → 1.15, 0.1초에 1로 딱 멈춘다. 마지막 0.3초는 3단계(2/3, 1/3, 0)로 끊기며 사라진다.
            // 애니메이션이 이번 프레임에 쓴 값(판정용)을 먼저 읽는다.
            float hitRadius = circle != null ? circle.radius * transform.localScale.x : 0f;
            float k = time < 0.06f ? Mathf.Lerp(0.05f, 1.15f, time / 0.06f) : (time < 0.1f ? 1.15f : 1f);
            float visual = popScale * k;
            transform.localScale = new Vector3(visual, visual, baseScale.z);
            transform.localRotation = baseRotation; // 애니메이션의 회전(720도)은 쓰지 않는다
            if (circle != null) circle.radius = hitRadius / visual;
            if (spriteRenderer != null)
            {
                float left = popDuration - time;
                float step = left > 0.3f ? 1f : (left > 0.2f ? 0.66f : (left > 0.1f ? 0.33f : 0f));
                spriteRenderer.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * step * popOpacity);
            }
            if (time >= popDuration) Finish();
            return;
        }
        if (mode == Mode.Wobble)
        {
            float s = Mathf.Sin(time * frequency) * amount;
            transform.localScale = new Vector3(baseScale.x * (1 + s), baseScale.y * (1 - s), baseScale.z);
            return;
        }

        // Pop: 0.25초 동안 0 → popScale×1.1로 커지고, 그 뒤 출렁임이 잦아든다. 마지막 30%는 흐려진다.
        float grow = time < 0.25f ? Mathf.SmoothStep(0f, 1.1f, time / 0.25f) : Mathf.Lerp(1.1f, 1f, Mathf.Clamp01((time - 0.25f) / 0.2f));
        float t = Mathf.Max(0f, time - 0.25f);
        float squash = amount * Mathf.Exp(-4f * t) * Mathf.Sin(t * frequency);
        transform.localScale = new Vector3(popScale * grow * (1 + squash), popScale * grow * (1 - squash), baseScale.z);
        if (spriteRenderer != null)
        {
            float fade = Mathf.Clamp01((popDuration - time) / (popDuration * 0.3f));
            spriteRenderer.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * fade * popOpacity);
        }
        if (time >= popDuration) Finish();
    }

    private void Finish()
    {
        if (spriteRenderer != null) spriteRenderer.color = baseColor;
        if (box != null) box.size = boxSize;
        var att = GetComponent<AttThrowObject>();
        if (att != null) att.DestorySelf();
        else gameObject.SetActive(false);
    }
}
