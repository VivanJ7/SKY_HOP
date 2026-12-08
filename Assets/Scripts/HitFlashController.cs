
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Image))]
public class HitFlashController : MonoBehaviour
{
    [Header("Flash Settings")]
    [SerializeField, Range(0f, 1f)]
    private float flashOpacity = 0.65f;

    [SerializeField]
    private float flashDuration = 0.2f;

    private Image flashImage;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        flashImage = GetComponent<Image>();
        SetAlpha(0f);
    }

    public void PlayFlash()
    {
        gameObject.SetActive(true);

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        SetAlpha(flashOpacity);

        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / flashDuration
            );

            SetAlpha(
                Mathf.Lerp(flashOpacity, 0f, progress)
            );

            yield return null;
        }

        SetAlpha(0f);
        flashCoroutine = null;

        gameObject.SetActive(false);
    }

    private void SetAlpha(float alpha)
    {
        if (flashImage == null)
            return;

        Color color = flashImage.color;
        color.a = alpha;
        flashImage.color = color;
    }
}
