
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ForegroundHillGenerator : MonoBehaviour
{
    [Header("Appearance")]
    [SerializeField] private Color hillColor =
        new Color(0.21f, 0.49f, 0.20f, 1f);

    [Header("Dimensions")]
    [SerializeField] private int textureWidth = 512;
    [SerializeField] private int textureHeight = 256;
    [SerializeField] private float hillWidth = 7f;
    [SerializeField] private float hillHeight = 2.5f;

    private Texture2D generatedTexture;

    private void Start()
    {
        GenerateHill();
    }

    private void GenerateHill()
    {
        generatedTexture = new Texture2D(
            textureWidth,
            textureHeight,
            TextureFormat.RGBA32,
            false
        );

        generatedTexture.filterMode = FilterMode.Bilinear;
        generatedTexture.wrapMode = TextureWrapMode.Clamp;

        for (int x = 0; x < textureWidth; x++)
        {
            float t = (float)x / (textureWidth - 1);

            float wave1 = 0.36f +
                0.13f * Mathf.Sin(t * Mathf.PI * 2f + 0.9f);

            float wave2 = 0.32f +
                0.10f * Mathf.Sin(t * Mathf.PI * 6f - 0.5f);

            float wave3 = 0.30f +
                0.08f * Mathf.Sin(t * Mathf.PI * 10f + 1.2f);

            float height = Mathf.Max(
                wave1,
                Mathf.Max(wave2, wave3)
            );

            int topPixel = Mathf.RoundToInt(
                height * textureHeight
            );

            for (int y = 0; y < textureHeight; y++)
            {
                generatedTexture.SetPixel(
                    x,
                    y,
                    y <= topPixel ? Color.white : Color.clear
                );
            }
        }

        generatedTexture.Apply();

        Sprite hillSprite = Sprite.Create(
            generatedTexture,
            new Rect(0, 0, textureWidth, textureHeight),
            new Vector2(0.5f, 0.5f),
            100f
        );

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        sr.sprite = hillSprite;
        sr.color = hillColor;
        sr.sortingOrder = -1;

        transform.localScale = new Vector3(
            hillWidth,
            hillHeight,
            1f
        );
    }

    private void OnDestroy()
    {
        if (generatedTexture != null)
            Destroy(generatedTexture);
    }
}
