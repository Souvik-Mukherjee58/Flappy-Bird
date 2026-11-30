using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed = 5;
    public float deadZone = -45;

    LogicScript logic;

    void Start()
    {
        logic = LogicScript.Find();
    }

    void Update()
    {
        if (logic != null && logic.IsGameOver) return;  // freeze pipes on Game Over

        float speed = moveSpeed * (logic != null ? logic.SpeedMultiplier : 1f);
        transform.position = transform.position + (Vector3.left * speed) * Time.deltaTime;

        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}
