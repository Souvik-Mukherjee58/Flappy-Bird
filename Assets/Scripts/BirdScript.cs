using UnityEngine;
using UnityEngine.EventSystems;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength = 20;
    public LogicScript logic;
    public bool birdIsAlive = true;

    [Header("Hover before start")]
    public float hoverHeight = 0.4f;
    public float hoverSpeed = 4f;

    [Header("Wing")]
    public Sprite wingUpSprite;
    public Sprite wingDownSprite;
    [Tooltip("Where the wing's centre sits, relative to the bird's centre (world units).")]
    public Vector2 wingAnchor = new Vector2(-1.9f, -0.6f);
    public float wingDownTime = 0.15f;
    public float idleFlapInterval = 0.25f;

    SpriteRenderer body;
    SpriteRenderer wing;
    PowerUpScript powerUps;
    float wingDownTimer;
    Camera cam;
    Vector3 startPosition;

    void Awake()
    {
        // Remember the original sprites so the shop can switch back to them.
        body = GetComponent<SpriteRenderer>();
        if (body != null) SkinCatalog.DefaultBody = body.sprite;
        SkinCatalog.DefaultWingUp = wingUpSprite;
        SkinCatalog.DefaultWingDown = wingDownSprite;
    }

    void Start()
    {
        if (logic == null) logic = LogicScript.Find();
        if (myRigidbody == null) myRigidbody = GetComponent<Rigidbody2D>();
        myRigidbody.freezeRotation = true;  // keep the bird upright, even when it hits a pipe
        transform.rotation = Quaternion.identity;
        myRigidbody.simulated = false;      // no gravity until the player starts
        startPosition = transform.position;
        cam = Camera.main;
        powerUps = gameObject.AddComponent<PowerUpScript>();
        gameObject.AddComponent<TrailScript>();
        CreateWing();
        ApplySkin();
    }

    void Update()
    {
        if (logic == null) return;

        bool canFlap = birdIsAlive && !logic.InMenu && !logic.IsPaused && !logic.IsGameOver;
        if (canFlap && FlapPressed())
        {
            if (!logic.HasStarted)
            {
                logic.startGame();
                myRigidbody.simulated = true;
            }
            Flap();
        }

        if (!logic.HasStarted)
        {
            // Bob gently in the middle of the screen until the first flap.
            transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * hoverSpeed) * hoverHeight;
        }
        else if (birdIsAlive && IsOffScreen())
        {
            Die();
        }

        UpdateWing();
    }

    static bool FlapPressed()
    {
        if (Input.GetKeyDown(KeyCode.Space)) return true;
        // Mouse button 0 also covers touch: Unity turns taps into mouse clicks by default.
        return Input.GetMouseButtonDown(0) && !PointerOverUI();
    }

    // True when the click or tap is on a button, so pressing Pause doesn't also flap.
    static bool PointerOverUI()
    {
        EventSystem es = EventSystem.current;
        if (es == null) return false;
        if (Input.touchCount > 0) return es.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        return es.IsPointerOverGameObject();
    }

    void Flap()
    {
        myRigidbody.velocity = Vector2.up * flapStrength;
        wingDownTimer = wingDownTime;
        SoundScript.Play(SoundScript.Sfx.Flap);
    }

    // Used when the player continues with keys: back to the middle, hovering until the next tap.
    public void Revive()
    {
        birdIsAlive = true;
        myRigidbody.velocity = Vector2.zero;
        myRigidbody.simulated = false;
        transform.position = startPosition;
        transform.rotation = Quaternion.identity;
        wingDownTimer = 0f;
    }

    // Used by the shield when the bird hits the ground.
    public void Bounce()
    {
        myRigidbody.velocity = Vector2.up * flapStrength;
        wingDownTimer = wingDownTime;
    }

    bool IsOffScreen()
    {
        if (cam == null) return false;
        float centre = cam.transform.position.y - EffectsScript.ShakeOffset.y;
        float half = cam.orthographicSize;
        float y = transform.position.y;
        return y > centre + half || y < centre - half;
    }

    void Die()
    {
        if (!birdIsAlive) return;
        birdIsAlive = false;
        logic.gameOver();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!birdIsAlive) return;
        if (powerUps != null && powerUps.TryAbsorbHit(collision)) return;
        Die();
    }

    public void ApplySkin()
    {
        int skin = SkinCatalog.Selected;
        if (body != null) body.sprite = SkinCatalog.Body(skin);
        wingUpSprite = SkinCatalog.WingUp(skin);
        wingDownSprite = SkinCatalog.WingDown(skin);
        if (wing != null)
        {
            wing.sprite = null;  // force SetWing to refresh
            SetWing(wingUpSprite);
        }
    }

    void CreateWing()
    {
        if (wingUpSprite == null || wingDownSprite == null) return;

        var go = new GameObject("Wing");
        go.transform.SetParent(transform, false);
        wing = go.AddComponent<SpriteRenderer>();

        if (body != null)
        {
            wing.sortingLayerID = body.sortingLayerID;
            wing.sortingOrder = body.sortingOrder + 1;
        }
        SetWing(wingUpSprite);
    }

    void UpdateWing()
    {
        if (wing == null) return;
        wingDownTimer -= Time.deltaTime;

        bool down;
        if (!birdIsAlive) down = false;
        else if (!logic.HasStarted) down = Mathf.Repeat(Time.time, idleFlapInterval * 2f) < idleFlapInterval;
        else down = wingDownTimer > 0f;

        SetWing(down ? wingDownSprite : wingUpSprite);
    }

    void SetWing(Sprite sprite)
    {
        if (sprite == null || wing.sprite == sprite) return;
        wing.sprite = sprite;
        // The two wing sprites have different pivots; centre each one on the same anchor.
        wing.transform.localPosition = wingAnchor - (Vector2)sprite.bounds.center;
    }
}
