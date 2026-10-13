
using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    public static HitStop Instance { get; private set; }

    [SerializeField, Min(0f)]
    private float defaultDuration = 0.08f;

    private Coroutine hitStopCoroutine;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Stop(float duration = -1f)
    {
        if (duration < 0f)
            duration = defaultDuration;

        if (hitStopCoroutine != null)
            StopCoroutine(hitStopCoroutine);

        hitStopCoroutine = StartCoroutine(DoHitStop(duration));
    }

    private IEnumerator DoHitStop(float duration)
    {
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // Use unscaled time so the freeze can end.
        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = previousTimeScale;
        hitStopCoroutine = null;
    }

    private void OnDisable()
    {
        if (hitStopCoroutine != null)
        {
            StopCoroutine(hitStopCoroutine);
            hitStopCoroutine = null;
        }

        Time.timeScale = previousTimeScale;
    }
}
