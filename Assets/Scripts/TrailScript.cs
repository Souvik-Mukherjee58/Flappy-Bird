using UnityEngine;

// The bought trail behind the bird: small particles that drift left with the world and fade out. Added by BirdScript.
public static class TrailCatalog
{
    public enum Style { None, Smoke, Sparkle, Bubbles, Leaves, Hearts, Fire, Rainbow }

    public readonly struct Trail
    {
        public readonly string Name;
        public readonly int Price;
        public readonly Style Style;
        public Trail(string name, int price, Style style) { Name = name; Price = price; Style = style; }
    }

    public static readonly Trail[] All =
    {
        new Trail("None", 0, Style.None),
        new Trail("Smoke", 30, Style.Smoke),
        new Trail("Sparkle", 40, Style.Sparkle),
        new Trail("Bubbles", 40, Style.Bubbles),
        new Trail("Leaves", 50, Style.Leaves),
        new Trail("Hearts", 60, Style.Hearts),
        new Trail("Fire", 70, Style.Fire),
        new Trail("Rainbow", 120, Style.Rainbow),
    };

    static string[] names;
    static string[] Names => names ??= System.Array.ConvertAll(All, t => t.Name);

    public static int Selected
    {
        get => Unlocks.SelectedIndex(Unlocks.Trails, Names);
        set => Unlocks.SetSelected(Unlocks.Trails, All[value].Name);
    }

    public static bool IsOwned(int i) => Unlocks.IsOwned(Unlocks.Trails, All[i].Name, All[i].Price);
    public static void SetOwned(int i) => Unlocks.SetOwned(Unlocks.Trails, All[i].Name);

    // Used for shop previews.
    public static Sprite Icon(Style style)
    {
        switch (style)
        {
            case Style.Sparkle: return SpriteFactory.StarShape();
            case Style.Bubbles: return SpriteFactory.RingShape();
            case Style.Leaves: return SpriteFactory.LeafShape();
            case Style.Hearts: return SpriteFactory.HeartShape();
            case Style.None: return null;
            default: return SpriteFactory.SoftDisc();
        }
    }

    public static Color IconColor(Style style)
    {
        switch (style)
        {
            case Style.Smoke: return new Color(0.6f, 0.6f, 0.65f);
            case Style.Sparkle: return SpriteFactory.Hex(0xFFD23F);
            case Style.Bubbles: return SpriteFactory.Hex(0x4FC3F7);
            case Style.Leaves: return SpriteFactory.Hex(0x5FA548);
            case Style.Hearts: return SpriteFactory.Hex(0xFF5C8A);
            case Style.Fire: return SpriteFactory.Hex(0xFF7A1A);
            case Style.Rainbow: return SpriteFactory.Hex(0xB05CFF);
            default: return Color.white;
        }
    }
}

public class TrailScript : MonoBehaviour
{
    const int PoolSize = 60;

    [Tooltip("Where particles appear, relative to the bird's centre.")]
    public Vector2 emitOffset = new Vector2(-1.6f, -0.45f);

    struct Particle
    {
        public float life, maxLife, size0, size1, spin;
        public Vector2 drift;
        public Color colour;
    }

    TrailCatalog.Style style;
    SpriteRenderer[] renderers;
    Particle[] particles;
    int next;
    float emitTimer;
    BirdScript bird;
    LogicScript logic;

    void Start()
    {
        bird = GetComponent<BirdScript>();
        logic = LogicScript.Find();

        var root = new GameObject("Trail").transform;  // not a child, so particles stay where they were dropped
        renderers = new SpriteRenderer[PoolSize];
        particles = new Particle[PoolSize];
        for (int i = 0; i < PoolSize; i++)
        {
            var go = new GameObject("Particle");
            go.transform.SetParent(root, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = -1;  // just behind the bird
            sr.enabled = false;
            renderers[i] = sr;
        }
        SetStyle(TrailCatalog.All[TrailCatalog.Selected].Style);
    }

    public void SetStyle(TrailCatalog.Style newStyle)
    {
        style = newStyle;
        Sprite sprite = TrailCatalog.Icon(style);
        if (renderers == null) return;
        foreach (var sr in renderers) { sr.sprite = sprite; sr.enabled = false; }
        for (int i = 0; i < PoolSize; i++) particles[i].life = 0f;
    }

    void Update()
    {
        if (renderers == null) return;
        float dt = Time.deltaTime;
        float worldSpeed = GroundScript.Instance != null ? GroundScript.Instance.CurrentSpeed : 0f;

        bool emitting = style != TrailCatalog.Style.None && bird != null && bird.birdIsAlive;
        if (emitting)
        {
            emitTimer -= dt;
            float interval = style == TrailCatalog.Style.Rainbow ? 0.018f : 0.04f;
            while (emitTimer <= 0f)
            {
                emitTimer += interval;
                Emit();
            }
        }

        for (int i = 0; i < PoolSize; i++)
        {
            if (particles[i].life <= 0f) continue;
            ref Particle p = ref particles[i];
            p.life -= dt;
            SpriteRenderer sr = renderers[i];
            if (p.life <= 0f) { sr.enabled = false; continue; }

            float k = 1f - p.life / p.maxLife;  // 0 at birth, 1 at death
            Transform t = sr.transform;
            t.position += (Vector3)((Vector2.left * worldSpeed + p.drift) * dt);
            t.localScale = Vector3.one * Mathf.Lerp(p.size0, p.size1, k);
            if (p.spin != 0f) t.Rotate(0f, 0f, p.spin * dt);
            sr.color = ColourAt(p, k);
        }
    }

    void Emit()
    {
        int i = next;
        next = (next + 1) % PoolSize;

        Vector2 jitter = Random.insideUnitCircle * 0.25f;
        Particle p = new Particle { maxLife = 0.6f, size0 = 0.7f, size1 = 0.2f };
        switch (style)
        {
            case TrailCatalog.Style.Smoke:
                p.maxLife = 0.7f; p.size0 = 0.5f; p.size1 = 1.5f; p.drift = new Vector2(0f, 0.6f);
                p.colour = new Color(0.85f, 0.85f, 0.88f, 0.6f);
                break;
            case TrailCatalog.Style.Sparkle:
                p.maxLife = 0.5f; p.size0 = 0.6f; p.size1 = 0f; p.spin = 220f;
                p.colour = Random.value < 0.5f ? Color.white : SpriteFactory.Hex(0xFFE066);
                jitter *= 2.5f;
                break;
            case TrailCatalog.Style.Bubbles:
                p.maxLife = 0.8f; p.size0 = 0.3f; p.size1 = 0.8f; p.drift = new Vector2(0f, 1.5f);
                p.colour = new Color(0.75f, 0.92f, 1f, 0.85f);
                break;
            case TrailCatalog.Style.Leaves:
                p.maxLife = 0.9f; p.size0 = 0.6f; p.size1 = 0.4f; p.drift = new Vector2(0f, -1.8f); p.spin = Random.Range(-200f, 200f);
                p.colour = Color.Lerp(SpriteFactory.Hex(0x5FA548), SpriteFactory.Hex(0xB5D64C), Random.value);
                break;
            case TrailCatalog.Style.Hearts:
                p.maxLife = 0.7f; p.size0 = 0.6f; p.size1 = 0.25f; p.drift = new Vector2(0f, 1.2f);
                p.colour = Random.value < 0.5f ? SpriteFactory.Hex(0xFF5C8A) : SpriteFactory.Hex(0xFF9EBB);
                break;
            case TrailCatalog.Style.Fire:
                p.maxLife = 0.4f; p.size0 = 1f; p.size1 = 0.15f; p.drift = new Vector2(0f, 1f);
                p.colour = Color.white;  // ColourAt fades yellow -> orange -> red
                break;
            case TrailCatalog.Style.Rainbow:
                p.maxLife = 0.5f; p.size0 = 0.85f; p.size1 = 0.6f;
                p.colour = Color.HSVToRGB(Mathf.Repeat(Time.time * 0.6f, 1f), 0.75f, 1f);
                jitter *= 0.2f;
                break;
        }
        p.life = p.maxLife;
        particles[i] = p;

        SpriteRenderer sr = renderers[i];
        sr.transform.position = transform.position + (Vector3)(emitOffset + jitter);
        sr.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        if (style == TrailCatalog.Style.Hearts) sr.transform.rotation = Quaternion.identity;
        sr.enabled = true;
    }

    Color ColourAt(Particle p, float k)
    {
        if (style == TrailCatalog.Style.Fire)
        {
            Color c = k < 0.5f
                ? Color.Lerp(SpriteFactory.Hex(0xFFE066), SpriteFactory.Hex(0xFF8A1A), k * 2f)
                : Color.Lerp(SpriteFactory.Hex(0xFF8A1A), SpriteFactory.Hex(0xD9301A), (k - 0.5f) * 2f);
            c.a = 1f - k;
            return c;
        }
        Color result = p.colour;
        result.a = p.colour.a * (1f - k);
        return result;
    }
}
