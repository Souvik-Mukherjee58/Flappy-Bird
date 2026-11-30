using System.Collections.Generic;
using UnityEngine;

// Draws simple round sprites in code (coins, power-ups, medals, stars, the shield bubble).
public static class SpriteFactory
{
    public static Font Font;  // set by GameUI, used for power-up letters

    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static Sprite Coin() => Disc("coin", 64, 1.6f,
        (1f, Hex(0xC9821A)), (0.84f, Hex(0xFFD23F)), (0.62f, Hex(0xF5B82E)), (0.5f, Hex(0xFFD23F)));

    public static Sprite PowerUp(CollectibleScript.Kind kind) => Disc("pu" + kind, 96, 2.2f,
        (1f, Color.white), (0.84f, PowerUpColor(kind)));

    public static Sprite Medal(int medal) => Disc("medal" + medal, 128, 1f,
        (1f, MedalRim(medal)), (0.8f, MedalColor(medal)), (0.5f, Color.Lerp(MedalColor(medal), Color.white, 0.35f)));

    public static Sprite ShieldBubble() => Disc("bubble", 128, 5.4f,
        (1f, new Color(0.55f, 0.9f, 1f, 0.9f)), (0.9f, new Color(0.55f, 0.9f, 1f, 0.22f)));

    public static Sprite Star() => Disc("star", 16, 0.3f, (1f, Color.white));

    // ---------- trail particle shapes (white, tinted by the SpriteRenderer) ----------

    public static Sprite SoftDisc() => Shape("soft", 48, 1f, (x, y) =>
    {
        float r = Mathf.Sqrt(x * x + y * y);
        return Mathf.Pow(Mathf.Clamp01(1f - r), 1.5f);
    });

    public static Sprite RingShape() => Shape("ring", 48, 1f, (x, y) =>
    {
        float r = Mathf.Sqrt(x * x + y * y);
        return r <= 1f && r >= 0.72f ? 1f : 0f;
    });

    public static Sprite HeartShape() => Shape("heart", 48, 1f, (x, y) =>
    {
        float hx = x * 1.25f, hy = y * 1.25f + 0.25f;
        float a = hx * hx + hy * hy - 1f;
        return a * a * a - hx * hx * hy * hy * hy <= 0f ? 1f : 0f;
    });

    public static Sprite LeafShape() => Shape("leaf", 48, 1f, (x, y) =>
        (x * x) / 1f + (y * y) / 0.3f <= 1f ? 1f : 0f);

    public static Sprite StarShape() => Shape("star5", 48, 1f, (x, y) =>
    {
        float r = Mathf.Sqrt(x * x + y * y);
        float angle = Mathf.Repeat(Mathf.Atan2(y, x) * Mathf.Rad2Deg + 90f, 72f);
        float t = Mathf.Abs(angle - 36f) / 36f;  // 1 at a point, 0 between points
        return r <= Mathf.Lerp(0.42f, 1f, t) ? 1f : 0f;
    });

    // coverage(x, y) with x, y in -1..1 returns alpha 0..1. Sampled 2x2 per pixel for smooth edges.
    static Sprite Shape(string key, int px, float units, System.Func<float, float, float> coverage)
    {
        if (cache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

        var tex = new Texture2D(px, px, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[px * px];
        for (int y = 0; y < px; y++)
            for (int x = 0; x < px; x++)
            {
                float a = 0f;
                for (int s = 0; s < 4; s++)
                {
                    float u = (x + 0.25f + 0.5f * (s % 2)) / px * 2f - 1f;
                    float v = (y + 0.25f + 0.5f * (s / 2)) / px * 2f - 1f;
                    a += coverage(u, v);
                }
                pixels[y * px + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a / 4f) * 255));
            }
        tex.SetPixels32(pixels);
        tex.Apply();

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, px, px), new Vector2(0.5f, 0.5f), px / units);
        cache[key] = sprite;
        return sprite;
    }

    // A simple key: round bow, shaft and two teeth, with a dark outline.
    public static Sprite Key()
    {
        if (cache.TryGetValue("key", out Sprite cached) && cached != null) return cached;

        const int w = 96, h = 48;
        Color fill = Hex(0x4FC3F7), outline = Hex(0x1F4A35);
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool inside = KeyShape(x, y, 0);
                bool border = !inside && KeyShape(x, y, 3);
                tex.SetPixel(x, y, inside ? fill : border ? outline : Color.clear);
            }
        tex.Apply();

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), w / 2.6f);
        cache["key"] = sprite;
        return sprite;
    }

    // grow > 0 makes the shape fatter, used to draw the outline.
    static bool KeyShape(int x, int y, int grow)
    {
        float d = Vector2.Distance(new Vector2(x, y), new Vector2(22f, 24f));
        bool bow = d <= 15 + grow && d >= 7 - grow;
        bool shaft = x >= 35 - grow && x <= 88 + grow && y >= 20 - grow && y <= 28 + grow;
        bool tooth1 = x >= 70 - grow && x <= 76 + grow && y >= 9 - grow && y <= 20;
        bool tooth2 = x >= 82 - grow && x <= 88 + grow && y >= 11 - grow && y <= 20;
        return bow || shaft || tooth1 || tooth2;
    }

    public static Color PowerUpColor(CollectibleScript.Kind kind)
    {
        switch (kind)
        {
            case CollectibleScript.Kind.Shield: return Hex(0x2E9BD6);
            case CollectibleScript.Kind.SlowMotion: return Hex(0x8E5BD9);
            case CollectibleScript.Kind.Magnet: return Hex(0xE0483E);
            default: return Color.white;
        }
    }

    public static Color MedalColor(int medal)
    {
        switch (medal)
        {
            case 1: return Hex(0xCD7F32);  // bronze
            case 2: return Hex(0xC9CED6);  // silver
            case 3: return Hex(0xFFCC33);  // gold
            default: return Hex(0xD8F3F7); // platinum
        }
    }

    static Color MedalRim(int medal) => medal >= 4 ? Hex(0x4FA3B8) : Color.Lerp(MedalColor(medal), Color.black, 0.3f);

    // Rings go from the outside in: (radius as a fraction of the disc, colour).
    static Sprite Disc(string key, int px, float diameterUnits, params (float radius, Color color)[] rings)
    {
        if (cache.TryGetValue(key, out Sprite cached) && cached != null) return cached;

        var tex = new Texture2D(px, px, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        float half = px / 2f;

        for (int y = 0; y < px; y++)
        {
            for (int x = 0; x < px; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half)) / half;
                Color c = Color.clear;
                foreach (var ring in rings)
                    if (d <= ring.radius) c = ring.color;
                float edge = Mathf.Clamp01((rings[0].radius - d) * half);  // soften the outer edge
                c.a *= edge;
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, px, px), new Vector2(0.5f, 0.5f), px / diameterUnits);
        cache[key] = sprite;
        return sprite;
    }

    public static Color Hex(int rgb)
    {
        return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f);
    }
}
