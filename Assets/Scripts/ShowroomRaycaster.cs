using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Demonstrates 3.5 Rendering (Raycasting interaction via Physics.Raycast).
/// Left-clicking showroom objects picks them with a ray from the camera:
/// - Clicking the car or floating shader sphere toggles between the custom
///   Blinn-Phong car paint shader and the HologramScanline shader.
/// - Pressing [H] also toggles Hologram mode; pressing [V] cycles paint colors.
/// </summary>
public class ShowroomRaycaster : MonoBehaviour
{
    [Header("Shader Materials")]
    [SerializeField] private Material carPaintMaterial;
    [SerializeField] private Material hologramMaterial;

    [Header("Interactive Targets")]
    [SerializeField] private Renderer[] paintableRenderers;
    [SerializeField] private TurntableController turntable;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip clickClip;

    private readonly Color[] _paintPalette = new Color[]
    {
        new Color(0.75f, 0.08f, 0.10f, 1f), // Rosso Corsa Red
        new Color(0.08f, 0.28f, 0.78f, 1f), // Monaco Sapphire Blue
        new Color(0.92f, 0.68f, 0.08f, 1f), // Modena Gold
        new Color(0.10f, 0.52f, 0.35f, 1f), // British Racing Green
        new Color(0.88f, 0.90f, 0.94f, 1f)  // Pearl Silver
    };

    private readonly string[] _paintNames = new string[]
    {
        "Rosso Red", "Sapphire Blue", "Modena Gold", "Racing Green", "Pearl Silver"
    };

    private int _colorIndex;
    private bool _isHologram;
    private string _lastInteraction = "Click the car or shader sphere (Physics.Raycast)";

    public bool IsHologram => _isHologram;
    public string CurrentPaintName => _paintNames[_colorIndex];
    public string LastInteraction => _lastInteraction;

    private void Update()
    {
        if (ShowroomUIManager.IsMenuOpen) return;

        // Keyboard shortcuts
        if (Keyboard.current != null)
        {
            if (Keyboard.current.hKey.wasPressedThisFrame)
                ToggleHologram();

            if (Keyboard.current.vKey.wasPressedThisFrame)
                CyclePaintColor();
        }

        // Left mouse click raycast from Main Camera
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            Vector2 screenPos = Mouse.current.position.ReadValue();
            // Ignore clicks over bottom HUD bar
            if (screenPos.y < 68f) return;

            Ray ray = cam.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                HandleRaycastHit(hit);
            }
        }
    }

    private void HandleRaycastHit(RaycastHit hit)
    {
        PlayClick();
        string hitName = hit.collider.gameObject.name;

        if (hitName.Contains("FloatingBadge") || hitName.Contains("Supercar") || hitName.Contains("SportsCar") || hitName.Contains("body") || hitName.Contains("sedan"))
        {
            ToggleHologram();
            _lastInteraction = $"Raycast hit '{hitName}' -> Shader: {(_isHologram ? "Hologram" : "Blinn-Phong")}";
        }
        else if (hitName.Contains("Podium") || hitName.Contains("Kiosk"))
        {
            CyclePaintColor();
            _lastInteraction = $"Raycast hit '{hitName}' -> Paint: {CurrentPaintName}";
        }
        else if (hitName.Contains("PhysicsBall"))
        {
            Rigidbody rb = hit.collider.attachedRigidbody;
            if (rb != null)
                rb.AddForce(new Vector3(0f, 3.5f, -3f), ForceMode.Impulse);
            _lastInteraction = "Raycast hit 'PhysicsBall' -> Applied impulse force!";
        }
        else
        {
            _lastInteraction = $"Raycast hit '{hitName}' at {hit.point:F1}";
        }
    }

    public void ToggleHologram()
    {
        _isHologram = !_isHologram;
        Material targetMat = _isHologram ? hologramMaterial : carPaintMaterial;
        if (targetMat != null && paintableRenderers != null)
        {
            foreach (Renderer r in paintableRenderers)
            {
                if (r != null) r.sharedMaterial = targetMat;
            }
        }
        PlayClick();
        _lastInteraction = $"Shader switched to {(_isHologram ? "HologramScanline" : "CarPaintBlinnPhong")}";
    }

    public void CyclePaintColor()
    {
        _colorIndex = (_colorIndex + 1) % _paintPalette.Length;
        if (carPaintMaterial != null && carPaintMaterial.HasProperty("_BaseColor"))
        {
            carPaintMaterial.SetColor("_BaseColor", _paintPalette[_colorIndex]);
        }
        if (_isHologram) ToggleHologram();
        else PlayClick();
        _lastInteraction = $"Paint color changed to {CurrentPaintName}";
    }

    private void PlayClick()
    {
        if (sfxSource != null && clickClip != null)
            sfxSource.PlayOneShot(clickClip, 0.7f);
    }
}
