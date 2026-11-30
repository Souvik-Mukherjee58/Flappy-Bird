using UnityEngine;

// Makes a pipe slide up and down. Added to some pipes by PipeSpawnScript at higher scores.
public class PipeOscillateScript : MonoBehaviour
{
    public float amplitude = 2f;
    public float speed = 1.6f;

    float baseY;
    float phase;
    LogicScript logic;

    void Start()
    {
        baseY = transform.position.y;
        phase = Random.value * Mathf.PI * 2f;
        logic = LogicScript.Find();
    }

    void Update()
    {
        if (logic != null && logic.IsGameOver) return;

        phase += Time.deltaTime * speed;
        Vector3 p = transform.position;
        p.y = baseY + Mathf.Sin(phase) * amplitude;
        transform.position = p;
    }
}
