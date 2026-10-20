
using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    public static HitStop Instance { get; private set; }

    [SerializeField, Min(0f)]
    private float defaultDuration = 0.08f;

    private Coroutine hitStopCoroutine;
    private float previousTimeScale = 1f;
    private float stopEndTime;
    private bool isStopping;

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

        // Don't interfere with a game that is already paused.
        if (!isStopping && Time.timeScale <= 0f)
            return;

        // Extend the current hit stop instead of restarting it.
        stopEndTime = Mathf.Max(
            stopEndTime,
            Time.realtimeSinceStartup + duration
        );

        if (isStopping)
            return;

        previousTimeScale = Time.timeScale;
        isStopping = true;

        Time.timeScale = 0f;
        hitStopCoroutine = StartCoroutine(DoHitStop());
    }

    private IEnumerator DoHitStop()
    {
        while (Time.realtimeSinceStartup < stopEndTime)
            yield return null;

        RestoreTimeScale();
    }

    private void RestoreTimeScale()
    {
        if (!isStopping)
            return;

        Time.timeScale = previousTimeScale;

        isStopping = false;
        hitStopCoroutine = null;
    }

    private void OnDisable()
    {
        if (hitStopCoroutine != null)
        {
            StopCoroutine(hitStopCoroutine);
            hitStopCoroutine = null;
        }

        RestoreTimeScale();
    }
}
