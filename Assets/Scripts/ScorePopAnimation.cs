
using UnityEngine;
using System.Collections;

public class ScorePopAnimation : MonoBehaviour
{
    [Header("Pop Animation")]
    [SerializeField] private float scaleMultiplier = 1.3f;
    [SerializeField] private float animationDuration = 0.18f;

    private RectTransform rectTransform;
    private Vector3 originalScale;
    private Coroutine popCoroutine;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;
    }

    public void PlayPop()
    {
        if (popCoroutine != null)
            StopCoroutine(popCoroutine);

        popCoroutine = StartCoroutine(PopRoutine());
    }

    private IEnumerator PopRoutine()
    {
        float halfDuration = animationDuration / 2f;
        float elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / halfDuration);

            rectTransform.localScale = Vector3.Lerp(
                originalScale,
                originalScale * scaleMultiplier,
                progress
            );

            yield return null;
        }

        elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / halfDuration);

            rectTransform.localScale = Vector3.Lerp(
                originalScale * scaleMultiplier,
                originalScale,
                progress
            );

            yield return null;
        }

        rectTransform.localScale = originalScale;
        popCoroutine = null;
    }

    private void OnDisable()
    {
        if (popCoroutine != null)
        {
            StopCoroutine(popCoroutine);
            popCoroutine = null;
        }

        if (rectTransform != null)
            rectTransform.localScale = originalScale;
    }
}
