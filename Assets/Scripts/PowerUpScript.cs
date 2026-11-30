using System.Collections.Generic;
using UnityEngine;

// Active power-ups on the bird: shield, slow motion and coin magnet. Added by BirdScript.
public class PowerUpScript : MonoBehaviour
{
    public float invulnerableTime = 1.2f;
    public float slowMotionDuration = 5f;
    public float magnetDuration = 6f;
    public float magnetRadius = 9f;
    public float magnetPull = 25f;

    bool hasShield;
    float invulnerableUntil = -1f;
    float slowUntil = -1f;
    float magnetUntil = -1f;

    BirdScript bird;
    Collider2D birdCollider;
    LogicScript logic;
    SpriteRenderer bubble;
    readonly List<CollectibleScript> nearby = new List<CollectibleScript>();
    readonly List<SpriteRenderer> birdRenderers = new List<SpriteRenderer>();

    public bool IsInvulnerable => Time.time < invulnerableUntil;

    void Start()
    {
        bird = GetComponent<BirdScript>();
        birdCollider = GetComponent<Collider2D>();
        logic = LogicScript.Find();

        var go = new GameObject("Shield Bubble");
        go.transform.SetParent(transform, false);
        if (birdCollider != null) go.transform.localPosition = birdCollider.offset;
        bubble = go.AddComponent<SpriteRenderer>();
        bubble.sprite = SpriteFactory.ShieldBubble();
        bubble.sortingOrder = 2;
        bubble.enabled = false;
    }

    public void Activate(CollectibleScript.Kind kind)
    {
        switch (kind)
        {
            case CollectibleScript.Kind.Shield:
                hasShield = true;
                break;
            case CollectibleScript.Kind.SlowMotion:
                slowUntil = Time.time + slowMotionDuration;
                if (logic != null) logic.SetSlowMotion(true);
                break;
            case CollectibleScript.Kind.Magnet:
                magnetUntil = Time.time + magnetDuration;
                break;
        }
    }

    // Called when the bird hits something. Returns true if a shield (or the short safe time after it) saved the bird.
    public bool TryAbsorbHit(Collision2D collision)
    {
        if (!IsInvulnerable)
        {
            if (!hasShield) return false;
            hasShield = false;
            invulnerableUntil = Time.time + invulnerableTime;
            EffectsScript.Flash(new Color(0.55f, 0.9f, 1f, 0.45f), 0.25f);
            SoundScript.Play(SoundScript.Sfx.Hit);
        }

        if (collision.collider.GetComponentInParent<GroundScript>() != null)
        {
            bird.Bounce();
        }
        else if (birdCollider != null)
        {
            // Let the bird pass through the pipe it hit.
            foreach (var col in collision.collider.transform.root.GetComponentsInChildren<Collider2D>())
                Physics2D.IgnoreCollision(birdCollider, col);
        }
        return true;
    }

    void Update()
    {
        if (logic == null || bubble == null) return;

        bubble.enabled = hasShield && bird.birdIsAlive;

        // Blink while invulnerable.
        float alpha = IsInvulnerable && Mathf.Repeat(Time.time * 10f, 1f) < 0.5f ? 0.35f : 1f;
        GetComponentsInChildren(birdRenderers);  // fills the reused list instead of allocating an array each frame
        foreach (var sr in birdRenderers)
        {
            if (sr == bubble) continue;
            Color c = sr.color;
            if (!Mathf.Approximately(c.a, alpha)) { c.a = alpha; sr.color = c; }
        }

        if (slowUntil > 0f && (Time.time >= slowUntil || !logic.IsPlaying))
        {
            slowUntil = -1f;
            logic.SetSlowMotion(false);
        }

        bool magnet = Time.time < magnetUntil && bird.birdIsAlive;
        if (magnet)
        {
            nearby.Clear();
            nearby.AddRange(CollectibleScript.Active);
            foreach (var item in nearby)
            {
                if (item == null || item.kind != CollectibleScript.Kind.Coin) continue;
                Vector3 target = transform.position;
                if (Vector2.Distance(item.transform.position, target) < magnetRadius)
                    item.transform.position = Vector3.MoveTowards(item.transform.position, target, magnetPull * Time.deltaTime);
            }
        }

        if (logic.UI != null)
        {
            // Only rebuild the label when something it shows has changed, not every frame.
            int slowLeft = slowUntil > 0f ? Mathf.CeilToInt(slowUntil - Time.time) : -1;
            int magnetLeft = magnet ? Mathf.CeilToInt(magnetUntil - Time.time) : -1;
            bool show = logic.IsPlaying;
            if (show != shownVisible || hasShield != shownShield || slowLeft != shownSlow || magnetLeft != shownMagnet)
            {
                shownVisible = show; shownShield = hasShield; shownSlow = slowLeft; shownMagnet = magnetLeft;
                string status = "";
                if (hasShield) status += "Shield   ";
                if (slowLeft >= 0) status += "Slow-mo " + slowLeft + "s   ";
                if (magnetLeft >= 0) status += "Magnet " + magnetLeft + "s";
                logic.UI.SetPowerUpText(show ? status.Trim() : "");
            }
        }
    }

    // What the power-up label currently shows.
    bool shownVisible, shownShield;
    int shownSlow = -1, shownMagnet = -1;
}
