using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public enum State { Menu, Ready, Playing, RevivePrompt, GameOver }

    const string HighScoreKey = "HighScore";

    // "Play Again" skips the main menu; the "Menu" button doesn't.
    static bool skipMenuOnLoad;

    public static LogicScript Instance { get; private set; }

    public int playerScore;
    public Text scoreText;
    public GameObject gameOverScreen;

    [Header("Difficulty")]
    [Tooltip("How much faster the game gets for each point (0.03 = 3%).")]
    public float speedIncreasePerPoint = 0.03f;
    public float maxSpeedMultiplier = 1.6f;
    [Tooltip("Gap size at its smallest, as a fraction of the original gap.")]
    public float smallestGapScale = 0.75f;
    public int scoreForSmallestGap = 30;

    [Header("Power-ups")]
    public float slowMotionScale = 0.6f;

    [Header("Continue with keys")]
    [Tooltip("Seconds the player has to decide whether to continue.")]
    public float reviveCountdown = 5f;
    [Tooltip("Keys given the very first time the game is played.")]
    public int startingKeys = 2;

    [Header("Medals")]
    public int bronzeScore = 10;
    public int silverScore = 20;
    public int goldScore = 30;
    public int platinumScore = 50;

    public float SpeedMultiplier => Mathf.Min(1f + playerScore * speedIncreasePerPoint, maxSpeedMultiplier);
    public float GapScale => Mathf.Lerp(1f, smallestGapScale, playerScore / (float)Mathf.Max(1, scoreForSmallestGap));

    public State CurrentState { get; private set; } = State.Ready;
    public bool InMenu => CurrentState == State.Menu;
    public bool HasStarted => CurrentState == State.Playing || IsGameOver;
    public bool IsPlaying => CurrentState == State.Playing;
    // True from the moment the bird dies, including while the "Continue?" prompt is up.
    public bool IsGameOver => CurrentState == State.RevivePrompt || CurrentState == State.GameOver;

    // 1 key for the first continue in a run, then 2, then 4...
    public int ReviveCost => 1 << Mathf.Min(revivesUsed, 6);
    int revivesUsed;
    float reviveDeadline;
    public bool IsPaused { get; private set; }
    public int CoinsThisRun { get; private set; }
    public GameUI UI { get; private set; }

    bool slowMotion;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
        Application.targetFrameRate = 60;  // mobile defaults to 30

        Unlocks.MigrateOldSkinSaves();

        if (!PlayerPrefs.HasKey("StartingKeysGiven"))
        {
            PlayerPrefs.SetInt("StartingKeysGiven", 1);
            Wallet.AddKeys(startingKeys);
        }

        // These are created here so the scene file doesn't need new objects.
        if (GetComponent<SoundScript>() == null) gameObject.AddComponent<SoundScript>();
        if (GetComponent<EffectsScript>() == null) gameObject.AddComponent<EffectsScript>();
        if (GetComponent<DayNightScript>() == null) gameObject.AddComponent<DayNightScript>();
        if (GetComponent<ThemeScript>() == null) gameObject.AddComponent<ThemeScript>();
        UI = GetComponent<GameUI>();
        if (UI == null) UI = gameObject.AddComponent<GameUI>();
        if (FindObjectOfType<GroundScript>() == null) new GameObject("Ground").AddComponent<GroundScript>();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Mobile systems can kill a backgrounded app without warning, so write coins collected this run to disk now.
    void OnApplicationPause(bool paused)
    {
        if (!paused) return;
        PauseIfPlaying();
        PlayerPrefs.Save();
    }

    // Switching to another app or window mid-run would otherwise let the bird fall to its death unseen.
    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) PauseIfPlaying();
    }

    void PauseIfPlaying()
    {
        if (IsPlaying && !IsPaused) TogglePause();
    }

    void Start()
    {
        UI.Build(this);
        GetComponent<EffectsScript>().Init(UI.Canvas);

        if (skipMenuOnLoad) EnterReady();
        else EnterMenu();
        skipMenuOnLoad = false;
    }

    void Update()
    {
        if (IsPlaying && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)))
            TogglePause();

        if (CurrentState == State.RevivePrompt)
        {
            float remaining = reviveDeadline - Time.unscaledTime;
            UI.SetReviveCountdown(Mathf.CeilToInt(Mathf.Max(0f, remaining)));
            if (remaining <= 0f) FinishRun();
        }
    }

    // Finds the LogicScript, logging a clear error instead of throwing if it is missing.
    public static LogicScript Find()
    {
        if (Instance != null) return Instance;
        GameObject go = GameObject.FindGameObjectWithTag("Logic");
        if (go != null && go.TryGetComponent(out LogicScript logic)) return logic;
        Debug.LogError("No LogicScript found: tag the Logic Manager object with 'Logic'.");
        return null;
    }

    // ---------- states ----------

    public void EnterMenu()
    {
        CurrentState = State.Menu;
        UI.ShowMenu();
    }

    public void EnterReady()
    {
        CurrentState = State.Ready;
        UI.ShowReady(false);
    }

    public void startGame()
    {
        if (CurrentState != State.Ready) return;
        CurrentState = State.Playing;
        UI.ShowPlaying();
    }

    public void TogglePause()
    {
        if (!IsPlaying) return;
        IsPaused = !IsPaused;
        ApplyTimeScale();
        UI.ShowPaused(IsPaused);
    }

    public void SetSlowMotion(bool on)
    {
        slowMotion = on;
        ApplyTimeScale();
    }

    void ApplyTimeScale()
    {
        float scale = IsPaused ? 0f : (slowMotion && IsPlaying ? slowMotionScale : 1f);
        Time.timeScale = scale;
        if (scale > 0f) Time.fixedDeltaTime = 0.02f * scale;  // keeps physics smooth in slow motion
    }

    // ---------- scoring ----------

    public void addScore(int scoreToAdd)
    {
        if (!IsPlaying) return;
        SetScore(playerScore + scoreToAdd);
        SoundScript.Play(SoundScript.Sfx.Score);
        if (scoreText != null) EffectsScript.Pop(scoreText.transform);
    }

    public void AddCoins(int amount)
    {
        if (!IsPlaying) return;
        CoinsThisRun += amount;
        Wallet.Add(amount);
        UI.UpdateCoins();
    }

    [ContextMenu("Increase Score")]
    void increaseScoreByOne()
    {
        SetScore(playerScore + 1);
    }

    void SetScore(int score)
    {
        playerScore = score;
        if (scoreText != null) scoreText.text = playerScore.ToString();
    }

    public int MedalFor(int score)
    {
        if (score >= platinumScore) return 4;
        if (score >= goldScore) return 3;
        if (score >= silverScore) return 2;
        if (score >= bronzeScore) return 1;
        return 0;
    }

    // ---------- end of a run ----------

    // Called when the bird dies. Offers to continue with keys if the player has enough.
    public void gameOver()
    {
        if (IsGameOver) return;
        IsPaused = false;
        slowMotion = false;
        CurrentState = State.RevivePrompt;
        ApplyTimeScale();

        SoundScript.Play(SoundScript.Sfx.Hit);
        EffectsScript.Shake();
        EffectsScript.Flash(new Color(1f, 1f, 1f, 0.8f));

        if (Wallet.Keys >= ReviveCost)
        {
            reviveDeadline = Time.unscaledTime + reviveCountdown;
            UI.ShowRevivePrompt(ReviveCost, Wallet.Keys);
        }
        else
        {
            FinishRun();
        }
    }

    // "Continue" button: spend keys, clear the pipes and let the player carry on with the same score.
    public void UseRevive()
    {
        if (CurrentState != State.RevivePrompt) return;
        if (!Wallet.TrySpendKeys(ReviveCost))
        {
            FinishRun();
            return;
        }
        revivesUsed++;

        foreach (var mover in FindObjectsOfType<PipeMoveScript>())  // pipes, coins and power-ups
            Destroy(mover.gameObject);

        var bird = FindObjectOfType<BirdScript>();
        if (bird != null) bird.Revive();

        CurrentState = State.Ready;
        UI.ShowReady(true);
        UI.UpdateCoins();
        SoundScript.Play(SoundScript.Sfx.PowerUp);
        EffectsScript.Flash(new Color(0.31f, 0.76f, 0.97f, 0.5f), 0.3f);
    }

    // "No thanks" button.
    public void DeclineRevive()
    {
        if (CurrentState == State.RevivePrompt) FinishRun();
    }

    void FinishRun()
    {
        CurrentState = State.GameOver;

        int best = PlayerPrefs.GetInt(HighScoreKey, 0);
        bool newBest = playerScore > best;
        if (newBest)
        {
            best = playerScore;
            PlayerPrefs.SetInt(HighScoreKey, best);
        }
        PlayerPrefs.Save();

        UI.ShowGameOver(playerScore, best, newBest, CoinsThisRun, MedalFor(playerScore));
    }

    // Called by the "Play Again" button in the scene.
    public void restartGame()
    {
        skipMenuOnLoad = true;
        Reload();
    }

    public void goToMenu()
    {
        skipMenuOnLoad = false;
        Reload();
    }

    void Reload()
    {
        Time.timeScale = 1f;
        EffectsScript.FadeOutThenLoad(SceneManager.GetActiveScene().name);
    }
}
