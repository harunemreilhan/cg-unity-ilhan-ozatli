using UnityEngine;

/// <summary>
/// Transform hierarchy: Turntable -> CarRoot -> WheelHub -> wheel.
/// Every object only changes its LOCAL rotation; the parents carry it along in world space.
/// </summary>
public class TurntableController : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 15f; // degrees per second
    [SerializeField] private float steerAngle = 20f;
    [SerializeField] private Transform floatingBadge;   // the paint sample sphere

    private Transform leftHub;
    private Transform rightHub;
    private Vector3 badgeStartPosition;
    private Vector3 badgeStartScale;

    private void Start()
    {
        badgeStartPosition = floatingBadge.localPosition;
        badgeStartScale = floatingBadge.localScale;

        leftHub = CreateWheelHub("wheel_fl", "tire.002");
        rightHub = CreateWheelHub("wheel_fr", "tire.003");
    }

    private void Update()
    {
        // Turntable: rotate a little every frame. deltaTime makes it independent of the FPS.
        transform.localRotation *= Quaternion.AngleAxis(rotationSpeed * Time.deltaTime, Vector3.up);

        // Front wheels: steer left and right relative to the car (local space).
        float wave = Mathf.Sin(Time.time);
        Quaternion steering = Quaternion.AngleAxis(wave * steerAngle, Vector3.up);
        leftHub.localRotation = steering;
        rightHub.localRotation = steering;

        // Badge: move + rotate + scale every frame.
        float pulse = Mathf.Sin(Time.time * 2f);
        floatingBadge.localPosition = badgeStartPosition + Vector3.up * (pulse * 0.1f);
        floatingBadge.localRotation *= Quaternion.AngleAxis(45f * Time.deltaTime, Vector3.up);
        floatingBadge.localScale = badgeStartScale * (1f + pulse * 0.08f);
    }

    // The wheels in the car model do not have their pivot in the wheel center, so rotating
    // them directly would swing them around the car. We put an empty hub at the center of the
    // tire and make the wheel its child: rotating the hub now turns the wheel in place.
    private Transform CreateWheelHub(string wheelName, string tireName)
    {
        Transform carRoot = transform.Find("CarRoot");
        Transform wheel = carRoot.Find("Supercar/" + wheelName);
        Vector3 wheelCenter = wheel.Find(tireName).GetComponent<Renderer>().bounds.center;

        Transform hub = new GameObject("WheelHub_" + wheelName).transform;
        hub.SetParent(carRoot, false);
        hub.position = wheelCenter;
        wheel.SetParent(hub, true); // true = keep the world position
        return hub;
    }
}
