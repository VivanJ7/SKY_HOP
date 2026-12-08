using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HillGenerator : MonoBehaviour
{
    [Header("Hill Appearance")]
    [SerializeField] private Color hillColor =
        new Color(0.42f, 0.72f, 0.35f, 1f);

    [Header("Hill Dimensions")]
    [SerializeField] private int textureWidth = 512;
    [SerializeField] private int textureHeight = 256;
    [SerializeField] private float hillWidth = 1.5f;
    [SerializeField] private float hillHeight = 0.8f;

    private void Start()
    {
        GenerateHills();
    }

    private void GenerateHills()
    {
        Texture2D texture = new Texture2D(
            textureWidth,
            textureHeight,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int x = 0; x < textureWidth; x++)
        {
            float t = (float)x / (textureWidth - 1);

            float hill1 = 0.35f +
                0.18f * Mathf.Sin(t * Mathf.PI * 2f - 0.8f);

            float hill2 = 0.30f +
                0.12f * Mathf.Sin(t * Mathf.PI * 3f + 0.7f);

            float hill3 = 0.32f +
                0.10f * Mathf.Sin(t * Mathf.PI * 4f - 1.5f);

            float height = Mathf.Max(
                hill1,
                Mathf.Max(hill2, hill3)
            );

            int topPixel = Mathf.RoundToInt(
                height * textureHeight
            );

            for (int y = 0; y < textureHeight; y++)
            {
                Color pixel = y <= topPixel
                    ? Color.white
                    : Color.clear;

                texture.SetPixel(x, y, pixel);
            }
        }

        texture.Apply();

        Sprite hillSprite = Sprite.Create(
            texture,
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
}