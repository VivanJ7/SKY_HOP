
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButtonAnimation : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Animation Settings")]
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float pressScale = 0.94f;
    [SerializeField] private float animationSpeed = 12f;

    private RectTransform rectTransform;
    private Vector3 originalScale;
    private Vector3 targetScale;

    private bool isHovered;
    private bool isPressed;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        originalScale = rectTransform.localScale;
        targetScale = originalScale;
    }

    private void Update()
    {
        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            targetScale,
            animationSpeed * Time.unscaledDeltaTime
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        UpdateTargetScale();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        isPressed = false;
        UpdateTargetScale();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        UpdateTargetScale();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        UpdateTargetScale();
    }

    private void UpdateTargetScale()
    {
        if (isPressed)
            targetScale = originalScale * pressScale;
        else if (isHovered)
            targetScale = originalScale * hoverScale;
        else
            targetScale = originalScale;
    }

    private void OnDisable()
    {
        isHovered = false;
        isPressed = false;

        if (rectTransform != null)
        {
            rectTransform.localScale = originalScale;
            targetScale = originalScale;
        }
    }
}
