using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Start menu, pause menu [Esc], status bar and the debug panel [F1]
/// (FPS, shadows on/off, post-processing on/off). Drawn with Unity's IMGUI.
/// </summary>
public class ShowroomUIManager : MonoBehaviour
{
    private const string ControlsText =
        "[W A S D]  Walk          [Arrow keys] or right drag  Look around\n" +
        "[P]  Perspective / Orthographic projection\n" +
        "[C]  Bezier camera tour\n" +
        "[Left click]  Pick car, sphere, kiosk or ball (raycast)\n" +
        "[H]  Blinn-Phong / Hologram shader\n" +
        "[V]  Next car color\n" +
        "[Space]  Push the physics ball\n" +
        "[F1]  Debug panel          [Esc]  Pause menu";

    [SerializeField] private ShowroomCameraController cameraController;
    [SerializeField] private ShowroomRaycaster raycaster;
    [SerializeField] private Volume postProcessVolume;

    // Read by the camera and the raycaster
    public static bool IsMenuOpen { get; private set; }
    public static bool IsPointerOverUI { get; private set; }

    private bool started;
    private bool showDebug = true;
    private float fps = 60f;
    private UniversalAdditionalCameraData cameraData; // URP settings of the camera
    private GUIStyle panelStyle, titleStyle, textStyle, buttonStyle;

    private void Start()
    {
        cameraData = Camera.main.GetUniversalAdditionalCameraData();
        SetMenuOpen(true);
    }

    private void Update()
    {
        // FPS = 1 / frame time, smoothed so the number is readable (Max avoids dividing by 0)
        float frameTime = Mathf.Max(Time.unscaledDeltaTime, 0.001f);
        fps = Mathf.Lerp(fps, 1f / frameTime, 0.05f);

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !started) return;

        if (keyboard.escapeKey.wasPressedThisFrame) SetMenuOpen(!IsMenuOpen);
        if (keyboard.f1Key.wasPressedThisFrame) showDebug = !showDebug;
    }

    private void SetMenuOpen(bool open)
    {
        IsMenuOpen = open;
        Time.timeScale = open ? 0f : 1f; // 0 freezes animation, physics and particles
    }

    // ---------------------------------------------------------------- drawing

    private void OnGUI()
    {
        if (panelStyle == null) CreateStyles();

        // Draw as if the screen were 720 pixels high, so text is readable on every display
        float scale = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        float width = Screen.width / scale;

        if (IsMenuOpen) DrawMenu(new Rect(width / 2f - 260f, 170f, 520f, 380f));
        else DrawHud(width);
    }

    private void DrawMenu(Rect area)
    {
        GUILayout.BeginArea(area, panelStyle);
        GUILayout.Label(started ? "Paused" : "Interactive 3D Car Showroom", titleStyle);
        GUILayout.Space(10);
        GUILayout.Label(ControlsText, textStyle);
        GUILayout.FlexibleSpace();

        if (Button(started ? "Resume" : "Enter showroom"))
        {
            started = true;
            SetMenuOpen(false);
        }
        if (started && Button("Restart"))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        if (started && Button("Quit"))
            Application.Quit(); // works in the desktop build; a browser tab cannot be closed

        GUILayout.EndArea();
    }

    private void DrawHud(float width)
    {
        Rect topBar = new Rect(10, 10, width - 20, 34);
        Rect bottomBar = new Rect(width / 2f - 300f, 676, 600, 34);
        Rect debugPanel = new Rect(width - 230, 52, 220, 124);

        // The raycaster ignores clicks on these areas
        Vector2 mouse = Event.current.mousePosition;
        IsPointerOverUI = topBar.Contains(mouse) || bottomBar.Contains(mouse)
                          || (showDebug && debugPanel.Contains(mouse));

        string shader = raycaster.IsHologram ? "Hologram" : "Blinn-Phong, " + raycaster.CurrentPaintName;
        string projection = Camera.main.orthographic ? "Orthographic" : "Perspective";
        GUI.Label(topBar, $"  {projection}  |  {shader}  |  {raycaster.LastInteraction}", panelStyle);

        GUILayout.BeginArea(bottomBar);
        GUILayout.BeginHorizontal();
        if (Button("[P] Projection")) cameraController.ToggleProjection();
        if (Button("[H] Hologram")) raycaster.ToggleHologram();
        if (Button("[V] Color")) raycaster.CyclePaintColor();
        if (Button("[F1] Debug")) showDebug = !showDebug;
        if (Button("[Esc] Menu")) SetMenuOpen(true);
        GUILayout.EndHorizontal();
        GUILayout.EndArea();

        if (showDebug) DrawDebugPanel(debugPanel);
    }

    private void DrawDebugPanel(Rect area)
    {
        GUILayout.BeginArea(area, panelStyle);
        GUILayout.Label($"FPS: {fps:F0}", textStyle);

        if (Button("Shadows: " + OnOff(cameraData.renderShadows)))
            cameraData.renderShadows = !cameraData.renderShadows;
        if (Button("Post-processing: " + OnOff(postProcessVolume.enabled)))
            postProcessVolume.enabled = !postProcessVolume.enabled;

        GUILayout.EndArea();
    }

    private bool Button(string label)
    {
        return GUILayout.Button(label, buttonStyle, GUILayout.Height(30));
    }

    private static string OnOff(bool value)
    {
        return value ? "ON" : "OFF";
    }

    private void CreateStyles()
    {
        Texture2D dark = ColorTexture(new Color(0.07f, 0.10f, 0.16f, 0.9f));
        Texture2D blue = ColorTexture(new Color(0.15f, 0.42f, 0.78f));

        textStyle = new GUIStyle(GUI.skin.label) { fontSize = 14 };
        textStyle.normal.textColor = Color.white;

        titleStyle = new GUIStyle(textStyle) { fontSize = 24, alignment = TextAnchor.MiddleCenter };

        panelStyle = new GUIStyle(textStyle) { padding = new RectOffset(14, 14, 8, 8) };
        panelStyle.normal.background = dark;

        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 13 };
        buttonStyle.normal.background = blue;
        buttonStyle.normal.textColor = Color.white;
    }

    private static Texture2D ColorTexture(Color color)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }
}
