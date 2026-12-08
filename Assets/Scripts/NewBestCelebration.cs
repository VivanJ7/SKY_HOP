
using UnityEngine;
using TMPro;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class NewBestCelebration : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text celebrationText;

    [Header("Animation Settings")]
    [SerializeField] private float floatDistance = 35f;
    [SerializeField] private float animationDuration = 1.1f;
    [SerializeField] private float maximumScale = 1.25f;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private Vector2 startPosition;
    private Vector3 originalScale;

    private Coroutine celebrationCoroutine;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        startPosition = rectTransform.anchoredPosition;
        originalScale = rectTransform.localScale;

        canvasGroup.alpha = 0f;

        if (celebrationText != null)
            celebrationText.text = "NEW BEST!";
    }

    public void PlayCelebration()
    {
        if (celebrationCoroutine != null)
            StopCoroutine(celebrationCoroutine);

        celebrationCoroutine =
            StartCoroutine(CelebrationRoutine());
    }

    private IEnumerator CelebrationRoutine()
    {
        canvasGroup.alpha = 1f;

        rectTransform.anchoredPosition = startPosition;
        rectTransform.localScale = originalScale * 0.6f;

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / animationDuration
            );

            float scaleProgress = Mathf.SmoothStep(
                0f, 1f, Mathf.Clamp01(progress * 2f)
            );

            float fadeProgress = Mathf.InverseLerp(
                0.55f, 1f, progress
            );

            rectTransform.localScale = Vector3.Lerp(
                originalScale * 0.6f,
                originalScale * maximumScale,
                scaleProgress
            );

            rectTransform.anchoredPosition =
                startPosition +
                Vector2.up * (floatDistance * progress);

            canvasGroup.alpha = 1f - fadeProgress;

            yield return null;
        }

        canvasGroup.alpha = 0f;
        rectTransform.anchoredPosition = startPosition;
        rectTransform.localScale = originalScale;

        celebrationCoroutine = null;
    }

    private void OnDisable()
    {
        if (celebrationCoroutine != null)
        {
            StopCoroutine(celebrationCoroutine);
            celebrationCoroutine = null;
        }

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = startPosition;
            rectTransform.localScale = originalScale;
        }
    }
}
