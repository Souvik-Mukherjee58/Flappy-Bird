using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Screen shake, screen flash, score pop and fade transitions. All use real time, so they work while paused or in slow motion.
public class EffectsScript : MonoBehaviour
{
    public static EffectsScript Instance { get; private set; }
    public static Vector3 ShakeOffset { get; private set; }

    public float fadeDuration = 0.35f;

    Camera cam;
    Vector3 camRest;
    Image flash;
    Image fade;
    Coroutine shakeRoutine, flashRoutine, popRoutine;
    bool loading;

    void Awake()
    {
        Instance = this;
        ShakeOffset = Vector3.zero;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        ShakeOffset = Vector3.zero;
    }

    // Called by LogicScript once the UI exists, so the overlays sit on top of it.
    public void Init(Canvas canvas)
    {
        cam = Camera.main;
        if (cam != null) camRest = cam.transform.position;
        if (canvas == null) return;

        flash = Overlay(canvas, "Flash", Color.clear);
        fade = Overlay(canvas, "Fade", Color.black);
        StartCoroutine(FadeRoutine(1f, 0f, null));
    }

    static Image Overlay(Canvas canvas, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(canvas.transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        go.transform.SetAsLastSibling();
        return img;
    }

    public static void Shake(float duration = 0.35f, float magnitude = 0.6f)
    {
        if (Instance == null || Instance.cam == null) return;
        if (Instance.shakeRoutine != null) Instance.StopCoroutine(Instance.shakeRoutine);
        Instance.shakeRoutine = Instance.StartCoroutine(Instance.ShakeRoutine(duration, magnitude));
    }

    IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            ShakeOffset = (Vector3)(Random.insideUnitCircle * magnitude * (1f - t / duration));
            cam.transform.position = camRest + ShakeOffset;
            yield return null;
        }
        ShakeOffset = Vector3.zero;
        cam.transform.position = camRest;
    }

    public static void Flash(Color color, float duration = 0.25f)
    {
        if (Instance == null || Instance.flash == null) return;
        if (Instance.flashRoutine != null) Instance.StopCoroutine(Instance.flashRoutine);
        Instance.flashRoutine = Instance.StartCoroutine(Instance.FlashRoutine(color, duration));
    }

    IEnumerator FlashRoutine(Color color, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            flash.color = new Color(color.r, color.g, color.b, color.a * (1f - t / duration));
            yield return null;
        }
        flash.color = Color.clear;
    }

    // Briefly enlarges a UI element (used on the score).
    public static void Pop(Transform target, float scale = 1.3f, float duration = 0.18f)
    {
        if (Instance == null || target == null) return;
        if (Instance.popRoutine != null) Instance.StopCoroutine(Instance.popRoutine);
        Instance.popRoutine = Instance.StartCoroutine(Instance.PopRoutine(target, scale, duration));
    }

    IEnumerator PopRoutine(Transform target, float scale, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            if (target == null) yield break;
            target.localScale = Vector3.one * Mathf.Lerp(scale, 1f, t / duration);
            yield return null;
        }
        if (target != null) target.localScale = Vector3.one;
    }

    public static void FadeOutThenLoad(string sceneName)
    {
        if (Instance == null || Instance.fade == null)
        {
            SceneManager.LoadScene(sceneName);
            return;
        }
        if (Instance.loading) return;
        Instance.loading = true;
        Instance.StartCoroutine(Instance.FadeRoutine(Instance.fade.color.a, 1f, () => SceneManager.LoadScene(sceneName)));
    }

    IEnumerator FadeRoutine(float from, float to, System.Action done)
    {
        fade.raycastTarget = true;  // block clicks while fading
        for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            fade.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, t / fadeDuration));
            yield return null;
        }
        fade.color = new Color(0f, 0f, 0f, to);
        fade.raycastTarget = to > 0.5f;
        done?.Invoke();
    }
}
