using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class GrassGenerator : MonoBehaviour
{
    [Header("Grass Appearance")]
    [SerializeField] private Color grassColor =
        new Color(0.35f, 0.65f, 0.25f, 1f);

    [Header("Grass Dimensions")]
    [SerializeField] private int textureWidth = 512;
    [SerializeField] private int textureHeight = 64;
    [SerializeField] private float grassWidth = 6.3f;
    [SerializeField] private float grassHeight = 0.35f;

    private void Start()
    {
        GenerateGrass();
    }

    private void GenerateGrass()
    {
        Texture2D texture = new Texture2D(
            textureWidth,
            textureHeight,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int x = 0; x < textureWidth; x++)
        {
            float t = (float)x / textureWidth;

            float wave = Mathf.Sin(t * 90f) * 0.08f;
            float variation = Mathf.Sin(t * 37f) * 0.04f;

            int grassTop = Mathf.RoundToInt(
                (0.48f + wave + variation) * textureHeight
            );

            for (int y = 0; y < textureHeight; y++)
            {
                texture.SetPixel(
                    x,
                    y,
                    y <= grassTop ? Color.white : Color.clear
                );
            }
        }

        texture.Apply();

        Sprite grassSprite = Sprite.Create(
            texture,
            new Rect(0, 0, textureWidth, textureHeight),
            new Vector2(0.5f, 0.5f),
            100f
        );

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sprite = grassSprite;
        sr.color = grassColor;
        sr.sortingOrder = 3;

        transform.localScale = new Vector3(
            grassWidth,
            grassHeight,
            1f
        );
    }
}