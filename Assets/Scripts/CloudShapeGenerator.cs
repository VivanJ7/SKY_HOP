
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CloudShapeGenerator : MonoBehaviour
{
    [Header("Cloud Appearance")]
    [SerializeField] private Color cloudColor =
        new Color(0.918f, 0.969f, 0.969f, 1f);

    [Header("Cloud Dimensions")]
    [SerializeField] private float cloudWidth = 1.4f;
    [SerializeField] private float cloudHeight = 0.55f;

    [Header("Cloud Quality")]
    [SerializeField] private int resolution = 256;

    private SpriteRenderer spriteRenderer;
    private Texture2D generatedTexture;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        GenerateCloud();
    }

    private void GenerateCloud()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        generatedTexture = new Texture2D(
            resolution,
            resolution,
            TextureFormat.RGBA32,
            false
        );

        generatedTexture.filterMode = FilterMode.Bilinear;
        generatedTexture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float px = ((x + 0.5f) / resolution) * 2f - 1f;
                float py = ((y + 0.5f) / resolution) * 2f - 1f;

                float baseShape = Ellipse(
                    px, py, 0f, -0.20f, 0.88f, 0.43f
                );

                float leftBump = Ellipse(
                    px, py, -0.43f, 0.02f, 0.40f, 0.42f
                );

                float centerBump = Ellipse(
                    px, py, -0.02f, 0.27f, 0.48f, 0.57f
                );

                float rightBump = Ellipse(
                    px, py, 0.48f, 0.04f, 0.38f, 0.38f
                );

                float distance = Mathf.Min(
                    baseShape,
                    Mathf.Min(
                        leftBump,
                        Mathf.Min(centerBump, rightBump)
                    )
                );

                float alpha = 1f - SmoothStep(
                    -0.025f,
                    0.025f,
                    distance
                );

                generatedTexture.SetPixel(
                    x,
                    y,
                    new Color(1f, 1f, 1f, alpha)
                );
            }
        }

        generatedTexture.Apply();

        Sprite cloudSprite = Sprite.Create(
            generatedTexture,
            new Rect(0, 0, resolution, resolution),
            new Vector2(0.5f, 0.5f),
            resolution
        );

        spriteRenderer.sprite = cloudSprite;
        spriteRenderer.color = cloudColor;

        // Clouds render behind the hills and bird.
        spriteRenderer.sortingOrder = -3;

        transform.localScale = new Vector3(
            cloudWidth,
            cloudHeight,
            1f
        );
    }

    private float Ellipse(
        float x, float y,
        float centerX, float centerY,
        float radiusX, float radiusY)
    {
        float dx = (x - centerX) / radiusX;
        float dy = (y - centerY) / radiusY;

        return Mathf.Sqrt(dx * dx + dy * dy) - 1f;
    }

    private float SmoothStep(
        float edge0,
        float edge1,
        float value)
    {
        float t = Mathf.Clamp01(
            (value - edge0) / (edge1 - edge0)
        );

        return t * t * (3f - 2f * t);
    }

    private void OnDestroy()
    {
        if (generatedTexture != null)
            Destroy(generatedTexture);
    }
}
