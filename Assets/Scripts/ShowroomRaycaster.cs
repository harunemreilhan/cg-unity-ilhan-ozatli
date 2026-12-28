using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Picking with Physics.Raycast: a left click shoots a ray from the camera through the
/// mouse position, and the first collider it hits decides what happens.
/// [H] and [V] do the same actions from the keyboard.
/// </summary>
public class ShowroomRaycaster : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] private Material carPaintMaterial; // CarPaintBlinnPhong.shader
    [SerializeField] private Material hologramMaterial; // HologramScanline.shader
    [SerializeField] private Renderer[] paintableRenderers;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip clickClip;

    private readonly string[] paintNames = { "Rosso Red", "Sapphire Blue", "Modena Gold", "Racing Green", "Pearl Silver" };
    private readonly Color[] paintColors =
    {
        new Color(0.75f, 0.08f, 0.10f),
        new Color(0.08f, 0.28f, 0.78f),
        new Color(0.92f, 0.68f, 0.08f),
        new Color(0.10f, 0.52f, 0.35f),
        new Color(0.88f, 0.90f, 0.94f)
    };

    private int paintIndex;

    public bool IsHologram { get; private set; }
    public string CurrentPaintName => paintNames[paintIndex];
    public string LastInteraction { get; private set; } = "Click the car, a kiosk or the ball";

    private void Start()
    {
        carPaintMaterial.SetColor("_BaseColor", paintColors[paintIndex]);
    }

    private void Update()
    {
        if (ShowroomUIManager.IsMenuOpen) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.hKey.wasPressedThisFrame) ToggleHologram();
        if (keyboard != null && keyboard.vKey.wasPressedThisFrame) CyclePaintColor();

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && !ShowroomUIManager.IsPointerOverUI)
            Pick(mouse.position.ReadValue());
    }

    private void Pick(Vector2 mousePosition)
    {
        // Screen point -> ray in world space (the projection done backwards)
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f)) return;

        string hitName = hit.collider.name;
        LastInteraction = $"Raycast hit: {hitName}";

        if (hitName == "Supercar" || hitName == "FloatingBadge")
            ToggleHologram();
        else if (hitName.Contains("Kiosk"))
            CyclePaintColor();
        else if (hitName == "PhysicsBall")
            hit.rigidbody.AddForce(new Vector3(0f, 3.5f, -3f), ForceMode.Impulse);
    }

    public void ToggleHologram()
    {
        IsHologram = !IsHologram;
        foreach (Renderer paintable in paintableRenderers)
            paintable.sharedMaterial = IsHologram ? hologramMaterial : carPaintMaterial;

        sfxSource.PlayOneShot(clickClip, 0.7f);
    }

    public void CyclePaintColor()
    {
        if (IsHologram) ToggleHologram(); // the color is only visible on the car paint

        paintIndex = (paintIndex + 1) % paintColors.Length;
        carPaintMaterial.SetColor("_BaseColor", paintColors[paintIndex]);

        sfxSource.PlayOneShot(clickClip, 0.7f);
    }
}
