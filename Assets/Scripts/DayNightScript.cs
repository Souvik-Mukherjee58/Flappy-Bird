using UnityEngine;

// Shifts the sky from day to sunset to night and back as the score rises. Added by LogicScript.
public class DayNightScript : MonoBehaviour
{
    [Tooltip("Score at which the cycle repeats.")]
    public int cycleLength = 40;
    [Tooltip("How fast the sky catches up with the score, in score points per second.")]
    public float blendSpeed = 1.5f;
    public int starCount = 45;

    static readonly Color Sunset = SpriteFactory.Hex(0xF4A26B);
    static readonly Color Dawn = SpriteFactory.Hex(0xF7B7A3);

    // (score, sky colour, how dark it is 0..1). Day and night colours come from the selected place.
    static (float score, Color sky, float night)[] Keys(ThemeCatalog.Theme theme) => new[]
    {
        (0f,  theme.Day, 0f),
        (10f, theme.Day, 0f),
        (15f, Sunset, 0.35f),
        (20f, theme.Night, 1f),
        (30f, theme.Night, 1f),
        (35f, Dawn, 0.35f),
        (40f, theme.Day, 0f),
    };

    static readonly Color DayText = SpriteFactory.Hex(0x1F4A35);
    static readonly Color NightCloud = new Color(0.55f, 0.6f, 0.75f);

    public static float Night { get; private set; }

    LogicScript logic;
    Camera cam;
    SpriteRenderer[] stars;
    float phase;

    void Start()
    {
        logic = GetComponent<LogicScript>();
        cam = Camera.main;
        CreateStars();
        Apply(0f);
    }

    void CreateStars()
    {
        if (cam == null) return;
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        Vector3 c = cam.transform.position;

        var parent = new GameObject("Stars").transform;
        stars = new SpriteRenderer[starCount];
        for (int i = 0; i < starCount; i++)
        {
            var go = new GameObject("Star");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(c.x + Random.Range(-halfWidth, halfWidth), c.y + Random.Range(-halfHeight * 0.6f, halfHeight), 2f);
            go.transform.localScale = Vector3.one * Random.Range(0.6f, 1.4f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Star();
            sr.sortingOrder = -20;
            stars[i] = sr;
        }
    }

    void Update()
    {
        float target = logic != null ? Mathf.Repeat(logic.playerScore, cycleLength) : 0f;
        float ahead = Mathf.Repeat(target - phase, cycleLength);  // the score only goes up, so always move forward
        if (ahead > 0.001f)
            phase = Mathf.Repeat(phase + Mathf.Min(ahead, blendSpeed * Time.deltaTime), cycleLength);
        Apply(phase);
    }

    // Keys only change when the player picks another place, so build them once per place, not every frame.
    ThemeCatalog.Theme keysTheme;
    (float score, Color sky, float night)[] cachedKeys;

    void Apply(float score)
    {
        ThemeCatalog.Theme theme = ThemeCatalog.Current;
        if (cachedKeys == null || keysTheme != theme)
        {
            cachedKeys = Keys(theme);
            keysTheme = theme;
        }
        var keys = cachedKeys;
        float cycle = keys[keys.Length - 1].score;
        score = score * cycle / Mathf.Max(1, cycleLength);  // stretch the keys over cycleLength

        Color sky = keys[0].sky;
        float night = 0f;
        for (int i = 0; i < keys.Length - 1; i++)
        {
            if (score >= keys[i].score && score <= keys[i + 1].score)
            {
                float t = Mathf.InverseLerp(keys[i].score, keys[i + 1].score, score);
                sky = Color.Lerp(keys[i].sky, keys[i + 1].sky, t);
                night = Mathf.Lerp(keys[i].night, keys[i + 1].night, t);
                break;
            }
        }
        Night = night;

        if (cam != null) cam.backgroundColor = sky;
        CloudScript.Tint = Color.Lerp(theme.CloudTint, NightCloud, night);

        if (stars != null)
        {
            Color starColour = new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, (night - 0.4f) / 0.6f));
            foreach (var s in stars) s.color = starColour;
        }

        if (logic != null && logic.UI != null)
            logic.UI.SetTextTint(Color.Lerp(DayText, Color.white, Mathf.SmoothStep(0f, 1f, (night - 0.3f) / 0.4f)));
    }
}
