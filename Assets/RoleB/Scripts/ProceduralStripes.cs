using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ProceduralStripes : MonoBehaviour
{
    private Texture2D texture;
    private Material material;

    void Start()
    {
        int size = 256;

        texture = new Texture2D(
            size, size, TextureFormat.RGBA32, false);

        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;

        Color dark = new Color32(16, 42, 56, 255);
        Color blue = new Color32(30, 150, 220, 255);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool stripe = ((x + y) / 32) % 2 == 0;
                texture.SetPixel(x, y, stripe ? blue : dark);
            }
        }

        texture.Apply();

        material = GetComponent<Renderer>().material;
        material.SetTexture("_BaseMap", texture);
    }

    void OnDestroy()
    {
        if (texture != null)
            Destroy(texture);
    }
}