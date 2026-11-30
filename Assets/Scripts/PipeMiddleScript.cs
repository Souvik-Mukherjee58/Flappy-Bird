using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    public LogicScript logic;
    bool scored;

    void Start()
    {
        if (logic == null) logic = LogicScript.Find();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (scored || logic == null) return;

        BirdScript bird = collision.GetComponentInParent<BirdScript>();
        if (bird != null && bird.birdIsAlive)
        {
            scored = true;
            logic.addScore(1);
        }
    }
}
