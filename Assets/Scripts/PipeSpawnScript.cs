using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 2;
    public float heightOffset = 10;
    [Tooltip("Largest height difference between one gap and the next, so every gap stays reachable.")]
    public float maxHeightChange = 5;

    [Header("Moving pipes")]
    public int movingPipesFromScore = 10;
    [Range(0f, 1f)] public float movingPipeChance = 0.35f;
    public float movingPipeAmplitude = 2f;

    [Header("Coins and power-ups (spawned between pipes)")]
    [Range(0f, 1f)] public float coinChance = 0.65f;
    [Range(0f, 1f)] public float powerUpChance = 0.12f;
    public int powerUpsFromScore = 3;
    [Range(0f, 1f)] public float keyChance = 0.03f;
    public int keysFromScore = 5;

    LogicScript logic;
    Camera cam;
    float timer;
    float lastHeight;
    bool spawnedBetween;
    float pipeSpeed = 6f;
    float deadZone = -45f;

    void Start()
    {
        logic = LogicScript.Find();
        cam = Camera.main;
        timer = spawnRate;  // spawn the first pipe as soon as the game starts
        lastHeight = transform.position.y;

        if (pipe != null && pipe.TryGetComponent(out PipeMoveScript move))
        {
            pipeSpeed = move.moveSpeed;
            deadZone = move.deadZone;
        }

        // Spawn just past the right edge of the screen, whatever its shape (landscape, portrait, ultrawide).
        if (cam != null)
        {
            float halfWidth = cam.orthographicSize * cam.aspect;
            transform.position = new Vector3(cam.transform.position.x + halfWidth + 4f, transform.position.y, transform.position.z);
            deadZone = Mathf.Min(deadZone, cam.transform.position.x - halfWidth - 6f);
        }
    }

    void Update()
    {
        if (logic == null || !logic.IsPlaying) return;

        // Scale the timer by the speed so pipes stay the same distance apart as the game speeds up.
        timer += Time.deltaTime * logic.SpeedMultiplier;
        if (timer >= spawnRate)
        {
            timer -= spawnRate;
            spawnPipe();
            spawnedBetween = false;
        }
        else if (!spawnedBetween && timer >= spawnRate / 2f)
        {
            spawnedBetween = true;
            SpawnCollectible();
        }
    }

    void spawnPipe()
    {
        float centre = transform.position.y;
        float lowestPoint = Mathf.Max(centre - heightOffset, lastHeight - maxHeightChange);
        float highestPoint = Mathf.Min(centre + heightOffset, lastHeight + maxHeightChange);

        float height = Random.Range(lowestPoint, highestPoint);
        GameObject newPipe = Instantiate(pipe, new Vector3(transform.position.x, height, 0), transform.rotation);
        float halfGap = NarrowGap(newPipe.transform, logic.GapScale);

        bool moving = logic.playerScore >= movingPipesFromScore && Random.value < movingPipeChance;
        float swing = moving ? movingPipeAmplitude : 0f;

        // Keep the whole gap above the ground, including how far a moving pipe swings.
        float lowestAllowed = GroundScript.TopY + halfGap + swing + 0.5f;
        if (height < lowestAllowed) height = lowestAllowed;
        newPipe.transform.position = new Vector3(transform.position.x, height, 0);

        if (moving)
        {
            var osc = newPipe.AddComponent<PipeOscillateScript>();
            osc.amplitude = movingPipeAmplitude;
        }
        lastHeight = height;
    }

    void SpawnCollectible()
    {
        float roll = Random.value;
        CollectibleScript.Kind kind;
        if (logic.playerScore >= keysFromScore && Random.value < keyChance)
            kind = CollectibleScript.Kind.Key;
        else if (logic.playerScore >= powerUpsFromScore && roll < powerUpChance)
            kind = (CollectibleScript.Kind)Random.Range(1, 4);  // Shield, SlowMotion or Magnet
        else if (roll < powerUpChance + coinChance)
            kind = CollectibleScript.Kind.Coin;
        else
            return;

        float y = lastHeight + Random.Range(-3f, 3f);
        float bottom = (float.IsInfinity(GroundScript.TopY) ? -12f : GroundScript.TopY) + 2f;
        float top = cam != null ? cam.transform.position.y + cam.orthographicSize - 2f : 12f;
        y = Mathf.Clamp(y, bottom, top);

        CollectibleScript.Spawn(kind, new Vector3(transform.position.x, y, 0f), pipeSpeed, deadZone);
    }

    // Moves the top and bottom pipes towards each other. Returns half of the resulting gap.
    static float NarrowGap(Transform pipeRoot, float scale)
    {
        Transform top = pipeRoot.Find("Top Pipe");
        Transform bottom = pipeRoot.Find("Bottom Pipe");
        if (top == null || bottom == null ||
            !top.TryGetComponent(out SpriteRenderer topSprite) || !bottom.TryGetComponent(out SpriteRenderer bottomSprite))
            return 7f;

        float gap = topSprite.bounds.min.y - bottomSprite.bounds.max.y;
        float shift = gap * (1f - scale) / 2f;
        top.localPosition += Vector3.down * shift;
        bottom.localPosition += Vector3.up * shift;

        Transform middle = pipeRoot.Find("Middle");
        if (middle != null)
        {
            Vector3 s = middle.localScale;
            middle.localScale = new Vector3(s.x, s.y * scale, s.z);
        }
        return gap * scale / 2f;
    }
}
