
using UnityEngine;
using UnityEngine.UI;

public class MenuBirdAnimation : MonoBehaviour
{
    [Header("Flapping Animation")]
    [SerializeField] private Sprite[] flapFrames;
    [SerializeField] private float framesPerSecond = 10f;

    [Header("Floating Animation")]
    [SerializeField] private float floatAmplitude = 8f;
    [SerializeField] private float floatSpeed = 2f;

    [Header("Rotation Animation")]
    [SerializeField] private float tiltAngle = 5f;
    [SerializeField] private float tiltSpeed = 1.5f;

    private Image birdImage;
    private RectTransform rectTransform;
    private Vector2 startPosition;

    private void Awake()
    {
        birdImage = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();

        startPosition = rectTransform.anchoredPosition;
    }

    private void Update()
    {
        AnimateFlapping();
        AnimateFloating();
        AnimateTilting();
    }

    private void AnimateFlapping()
    {
        if (flapFrames == null || flapFrames.Length == 0)
            return;

        int frameIndex = Mathf.FloorToInt(
            Time.unscaledTime * framesPerSecond
        ) % flapFrames.Length;

        birdImage.sprite = flapFrames[frameIndex];
    }

    private void AnimateFloating()
    {
        float verticalOffset =
            Mathf.Sin(Time.unscaledTime * floatSpeed)
            * floatAmplitude;

        rectTransform.anchoredPosition =
            startPosition + Vector2.up * verticalOffset;
    }

    private void AnimateTilting()
    {
        float rotation =
            Mathf.Sin(Time.unscaledTime * tiltSpeed)
            * tiltAngle;

        rectTransform.localRotation =
            Quaternion.Euler(0f, 0f, rotation);
    }
}
