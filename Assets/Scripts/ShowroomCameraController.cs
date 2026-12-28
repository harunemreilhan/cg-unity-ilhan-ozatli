using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// Camera with two modes:
/// - Free walk: WASD moves, arrow keys or right mouse drag look around.
/// - Bezier tour [C]: the camera follows the Bezier rail and looks at the car.
/// [P] switches between perspective and orthographic projection.
/// </summary>
public class ShowroomCameraController : MonoBehaviour
{
    [Header("Bezier tour")]
    [SerializeField] private Transform target;
    [SerializeField] private BezierCurve cameraRail;
    [SerializeField] private float railSpeed = 0.1f;
    [SerializeField] private float lookSpeed = 5f;

    [Header("Free walk")]
    [SerializeField] private float walkSpeed = 4.5f;
    [SerializeField] private float eyeHeight = 1.85f;
    [SerializeField] private float arrowTurnSpeed = 75f;
    [SerializeField] private float lookSensitivity = 0.18f;

    [Header("Projection")]
    [SerializeField] private float orthoSize = 3.5f;

    private Camera cam;
    private bool onRail;
    private float railTime;
    private float yaw;   // look left / right, in degrees
    private float pitch; // look up / down, in degrees

    private void Start()
    {
        cam = GetComponent<Camera>();
        ReadAnglesFromCamera();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || ShowroomUIManager.IsMenuOpen) return;

        if (keyboard.pKey.wasPressedThisFrame) ToggleProjection();
        if (keyboard.cKey.wasPressedThisFrame) SetRailMode(!onRail);

        if (onRail) FollowRail();
        else FreeWalk(keyboard);
    }

    public void ToggleProjection()
    {
        cam.orthographic = !cam.orthographic;
        cam.orthographicSize = orthoSize;
    }

    private void SetRailMode(bool active)
    {
        onRail = active;
        if (!onRail) ReadAnglesFromCamera(); // continue looking where the tour stopped
    }

    private void FollowRail()
    {
        // PingPong moves t from 0 to 1 and back, so the tour never jumps
        railTime += railSpeed * Time.deltaTime;
        transform.position = cameraRail.EvaluateWorld(Mathf.PingPong(railTime, 1f));

        // Rotate smoothly towards the car
        Quaternion lookAtCar = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookAtCar, lookSpeed * Time.deltaTime);
    }

    private void FreeWalk(Keyboard keyboard)
    {
        // 1. Look: arrow keys (trackpad friendly) or right mouse drag
        yaw += Axis(keyboard.leftArrowKey, keyboard.rightArrowKey) * arrowTurnSpeed * Time.deltaTime;
        pitch += Axis(keyboard.upArrowKey, keyboard.downArrowKey) * arrowTurnSpeed * Time.deltaTime;

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.rightButton.isPressed)
        {
            Vector2 drag = mouse.delta.ReadValue();
            yaw += drag.x * lookSensitivity;
            pitch -= drag.y * lookSensitivity;
        }
        pitch = Mathf.Clamp(pitch, -50f, 60f);

        // Yaw around the world Y axis combined with pitch around the local X axis
        Quaternion look = Quaternion.AngleAxis(yaw, Vector3.up) * Quaternion.AngleAxis(pitch, Vector3.right);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, 14f * Time.deltaTime);

        // 2. Move: only the yaw is used, so looking up or down does not change the walk
        Vector3 input = new Vector3(Axis(keyboard.aKey, keyboard.dKey), 0f, Axis(keyboard.sKey, keyboard.wKey));
        Vector3 direction = Quaternion.AngleAxis(yaw, Vector3.up) * input.normalized;
        Vector3 position = transform.position + direction * (walkSpeed * Time.deltaTime);

        // Stay inside the showroom and the plaza, and return to eye height after the tour
        position.x = Mathf.Clamp(position.x, -7.2f, 17.5f);
        position.z = Mathf.Clamp(position.z, -7.2f, 7.2f);
        position.y = Mathf.Lerp(position.y, eyeHeight, 6f * Time.deltaTime);
        transform.position = position;
    }

    private void ReadAnglesFromCamera()
    {
        yaw = transform.eulerAngles.y;
        pitch = Mathf.DeltaAngle(0f, transform.eulerAngles.x); // converts 350 degrees to -10
    }

    // -1, 0 or +1 depending on which of the two keys is held down
    private static float Axis(KeyControl negative, KeyControl positive)
    {
        return positive.ReadValue() - negative.ReadValue();
    }
}
