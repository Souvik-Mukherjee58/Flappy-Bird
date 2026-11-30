using UnityEngine;

// A scrolling strip along the bottom of the screen, styled by the selected place. The bird dies if it touches it.
// The texture is drawn in code, so no image file is needed.
public class GroundScript : MonoBehaviour
{
    const int PixelsPerUnit = 16;
    const int TileWidthPx = 32;

    public static GroundScript Instance { get; private set; }
    public static float TopY { get; private set; } = float.NegativeInfinity;

    public float height = 2.5f;
    public float baseSpeed = 6f;   // matched to the pipes' speed in Start
    public int sortingOrder = 5;   // in front of pipes and clouds

    // How far the world has scrolled so far, and how fast it is scrolling now (used by the background and trails).
    public float Scroll { get; private set; }
    public float CurrentSpeed { get; private set; }

    SpriteRenderer tiles;
    BoxCollider2D box;
    Camera cam;
    LogicScript logic;
    float tileWidth;

    void Awake() { Instance = this; }

    void Start()
    {
        cam = Camera.main;
        logic = LogicScript.Find();
        if (cam == null) return;

        var spawner = FindObjectOfType<PipeSpawnScript>();
        if (spawner != null && spawner.pipe != null && spawner.pipe.TryGetComponent(out PipeMoveScript move))
            baseSpeed = move.moveSpeed;

        tileWidth = TileWidthPx / (float)PixelsPerUnit;

        var tileObject = new GameObject("Ground Tiles");
        tileObject.transform.SetParent(transform, false);
        tiles = tileObject.AddComponent<SpriteRenderer>();
        tiles.drawMode = SpriteDrawMode.Tiled;
        tiles.sortingOrder = sortingOrder;
        RebuildSprite();

        box = gameObject.AddComponent<BoxCollider2D>();
        Layout();
    }

    public void RebuildSprite()
    {
        if (tiles == null) return;
        Sprite old = tiles.sprite;
        tiles.sprite = MakeSprite(ThemeCatalog.Current, Mathf.RoundToInt(height * PixelsPerUnit));

        // The previous texture and sprite were made at runtime, so Unity won't free them on its own.
        if (old != null)
        {
            Destroy(old.texture);
            Destroy(old);
        }
    }

    void Layout()
    {
        Vector3 camPos = cam.transform.position - EffectsScript.ShakeOffset;  // ignore screen shake
        float halfWidth = cam.orthographicSize * cam.aspect;
        float bottom = camPos.y - cam.orthographicSize;
        TopY = bottom + height;

        transform.position = new Vector3(camPos.x, TopY, 0f);
        tiles.size = new Vector2(halfWidth * 2f + tileWidth * 2f, height);
        box.size = new Vector2(halfWidth * 2f + tileWidth * 2f, height);
        box.offset = new Vector2(0f, -height / 2f);
    }

    void Update()
    {
        if (tiles == null) return;
        Layout();  // cheap, and keeps the ground right if the window is resized

        bool moving = logic == null || !logic.IsGameOver;
        float multiplier = logic != null && logic.HasStarted ? logic.SpeedMultiplier : 1f;
        CurrentSpeed = moving ? baseSpeed * multiplier : 0f;
        Scroll += CurrentSpeed * Time.deltaTime;

        tiles.transform.localPosition = new Vector3(-Mathf.Repeat(Scroll, tileWidth), 0f, 0f);
        tiles.color = Color.Lerp(Color.white, new Color(0.6f, 0.65f, 0.8f), DayNightScript.Night);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        TopY = float.NegativeInfinity;
    }

    static Sprite MakeSprite(ThemeCatalog.Theme theme, int heightPx)
    {
        var tex = new Texture2D(TileWidthPx, heightPx, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Repeat;
        int roadMiddle = 11 + (heightPx - 11) / 2;

        for (int y = 0; y < heightPx; y++)
        {
            int fromTop = heightPx - 1 - y;
            for (int x = 0; x < TileWidthPx; x++)
            {
                Color c;
                bool speckle = (x * 7 + fromTop * 13) % 23 == 0;

                if (fromTop < 2) c = theme.Outline;
                else if (fromTop < 9)
                {
                    switch (theme.Ground)
                    {
                        case ThemeCatalog.GroundStyle.Sand:  // little ripples
                            c = (x + 3 * (fromTop % 3)) % 8 < 2 ? theme.TopLight : theme.Top;
                            break;
                        case ThemeCatalog.GroundStyle.Road:  // pavement slabs
                            c = x % 16 == 0 ? theme.TopShadow : ((x / 16) % 2 == 0 ? theme.Top : theme.TopLight);
                            break;
                        default:                              // grass or candy: diagonal stripes show the scroll
                            c = ((x + fromTop) / 4) % 2 == 0 ? theme.TopLight : theme.Top;
                            break;
                    }
                }
                else if (fromTop < 11) c = theme.TopShadow;
                else if (theme.Ground == ThemeCatalog.GroundStyle.Road)
                    c = Mathf.Abs(fromTop - roadMiddle) <= 1 && x < 16 ? theme.BaseDark : theme.Base;  // lane dashes
                else if (theme.Ground == ThemeCatalog.GroundStyle.Candy && speckle)
                    c = (x + fromTop) % 2 == 0 ? theme.BaseDark : theme.TopLight;  // sprinkles
                else
                    c = speckle ? theme.BaseDark : theme.Base;

                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, TileWidthPx, heightPx), new Vector2(0.5f, 1f),
            PixelsPerUnit, 0, SpriteMeshType.FullRect);
    }
}
