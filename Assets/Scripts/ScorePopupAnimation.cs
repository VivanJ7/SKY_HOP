
using UnityEngine;
using TMPro;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class ScorePopupAnimation : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text popupText;

    [Header("Animation Settings")]
    [SerializeField] private float floatDistance = 45f;
    [SerializeField] private float animationDuration = 0.65f;
    [SerializeField] private float popupScale = 1.2f;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private Vector2 startPosition;
    private Vector3 originalScale;

    private Coroutine popupCoroutine;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        startPosition = rectTransform.anchoredPosition;
        originalScale = rectTransform.localScale;

        canvasGroup.alpha = 0f;
    }

    public void PlayPopup()
    {
        if (popupCoroutine != null)
            StopCoroutine(popupCoroutine);

        popupCoroutine = StartCoroutine(PopupRoutine());
    }

    private IEnumerator PopupRoutine()
    {
        canvasGroup.alpha = 1f;

        rectTransform.anchoredPosition = startPosition;
        rectTransform.localScale = originalScale * popupScale;

        if (popupText != null)
            popupText.text = "+1";

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / animationDuration
            );

            float smoothProgress = Mathf.SmoothStep(
                0f, 1f, progress
            );

            rectTransform.anchoredPosition =
                startPosition +
                Vector2.up * (floatDistance * smoothProgress);

            canvasGroup.alpha = 1f - smoothProgress;

            rectTransform.localScale = Vector3.Lerp(
                originalScale * popupScale,
                originalScale,
                smoothProgress
            );

            yield return null;
        }

        canvasGroup.alpha = 0f;
        rectTransform.anchoredPosition = startPosition;
        rectTransform.localScale = originalScale;

        popupCoroutine = null;
    }

    private void OnDisable()
    {
        if (popupCoroutine != null)
        {
            StopCoroutine(popupCoroutine);
            popupCoroutine = null;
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
