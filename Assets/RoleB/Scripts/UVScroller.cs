using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class UVScroller : MonoBehaviour
{
    public Vector2 speed = new Vector2(0.1f, 0f);

    private Material material;
    private Vector2 offset;

    void Start()
    {
        material = GetComponent<Renderer>().material;
        offset = material.GetTextureOffset("_BaseMap");
    }

    void Update()
    {
        offset += speed * Time.deltaTime;
        offset.x = Mathf.Repeat(offset.x, 1f);
        offset.y = Mathf.Repeat(offset.y, 1f);

        material.SetTextureOffset("_BaseMap", offset);
    }

    void OnDestroy()
    {
        if (material != null)
            Destroy(material);
    }
}