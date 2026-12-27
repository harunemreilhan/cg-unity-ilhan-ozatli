using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Interactive showroom camera (Mac trackpad & mouse friendly):
/// - Free Walk: [W/A/S/D] move + [Arrow Keys] or [Right-Click Drag] look around
/// - Bezier Cinematic Tour: [C] key follows custom De Casteljau BezierCurve
/// - Perspective <-> Orthographic toggle: [P] key at runtime
/// - Smooth Quaternion.LookRotation + Quaternion.Slerp target tracking
/// </summary>
public class ShowroomCameraController : MonoBehaviour
{
    [Header("Target & Bezier Rail")]
    [SerializeField] private Transform target;
    [SerializeField] private BezierCurve cameraRail;
    [SerializeField] private float lookSpeed = 5f;
    [SerializeField] private float orthoSize = 3.8f;
    [SerializeField] private float railSpeed = 0.08f;

    [Header("Free Walk (WASD + Arrow Keys / Right-Click)")]
    [SerializeField] private float walkSpeed = 4.5f;
    [SerializeField] private float arrowTurnSpeed = 75f;
    [SerializeField] private float lookSensitivity = 0.18f;
    [SerializeField] private float minY = 1.2f;
    [SerializeField] private float maxY = 4.0f;

    private bool followRail = false;
    private bool freeWalkActive = false;
    private float railT = 0f;
    private float yaw;
    private float pitch;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        Vector3 euler = transform.eulerAngles;
        yaw = euler.y;
        pitch = euler.x > 180f ? euler.x - 360f : euler.x;
        // Start in Free Walk mode outside the showroom so user walks straight through the automatic glass door!
        freeWalkActive = true;
    }

    void Update()
    {
        if (ShowroomUIManager.IsMenuOpen) return;

        float dt = Time.deltaTime;

        if (Keyboard.current != null)
        {
            // [P] Perspective <-> Orthographic projection switch
            if (Keyboard.current.pKey.wasPressedThisFrame)
            {
                cam.orthographic = !cam.orthographic;
                cam.orthographicSize = orthoSize;
            }

            // [C] Toggle De Casteljau Bezier cinematic camera rail
            if (Keyboard.current.cKey.wasPressedThisFrame)
            {
                followRail = !followRail;
                freeWalkActive = !followRail;
                if (freeWalkActive)
                {
                    Vector3 pos = transform.position;
                    pos.y = 1.85f;
                    transform.position = pos;
                    Vector3 euler = transform.eulerAngles;
                    yaw = euler.y;
                    pitch = Mathf.Clamp(euler.x > 180f ? euler.x - 360f : euler.x, -30f, 30f);
                }
            }

            // [W/A/S/D] Free walk movement inside showroom bounds
            Vector3 move = Vector3.zero;
            if (Keyboard.current.wKey.isPressed) move += transform.forward;
            if (Keyboard.current.sKey.isPressed) move -= transform.forward;
            if (Keyboard.current.dKey.isPressed) move += transform.right;
            if (Keyboard.current.aKey.isPressed) move -= transform.right;

            if (move.sqrMagnitude > 0.001f)
            {
                followRail = false;
                freeWalkActive = true;
                move.y = 0f;
                Vector3 nextPos = transform.position + move.normalized * (walkSpeed * dt);
                nextPos.x = Mathf.Clamp(nextPos.x, -7.2f, 17.5f);
                nextPos.z = Mathf.Clamp(nextPos.z, -7.2f, 7.2f);
                nextPos.y = Mathf.Lerp(transform.position.y, 1.85f, dt * 6f);
                transform.position = nextPos;
            }

            // [Arrow Keys] MacBook trackpad-friendly look around (Quaternion yaw * pitch)
            float keyYaw = 0f;
            float keyPitch = 0f;
            if (Keyboard.current.leftArrowKey.isPressed)  keyYaw -= 1f;
            if (Keyboard.current.rightArrowKey.isPressed) keyYaw += 1f;
            if (Keyboard.current.upArrowKey.isPressed)    keyPitch -= 1f;
            if (Keyboard.current.downArrowKey.isPressed)  keyPitch += 1f;

            if (Mathf.Abs(keyYaw) > 0.01f || Mathf.Abs(keyPitch) > 0.01f)
            {
                followRail = false;
                freeWalkActive = true;
                yaw += keyYaw * arrowTurnSpeed * dt;
                pitch = Mathf.Clamp(pitch + keyPitch * arrowTurnSpeed * 0.7f * dt, -50f, 60f);
                ApplyQuaternionLook(dt);
            }
        }

        // Optional Right-Click drag for mouse users
        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            followRail = false;
            freeWalkActive = true;
            Vector2 delta = Mouse.current.delta.ReadValue();
            yaw += delta.x * lookSensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * lookSensitivity, -50f, 60f);
            ApplyQuaternionLook(dt);
        }

        // Bezier rail motion
        if (followRail && cameraRail != null)
        {
            railT = (railT + railSpeed * dt) % 1f;
            transform.position = cameraRail.EvaluateWorld(railT);
        }

        // Smoothly look at target when on rail or initial showcase view
        if (!freeWalkActive && target != null)
        {
            Vector3 direction = target.position - transform.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, dt * lookSpeed);
                Vector3 euler = transform.eulerAngles;
                yaw = euler.y;
                pitch = euler.x > 180f ? euler.x - 360f : euler.x;
            }
        }
    }

    private void ApplyQuaternionLook(float dt)
    {
        Quaternion lookRot = Quaternion.AngleAxis(yaw, Vector3.up) * Quaternion.AngleAxis(pitch, Vector3.right);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, dt * 14f);
    }
}
