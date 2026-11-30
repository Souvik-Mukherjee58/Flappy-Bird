using UnityEngine;

// Places the player can fly through. Each has its own sky, ground and two scrolling background layers.
public static class ThemeCatalog
{
    public enum Layer { None, Hills, Mountains, Pines, Dunes, Cacti, CityFar, CityNear, Sea, Waves, CandyHills }
    public enum GroundStyle { Grass, Sand, Road, Candy }

    public class Theme
    {
        public string Name;
        public int Price;
        public Color Day, Night, CloudTint = Color.white;
        public Layer Far, Near;
        public Color FarColour, NearColour, Accent = Color.white;
        public GroundStyle Ground;
        // Ground colours: edge line, top band, top band stripes, shadow under the top band, base, base speckles.
        public Color Outline, Top, TopLight, TopShadow, Base, BaseDark;
    }

    static Color H(int rgb) => SpriteFactory.Hex(rgb);

    public static readonly Theme[] All =
    {
        new Theme
        {
            Name = "Classic", Price = 0, Day = H(0x87CEEB), Night = H(0x1B2A4A),
            Far = Layer.None, Near = Layer.None, Ground = GroundStyle.Grass,
            Outline = H(0x1F4A35), Top = H(0x7BC950), TopLight = H(0x9BDB6A), TopShadow = H(0x4E9A3A), Base = H(0xE3C98A), BaseDark = H(0xCFB06C),
        },
        new Theme
        {
            Name = "Forest", Price = 40, Day = H(0xA9DCC8), Night = H(0x132A26), CloudTint = new Color(0.95f, 1f, 0.96f),
            Far = Layer.Pines, Near = Layer.Pines, FarColour = H(0x9BCDB2), NearColour = H(0x5E9E78), Ground = GroundStyle.Grass,
            Outline = H(0x1F3A2A), Top = H(0x4C8C3A), TopLight = H(0x5FA548), TopShadow = H(0x2F5E28), Base = H(0x6B4A2E), BaseDark = H(0x57391F),
        },
        new Theme
        {
            Name = "Mountains", Price = 60, Day = H(0xA7C7E7), Night = H(0x1A2240),
            Far = Layer.Mountains, Near = Layer.Hills, FarColour = H(0x8C9DBF), NearColour = H(0x5E8C6A), Accent = Color.white, Ground = GroundStyle.Grass,
            Outline = H(0x2E3A2E), Top = H(0x6FAE5B), TopLight = H(0x86C46F), TopShadow = H(0x4B7F3E), Base = H(0x8A8F98), BaseDark = H(0x6F737B),
        },
        new Theme
        {
            Name = "Desert", Price = 80, Day = H(0xF7D79A), Night = H(0x2B2440), CloudTint = new Color(1f, 0.97f, 0.9f),
            Far = Layer.Dunes, Near = Layer.Cacti, FarColour = H(0xE8B96A), NearColour = H(0xD49A4E), Accent = H(0x6E9E4A), Ground = GroundStyle.Sand,
            Outline = H(0x9C6B30), Top = H(0xF0CF8A), TopLight = H(0xF7DDA4), TopShadow = H(0xD6AE62), Base = H(0xE5BE74), BaseDark = H(0xCFA45C),
        },
        new Theme
        {
            Name = "Ocean", Price = 100, Day = H(0x8FD8F5), Night = H(0x10284A),
            Far = Layer.Sea, Near = Layer.Waves, FarColour = H(0x3FA7D6), NearColour = H(0x69C3E8), Accent = Color.white, Ground = GroundStyle.Sand,
            Outline = H(0xC79A55), Top = H(0xF5E2B0), TopLight = H(0xFBEFCB), TopShadow = H(0xE3C88A), Base = H(0xEFD59B), BaseDark = H(0xDFC07F),
        },
        new Theme
        {
            Name = "City", Price = 120, Day = H(0xA9C4EB), Night = H(0x161B33), CloudTint = new Color(0.92f, 0.92f, 0.95f),
            Far = Layer.CityFar, Near = Layer.CityNear, FarColour = H(0x8FA3BF), NearColour = H(0x5B6B84), Accent = H(0xF7E3A1), Ground = GroundStyle.Road,
            Outline = H(0x2B2B33), Top = H(0x9A9EA8), TopLight = H(0xB0B4BD), TopShadow = H(0x5A5D66), Base = H(0x3B3E46), BaseDark = H(0xF2D05A),
        },
        new Theme
        {
            Name = "Candy", Price = 150, Day = H(0xFFD1E8), Night = H(0x3A1F4F), CloudTint = new Color(1f, 0.9f, 0.97f),
            Far = Layer.CandyHills, Near = Layer.CandyHills, FarColour = H(0xF7A8D0), NearColour = H(0xE57FB8), Accent = Color.white, Ground = GroundStyle.Candy,
            Outline = H(0x8E3B6E), Top = H(0xFFFFFF), TopLight = H(0xFF6FA8), TopShadow = H(0xE05592), Base = H(0xFFC2DD), BaseDark = H(0x7FD4F0),
        },
    };

    static string[] names;
    static string[] Names => names ??= System.Array.ConvertAll(All, t => t.Name);

    public static int Selected
    {
        get => Unlocks.SelectedIndex(Unlocks.Places, Names);
        set => Unlocks.SetSelected(Unlocks.Places, All[value].Name);
    }

    public static Theme Current => All[Selected];
    public static bool IsOwned(int i) => Unlocks.IsOwned(Unlocks.Places, All[i].Name, All[i].Price);
    public static void SetOwned(int i) => Unlocks.SetOwned(Unlocks.Places, All[i].Name);

    // ---------- background layer drawing ----------

    // Draws a layer into a w x h texture that tiles seamlessly left-to-right. near = the closer, darker layer.
    public static Texture2D DrawLayer(Theme theme, bool near, int w, int h)
    {
        Layer layer = near ? theme.Near : theme.Far;
        Color32 body = near ? theme.NearColour : theme.FarColour;
        Color32 accent = theme.Accent;
        var px = new Color32[w * h];
        var rng = new System.Random(theme.Name.GetHashCode() ^ (near ? 7919 : 104729));
        float s = h / 256f;  // shapes are designed for a 512 x 256 texture

        switch (layer)
        {
            case Layer.Hills:
                FillHeights(px, w, h, x => 70 * s + 30 * s * Wave(x, w, 1, 0.3f) + 14 * s * Wave(x, w, 3, 1.7f), body);
                break;

            case Layer.Mountains:
            {
                int peaks = 4;
                float[] cx = new float[peaks], ph = new float[peaks];
                for (int i = 0; i < peaks; i++) { cx[i] = (i + (float)rng.NextDouble() * 0.6f) * w / peaks; ph[i] = (150 + (float)rng.NextDouble() * 90) * s; }
                float Height(int x)
                {
                    float best = 30 * s;
                    for (int i = 0; i < peaks; i++) best = Mathf.Max(best, ph[i] - WrapDist(x, cx[i], w) * 1.1f * s);
                    return best;
                }
                FillHeights(px, w, h, Height, body);
                // Snow caps: the top 22% of each tall peak.
                for (int x = 0; x < w; x++)
                {
                    float top = Height(x);
                    if (top < 120 * s) continue;
                    for (int y = (int)(top * 0.78f + 26 * s); y < top && y < h; y++) px[y * w + x] = accent;
                }
                break;
            }

            case Layer.Pines:
            {
                FillHeights(px, w, h, x => (near ? 30 : 50) * s + 8 * s * Wave(x, w, 2, 0.5f), body);
                int count = near ? 9 : 14;
                for (int i = 0; i < count; i++)
                {
                    float cx = (i + (float)rng.NextDouble() * 0.7f) * w / count;
                    float treeH = (near ? 75 + rng.Next(45) : 95 + rng.Next(45)) * s;
                    float baseY = (near ? 25 : 45) * s;
                    float halfW = treeH * 0.28f;
                    Triangle(px, w, h, cx, baseY, halfW, treeH, body);
                    Triangle(px, w, h, cx, baseY + treeH * 0.35f, halfW * 0.8f, treeH * 0.65f, body);  // second tier
                }
                break;
            }

            case Layer.Dunes:
                FillHeights(px, w, h, x => 60 * s + 25 * s * Wave(x, w, 2, 0.8f) + 10 * s * Wave(x, w, 5, 2.1f), body);
                break;

            case Layer.Cacti:
            {
                FillHeights(px, w, h, x => 30 * s + 10 * s * Wave(x, w, 3, 0.2f), body);
                int count = 4;
                for (int i = 0; i < count; i++)
                {
                    float cx = (i + 0.2f + (float)rng.NextDouble() * 0.6f) * w / count;
                    float tall = (70 + rng.Next(50)) * s, thick = 9 * s;
                    Rect(px, w, h, cx - thick, 25 * s, cx + thick, 25 * s + tall, accent);                       // trunk
                    Rect(px, w, h, cx - thick * 3.2f, 25 * s + tall * 0.45f, cx - thick * 1.2f, 25 * s + tall * 0.75f, accent);  // left arm
                    Rect(px, w, h, cx - thick * 3.2f, 25 * s + tall * 0.45f, cx, 25 * s + tall * 0.45f + thick * 1.4f, accent);
                    Rect(px, w, h, cx + thick * 1.2f, 25 * s + tall * 0.3f, cx + thick * 3.2f, 25 * s + tall * 0.6f, accent);    // right arm
                    Rect(px, w, h, cx, 25 * s + tall * 0.3f, cx + thick * 3.2f, 25 * s + tall * 0.3f + thick * 1.4f, accent);
                }
                break;
            }

            case Layer.CityFar:
            case Layer.CityNear:
            {
                bool windows = layer == Layer.CityNear;
                int x = 0;
                while (x < w)
                {
                    int bw = (int)((near ? 40 + rng.Next(40) : 30 + rng.Next(30)) * s);
                    if (w - (x + bw) < 25 * s) bw = w - x;  // last building closes the loop exactly
                    float bh = (near ? 70 + rng.Next(110) : 110 + rng.Next(110)) * s;
                    Rect(px, w, h, x, 0, x + bw - 2 * s, bh, body);
                    if (windows)
                        for (float wy = 20 * s; wy < bh - 12 * s; wy += 16 * s)
                            for (float wx = x + 7 * s; wx < x + bw - 12 * s; wx += 13 * s)
                                if (rng.NextDouble() < 0.55) Rect(px, w, h, wx, wy, wx + 6 * s, wy + 8 * s, accent);
                    x += bw;
                }
                break;
            }

            case Layer.Sea:
                FillHeights(px, w, h, x => 85 * s + 3 * s * Wave(x, w, 6, 0f), body);
                break;

            case Layer.Waves:
            {
                float Height(int x) => 34 * s + 8 * s * Wave(x, w, 8, 0f);
                FillHeights(px, w, h, Height, body);
                for (int x = 0; x < w; x++)  // white foam along the crest
                {
                    int top = (int)Height(x);
                    for (int y = Mathf.Max(0, top - (int)(4 * s)); y < top && y < h; y++) px[y * w + x] = accent;
                }
                break;
            }

            case Layer.CandyHills:
            {
                float Height(int x) => (near ? 55 : 85) * s + (near ? 22 : 30) * s * Wave(x, w, near ? 3 : 2, near ? 1.1f : 0.4f);
                FillHeights(px, w, h, Height, body);
                for (int i = 0; i < 40; i++)  // polka dots
                {
                    int dx = rng.Next(w);
                    float top = Height(dx);
                    float dy = (float)rng.NextDouble() * (top - 14 * s);
                    if (dy > 6 * s) Disc(px, w, h, dx, dy, 5 * s, accent);
                }
                break;
            }
        }

        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;
        tex.SetPixels32(px);
        tex.Apply();
        return tex;
    }

    // A sine wave that repeats exactly across the texture width (cycles must be a whole number).
    static float Wave(int x, int w, int cycles, float phase) => Mathf.Sin(2f * Mathf.PI * cycles * x / w + phase);

    static float WrapDist(float x, float centre, int w)
    {
        float d = Mathf.Abs(x - centre);
        return Mathf.Min(d, w - d);
    }

    static void FillHeights(Color32[] px, int w, int h, System.Func<int, float> height, Color32 c)
    {
        for (int x = 0; x < w; x++)
        {
            int top = Mathf.Clamp(Mathf.RoundToInt(height(x)), 0, h);
            for (int y = 0; y < top; y++) px[y * w + x] = c;
        }
    }

    static void Triangle(Color32[] px, int w, int h, float cx, float baseY, float halfW, float height, Color32 c)
    {
        for (int y = Mathf.Max(0, (int)baseY); y < Mathf.Min(h, (int)(baseY + height)); y++)
        {
            float half = halfW * (1f - (y - baseY) / height);
            for (int x = (int)(cx - half); x <= (int)(cx + half); x++)
                px[y * w + Mod(x, w)] = c;
        }
    }

    static void Rect(Color32[] px, int w, int h, float x0, float y0, float x1, float y1, Color32 c)
    {
        for (int y = Mathf.Max(0, (int)y0); y < Mathf.Min(h, (int)y1); y++)
            for (int x = (int)x0; x < (int)x1; x++)
                px[y * w + Mod(x, w)] = c;
    }

    static void Disc(Color32[] px, int w, int h, float cx, float cy, float r, Color32 c)
    {
        for (int y = Mathf.Max(0, (int)(cy - r)); y <= Mathf.Min(h - 1, (int)(cy + r)); y++)
            for (int x = (int)(cx - r); x <= (int)(cx + r); x++)
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r) px[y * w + Mod(x, w)] = c;
    }

    static int Mod(int x, int m) => ((x % m) + m) % m;
}

// Builds the selected place's background layers and scrolls them slower than the ground (parallax). Added by LogicScript.
public class ThemeScript : MonoBehaviour
{
    const int TexWidth = 512, TexHeight = 256, PixelsPerUnit = 16;

    public static ThemeScript Instance { get; private set; }

    public float farSpeed = 0.2f;   // fraction of the ground's speed
    public float nearSpeed = 0.45f;

    SpriteRenderer far, near;
    Camera cam;
    float tileWidth;

    void Awake() { Instance = this; }
    void OnDestroy() { if (Instance == this) Instance = null; }

    void Start()
    {
        cam = Camera.main;
        tileWidth = TexWidth / (float)PixelsPerUnit;
        ApplyTheme();
    }

    // Rebuilds everything for the currently selected place. Called again when the player picks a new one.
    public void ApplyTheme()
    {
        DestroyLayer(far);
        DestroyLayer(near);

        ThemeCatalog.Theme theme = ThemeCatalog.Current;
        far = MakeLayer(theme, false, -9);
        near = MakeLayer(theme, true, -8);

        if (GroundScript.Instance != null) GroundScript.Instance.RebuildSprite();
    }

    // Textures and sprites made at runtime are not freed with their GameObject, so release them explicitly.
    static void DestroyLayer(SpriteRenderer sr)
    {
        if (sr == null) return;
        Sprite sprite = sr.sprite;
        if (sprite != null)
        {
            Destroy(sprite.texture);
            Destroy(sprite);
        }
        Destroy(sr.gameObject);
    }

    SpriteRenderer MakeLayer(ThemeCatalog.Theme theme, bool isNear, int order)
    {
        if ((isNear ? theme.Near : theme.Far) == ThemeCatalog.Layer.None) return null;

        Texture2D tex = ThemeCatalog.DrawLayer(theme, isNear, TexWidth, TexHeight);
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, TexWidth, TexHeight), new Vector2(0.5f, 0f), PixelsPerUnit, 0, SpriteMeshType.FullRect);

        var go = new GameObject(isNear ? "Background Near" : "Background Far");
        go.transform.SetParent(transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.sortingOrder = order;  // behind pipes (0), in front of clouds (-10)
        return sr;
    }

    void Update()
    {
        if (cam == null) return;
        float scroll = GroundScript.Instance != null ? GroundScript.Instance.Scroll : 0f;
        float bottom = (float.IsInfinity(GroundScript.TopY) ? cam.transform.position.y - cam.orthographicSize : GroundScript.TopY) - 0.5f;
        float width = cam.orthographicSize * cam.aspect * 2f + tileWidth * 2f;
        Color tint = Color.Lerp(Color.white, new Color(0.42f, 0.47f, 0.62f), DayNightScript.Night);

        Place(far, scroll * farSpeed, bottom, width, tint);
        Place(near, scroll * nearSpeed, bottom, width, tint);
    }

    void Place(SpriteRenderer sr, float scroll, float bottom, float width, Color tint)
    {
        if (sr == null) return;
        Vector3 camPos = cam.transform.position - EffectsScript.ShakeOffset;
        sr.size = new Vector2(width, TexHeight / (float)PixelsPerUnit);
        sr.transform.position = new Vector3(camPos.x - Mathf.Repeat(scroll, tileWidth), bottom, 3f);
        sr.color = tint;
    }
}
