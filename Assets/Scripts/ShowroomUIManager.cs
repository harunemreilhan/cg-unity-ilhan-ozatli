using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Demonstrates 3.7 Interaction & Application (Start/Pause Menu, Controls panel, Restart, Quit)
/// plus 3.5 [B] Bonus in-app Graphics Debug panel (FPS counter + Shadows & Post-Processing toggles).
/// Uses clean resolution-independent OnGUI styling for reliable WebGL rendering.
/// </summary>
public class ShowroomUIManager : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private ShowroomCameraController cameraController;
    [SerializeField] private ShowroomRaycaster raycaster;
    [SerializeField] private Light mainDirectionalLight;
    [SerializeField] private Volume postProcessVolume;

    public static bool IsMenuOpen { get; private set; }

    private bool _started;
    private bool _paused;
    private bool _showDebug = true;
    private bool _shadowsEnabled = true;
    private bool _postProcessEnabled = true;

    private float _fpsSmoothed = 60f;
    private GUIStyle _panelStyle;
    private GUIStyle _titleStyle;
    private GUIStyle _bodyStyle;
    private GUIStyle _buttonStyle;
    private GUIStyle _hudStyle;
    private Texture2D _darkTex;
    private Texture2D _accentTex;

    private void Start()
    {
        _started = false;
        _paused = false;
        IsMenuOpen = true;
        Time.timeScale = 0f;

        if (mainDirectionalLight != null)
            _shadowsEnabled = mainDirectionalLight.shadows != LightShadows.None;
        if (postProcessVolume != null)
            _postProcessEnabled = postProcessVolume.enabled;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        IsMenuOpen = false;
        if (_darkTex != null) Destroy(_darkTex);
        if (_accentTex != null) Destroy(_accentTex);
    }

    private void Update()
    {
        float unscaledDt = Time.unscaledDeltaTime;
        if (unscaledDt > 0.0001f)
            _fpsSmoothed = Mathf.Lerp(_fpsSmoothed, 1f / unscaledDt, 0.1f);

        if (Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame && _started)
        {
            SetPaused(!_paused);
        }

        if (Keyboard.current.f1Key.wasPressedThisFrame && _started)
        {
            _showDebug = !_showDebug;
        }
    }

    private void SetPaused(bool pause)
    {
        _paused = pause;
        IsMenuOpen = !_started || _paused;
        Time.timeScale = IsMenuOpen ? 0f : 1f;
    }

    private void InitStyles()
    {
        if (_panelStyle != null) return;

        _darkTex = MakeColorTex(new Color(0.07f, 0.10f, 0.16f, 0.90f));
        _accentTex = MakeColorTex(new Color(0.15f, 0.42f, 0.78f, 0.95f));

        _panelStyle = new GUIStyle(GUI.skin.box)
        {
            normal = { background = _darkTex, textColor = Color.white },
            padding = new RectOffset(18, 18, 16, 16)
        };

        _titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 24,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = Color.white }
        };

        _bodyStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 13,
            wordWrap = true,
            normal = { textColor = new Color(0.86f, 0.91f, 0.97f, 1f) }
        };

        _buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 13,
            fontStyle = FontStyle.Bold,
            normal = { background = _accentTex, textColor = Color.white },
            hover = { background = _accentTex, textColor = Color.yellow }
        };

        _hudStyle = new GUIStyle(GUI.skin.box)
        {
            fontSize = 12,
            alignment = TextAnchor.MiddleLeft,
            padding = new RectOffset(10, 10, 4, 4),
            normal = { background = _darkTex, textColor = Color.white }
        };
    }

    private static Texture2D MakeColorTex(Color c)
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, c);
        tex.Apply();
        return tex;
    }

    private void OnGUI()
    {
        InitStyles();

        if (!_started)
        {
            DrawStartMenu();
            return;
        }

        if (_paused)
        {
            DrawPauseMenu();
            return;
        }

        DrawLiveHUD();
    }

    private void DrawStartMenu()
    {
        float w = 520f, h = 390f;
        Rect box = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
        GUILayout.BeginArea(box, _panelStyle);

        GUILayout.Label("Interactive 3D Car Showroom", _titleStyle);
        GUILayout.Space(4);
        GUILayout.Label("Computer Graphics · Unity 6 URP · Harun Emre Ilhan & Muhammet Cagri Ozatli", _bodyStyle);
        GUILayout.Space(12);

        GUILayout.Label("CONTROLS & INTERACTIONS:", _bodyStyle);
        GUILayout.Label(
            "• [W/A/S/D] + [Arrow Keys] — Walk & look freely around the showroom (Mac friendly)\n" +
            "• [P] — Toggle Perspective / Orthographic Projection\n" +
            "• [C] — Toggle De Casteljau Bezier Camera Tour\n" +
            "• [Left Click] — Raycast pick Car / Shader Sphere / Kiosk / Physics Ball\n" +
            "• [H] — Toggle Custom Blinn-Phong / Hologram Shader\n" +
            "• [V] — Cycle Car Paint Color\n" +
            "• [Space] — Launch Physics Ball (triggers Automatic Glass Door)\n" +
            "• [F1] — Toggle Graphics Debug Panel (FPS, Shadows, Post-Processing)\n" +
            "• [Esc] — Pause / Restart / Quit Menu",
            _bodyStyle
        );

        GUILayout.FlexibleSpace();
        if (GUILayout.Button("ENTER SHOWROOM", _buttonStyle, GUILayout.Height(40)))
        {
            _started = true;
            SetPaused(false);
        }
        GUILayout.EndArea();
    }

    private void DrawPauseMenu()
    {
        float w = 360f, h = 280f;
        Rect box = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
        GUILayout.BeginArea(box, _panelStyle);

        GUILayout.Label("Showroom Paused", _titleStyle);
        GUILayout.Space(14);

        if (GUILayout.Button("Resume", _buttonStyle, GUILayout.Height(36)))
            SetPaused(false);

        GUILayout.Space(8);
        if (GUILayout.Button("Restart Scene", _buttonStyle, GUILayout.Height(36)))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        GUILayout.Space(8);
        if (GUILayout.Button("Quit Application", _buttonStyle, GUILayout.Height(36)))
        {
            Application.Quit();
        }

        GUILayout.Space(12);
        GUILayout.Label("Press [Esc] to resume · [P] Projection · [C] Bezier · [H] Hologram", _bodyStyle);
        GUILayout.EndArea();
    }

    private void DrawLiveHUD()
    {
        // Top status bar
        string shaderLabel = raycaster != null ? (raycaster.IsHologram ? "HologramScanline" : $"Blinn-Phong ({raycaster.CurrentPaintName})") : "Blinn-Phong";
        string projLabel = (Camera.main != null && Camera.main.orthographic) ? "Orthographic" : "Perspective";
        string status = $"Projection: {projLabel}  |  Shader: {shaderLabel}  |  {(raycaster != null ? raycaster.LastInteraction : "")}";
        GUI.Box(new Rect(12, 10, Screen.width - 132, 30), status, _hudStyle);

        if (GUI.Button(new Rect(Screen.width - 110, 10, 98, 30), "MENU [ESC]", _buttonStyle))
            SetPaused(true);

        // [B] Bonus Debug Panel (top-right)
        if (_showDebug)
        {
            Rect dbg = new Rect(Screen.width - 230, 48, 218, 128);
            GUILayout.BeginArea(dbg, _panelStyle);
            GUILayout.Label($"DEBUG [F1]  ·  FPS: {Mathf.RoundToInt(_fpsSmoothed)}", _bodyStyle);
            GUILayout.Space(4);

            if (GUILayout.Button($"Shadows: {(_shadowsEnabled ? "ON" : "OFF")}", _buttonStyle, GUILayout.Height(26)))
            {
                _shadowsEnabled = !_shadowsEnabled;
                if (mainDirectionalLight != null)
                    mainDirectionalLight.shadows = _shadowsEnabled ? LightShadows.Soft : LightShadows.None;
            }
            GUILayout.Space(4);
            if (GUILayout.Button($"Post-Processing: {(_postProcessEnabled ? "ON" : "OFF")}", _buttonStyle, GUILayout.Height(26)))
            {
                _postProcessEnabled = !_postProcessEnabled;
                if (postProcessVolume != null)
                    postProcessVolume.enabled = _postProcessEnabled;
            }
            GUILayout.EndArea();
        }

        // Bottom quick-action bar
        float barW = Mathf.Min(Screen.width - 24f, 760f);
        Rect bottom = new Rect((Screen.width - barW) * 0.5f, Screen.height - 46f, barW, 36f);
        GUILayout.BeginArea(bottom);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("[P] Projection", _buttonStyle, GUILayout.Height(30)) && Camera.main != null)
        {
            Camera.main.orthographic = !Camera.main.orthographic;
            Camera.main.orthographicSize = 3.5f;
        }
        if (GUILayout.Button("[H] Hologram", _buttonStyle, GUILayout.Height(30)) && raycaster != null)
            raycaster.ToggleHologram();
        if (GUILayout.Button("[V] Paint Color", _buttonStyle, GUILayout.Height(30)) && raycaster != null)
            raycaster.CyclePaintColor();
        if (GUILayout.Button("[F1] Debug", _buttonStyle, GUILayout.Height(30)))
            _showDebug = !_showDebug;
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }
}
