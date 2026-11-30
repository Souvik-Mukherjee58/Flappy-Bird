using UnityEngine;

// Generates the game's sound effects in code, so no audio files are needed.
public class SoundScript : MonoBehaviour
{
    public enum Sfx { Flap, Score, Hit, Coin, PowerUp }

    const int SampleRate = 44100;

    public static SoundScript Instance { get; private set; }

    [Range(0f, 1f)] public float volume = 0.6f;

    AudioSource source;
    AudioClip flapClip, scoreClip, hitClip, coinClip, powerUpClip;

    void Awake()
    {
        Instance = this;
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;

        flapClip = MakeClip("Flap", 0.09f, Flap);
        scoreClip = MakeClip("Score", 0.28f, Score);
        hitClip = MakeClip("Hit", 0.3f, Hit);
        coinClip = MakeClip("Coin", 0.14f, Coin);
        powerUpClip = MakeClip("PowerUp", 0.36f, PowerUp);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static void Play(Sfx sfx)
    {
        if (Instance == null) return;
        AudioClip clip;
        switch (sfx)
        {
            case Sfx.Flap: clip = Instance.flapClip; break;
            case Sfx.Score: clip = Instance.scoreClip; break;
            case Sfx.Coin: clip = Instance.coinClip; break;
            case Sfx.PowerUp: clip = Instance.powerUpClip; break;
            default: clip = Instance.hitClip; break;
        }
        Instance.source.PlayOneShot(clip, Instance.volume);
    }

    delegate float Wave(float t, float length, ref float phase, System.Random rng);

    static AudioClip MakeClip(string name, float length, Wave wave)
    {
        int count = Mathf.CeilToInt(length * SampleRate);
        var data = new float[count];
        float phase = 0f;
        var rng = new System.Random(name.GetHashCode());
        for (int i = 0; i < count; i++)
            data[i] = wave(i / (float)SampleRate, length, ref phase, rng);

        AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static float Step(ref float phase, float freq)
    {
        phase += 2f * Mathf.PI * freq / SampleRate;
        return Mathf.Sin(phase);
    }

    // Quick rising chirp with a breath of noise.
    static float Flap(float t, float length, ref float phase, System.Random rng)
    {
        float k = t / length;
        float env = (1f - k) * (1f - k);
        float tone = Step(ref phase, Mathf.Lerp(320f, 760f, k));
        float noise = (float)(rng.NextDouble() * 2 - 1) * 0.25f;
        return (tone + noise) * env * 0.45f;
    }

    // Two-note "ding".
    static float Score(float t, float length, ref float phase, System.Random rng)
    {
        bool second = t > 0.07f;
        float local = second ? t - 0.07f : t;
        float env = Mathf.Exp(-local * (second ? 14f : 30f));
        float s = Step(ref phase, second ? 1319f : 988f);
        return (s + 0.3f * Mathf.Sin(phase * 2f)) * env * 0.35f;
    }

    // Bright two-note blip.
    static float Coin(float t, float length, ref float phase, System.Random rng)
    {
        bool second = t > 0.045f;
        float env = Mathf.Exp(-(second ? t - 0.045f : t) * 25f);
        return Step(ref phase, second ? 1760f : 1319f) * env * 0.3f;
    }

    static readonly float[] PowerUpNotes = { 523f, 659f, 784f, 1047f };

    // Quick rising four-note arpeggio.
    static float PowerUp(float t, float length, ref float phase, System.Random rng)
    {
        float[] notes = PowerUpNotes;
        int n = Mathf.Min(notes.Length - 1, (int)(t / 0.07f));
        float local = t - n * 0.07f;
        float env = Mathf.Exp(-local * 10f) * (1f - t / length);
        float s = Step(ref phase, notes[n]);
        return (s + 0.25f * Mathf.Sin(phase * 2f)) * env * 0.35f;
    }

    // Low thud with a noisy crack at the start.
    static float Hit(float t, float length, ref float phase, System.Random rng)
    {
        float k = t / length;
        float env = Mathf.Exp(-t * 12f);
        float tone = Step(ref phase, Mathf.Lerp(150f, 45f, k));
        float crack = t < 0.04f ? (float)(rng.NextDouble() * 2 - 1) * (1f - t / 0.04f) : 0f;
        return (tone * env + crack * 0.6f) * 0.7f;
    }
}
