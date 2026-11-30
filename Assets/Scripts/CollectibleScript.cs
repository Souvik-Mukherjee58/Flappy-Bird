using System.Collections.Generic;
using UnityEngine;

// A coin or power-up floating between pipes. Created by PipeSpawnScript.
public class CollectibleScript : MonoBehaviour
{
    public enum Kind { Coin, Shield, SlowMotion, Magnet, Key }

    public static readonly List<CollectibleScript> Active = new List<CollectibleScript>();

    public Kind kind;
    float seed;
    bool collected;

    public static CollectibleScript Spawn(Kind kind, Vector3 position, float moveSpeed, float deadZone)
    {
        var go = new GameObject(kind.ToString());
        go.transform.position = position;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = kind == Kind.Coin ? SpriteFactory.Coin() : kind == Kind.Key ? SpriteFactory.Key() : SpriteFactory.PowerUp(kind);
        sr.sortingOrder = 2;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = sr.sprite.bounds.extents.x;

        var mover = go.AddComponent<PipeMoveScript>();  // moves with the pipes and cleans itself up
        mover.moveSpeed = moveSpeed;
        mover.deadZone = deadZone;

        if (kind != Kind.Coin && kind != Kind.Key && SpriteFactory.Font != null)
            AddLetter(go.transform, kind == Kind.Shield ? "S" : kind == Kind.SlowMotion ? "T" : "M");

        var c = go.AddComponent<CollectibleScript>();
        c.kind = kind;
        c.seed = Random.value * 10f;
        return c;
    }

    static void AddLetter(Transform parent, string letter)
    {
        var go = new GameObject("Letter");
        go.transform.SetParent(parent, false);
        var tm = go.AddComponent<TextMesh>();
        tm.text = letter;
        tm.font = SpriteFactory.Font;
        tm.fontSize = 64;
        tm.characterSize = 0.16f;
        tm.fontStyle = FontStyle.Bold;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = Color.white;
        var mr = go.GetComponent<MeshRenderer>();
        mr.sharedMaterial = SpriteFactory.Font.material;
        mr.sortingOrder = 3;
    }

    void OnEnable() { Active.Add(this); }
    void OnDisable() { Active.Remove(this); }

    void Update()
    {
        float t = Time.time + seed;
        if (kind == Kind.Coin)
            transform.localScale = new Vector3(Mathf.Max(0.2f, Mathf.Abs(Mathf.Cos(t * 3f))), 1f, 1f);  // spin
        else if (kind == Kind.Key)
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 3f) * 15f);  // wobble
        else
            transform.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(t * 5f));  // pulse
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        BirdScript bird = other.GetComponentInParent<BirdScript>();
        LogicScript logic = LogicScript.Instance;
        if (bird == null || !bird.birdIsAlive || logic == null || !logic.IsPlaying) return;

        collected = true;
        if (kind == Kind.Coin)
        {
            logic.AddCoins(1);
            SoundScript.Play(SoundScript.Sfx.Coin);
        }
        else if (kind == Kind.Key)
        {
            Wallet.AddKeys(1);
            if (logic.UI != null) logic.UI.UpdateCoins();
            SoundScript.Play(SoundScript.Sfx.PowerUp);
        }
        else
        {
            var powerUps = bird.GetComponent<PowerUpScript>();
            if (powerUps != null) powerUps.Activate(kind);
            SoundScript.Play(SoundScript.Sfx.PowerUp);
        }
        Destroy(gameObject);
    }
}
