using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Interactive showroom camera supporting:
/// - Free Walk mode: WASD movement + Right-Click mouse look (Unity Input System)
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
    [SerializeField] private float orthoSize = 3.5f;
    [SerializeField] private float railSpeed = 0.1f;

    [Header("Free Walk (WASD + Right-Click Look)")]
    [SerializeField] private float walkSpeed = 4.5f;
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
    }

    void Update()
    {
        if (ShowroomUIManager.IsMenuOpen) return;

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
                if (followRail) freeWalkActive = false;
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
                Vector3 nextPos = transform.position + move.normalized * (walkSpeed * Time.deltaTime);
                nextPos.x = Mathf.Clamp(nextPos.x, -7.2f, 7.2f);
                nextPos.z = Mathf.Clamp(nextPos.z, -7.2f, 7.2f);
                nextPos.y = Mathf.Clamp(nextPos.y, minY, maxY);
                transform.position = nextPos;
            }
        }

        // Right-click mouse drag to look around freely (Quaternion yaw * pitch, no gimbal lock)
        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            followRail = false;
            freeWalkActive = true;
            Vector2 delta = Mouse.current.delta.ReadValue();
            yaw += delta.x * lookSensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * lookSensitivity, -55f, 65f);
            Quaternion lookRot = Quaternion.AngleAxis(yaw, Vector3.up) * Quaternion.AngleAxis(pitch, Vector3.right);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * 14f);
        }

        // Bezier rail motion
        if (followRail && cameraRail != null)
        {
            railT = (railT + railSpeed * Time.deltaTime) % 1f;
            transform.position = cameraRail.EvaluateWorld(railT);
        }

        // Smoothly look at target when on rail or before manual free-walk look
        if (!freeWalkActive && target != null)
        {
            Vector3 direction = target.position - transform.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * lookSpeed);
                Vector3 euler = transform.eulerAngles;
                yaw = euler.y;
                pitch = euler.x > 180f ? euler.x - 360f : euler.x;
            }
        }
    }
}
