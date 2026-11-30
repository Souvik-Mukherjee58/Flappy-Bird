using UnityEngine;

// Spawns clouds behind everything and drifts them slowly across the sky, wrapping around.
public class CloudScript : MonoBehaviour
{
    public Sprite cloudSprite;
    public int cloudCount = 6;
    public Vector2 speedRange = new Vector2(0.8f, 2f);
    public Vector2 scaleRange = new Vector2(0.8f, 1.6f);
    public int sortingOrder = -10;

    // Set by DayNightScript to darken the clouds at night.
    public static Color Tint = Color.white;

    Transform[] clouds;
    SpriteRenderer[] renderers;
    float[] speeds;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
        if (cloudSprite == null || cam == null || cloudCount <= 0) return;

        clouds = new Transform[cloudCount];
        renderers = new SpriteRenderer[cloudCount];
        speeds = new float[cloudCount];
        float halfWidth = cam.orthographicSize * cam.aspect;
        float camX = cam.transform.position.x;

        for (int i = 0; i < cloudCount; i++)
        {
            var go = new GameObject("Cloud");
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = cloudSprite;
            sr.sortingOrder = sortingOrder;
            clouds[i] = go.transform;
            renderers[i] = sr;

            // Spread the first clouds across the screen so the sky isn't empty at the start.
            float x = camX + Mathf.Lerp(-halfWidth, halfWidth, (i + Random.value) / cloudCount);
            Place(i, x);
        }
    }

    void Place(int i, float x)
    {
        float t = Random.value;
        clouds[i].localScale = Vector3.one * Mathf.Lerp(scaleRange.x, scaleRange.y, t);
        speeds[i] = Mathf.Lerp(speedRange.x, speedRange.y, t);  // bigger clouds look closer, so move faster

        float half = cam.orthographicSize;
        float y = cam.transform.position.y + Random.Range(-half * 0.8f, half * 0.85f);
        clouds[i].position = new Vector3(x, y, 1f);
    }

    void Update()
    {
        if (clouds == null) return;

        float halfWidth = cam.orthographicSize * cam.aspect;
        float camX = cam.transform.position.x;

        for (int i = 0; i < clouds.Length; i++)
        {
            Transform c = clouds[i];
            c.position += Vector3.left * speeds[i] * Time.deltaTime;
            renderers[i].color = Tint;

            float cloudHalfWidth = cloudSprite.bounds.extents.x * c.localScale.x;
            if (c.position.x < camX - halfWidth - cloudHalfWidth)
                Place(i, camX + halfWidth + cloudHalfWidth);
        }
    }
}
