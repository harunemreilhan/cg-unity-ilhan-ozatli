using UnityEngine;

/// <summary>
/// The guide walks from waypoint to waypoint and waits at each one.
/// The Animator parameter "Speed" is the real speed in m/s. The blend tree uses it to
/// mix Idle (0) -> Walk (1.65) -> Run (3.6), so the feet match the movement.
/// </summary>
public class ShowroomGuidePatrol : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Vector3[] waypoints;
    [SerializeField] private float walkSpeed = 1.65f;    // speed of the feet in the walk clip
    [SerializeField] private float runSpeed = 3.6f;      // speed of the feet in the run clip
    [SerializeField] private float acceleration = 3f;
    [SerializeField] private float runDistance = 3.5f;   // farther away than this: run
    [SerializeField] private float arriveDistance = 0.4f;
    [SerializeField] private float pauseDuration = 2f;

    private int waypointIndex;
    private float pauseTimer;
    private float speed;

    private void Update()
    {
        Vector3 toWaypoint = waypoints[waypointIndex] - transform.position;
        toWaypoint.y = 0f;
        float distance = toWaypoint.magnitude;

        // 1. Choose the target speed
        float targetSpeed;
        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.deltaTime;
            targetSpeed = 0f;
        }
        else if (distance < arriveDistance)
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
            pauseTimer = pauseDuration;
            targetSpeed = 0f;
        }
        else
        {
            targetSpeed = distance > runDistance ? runSpeed : walkSpeed;

            // Turn smoothly towards the waypoint
            Quaternion look = Quaternion.LookRotation(toWaypoint);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, 5f * Time.deltaTime);
        }

        // 2. Change the speed gradually and move forward
        speed = Mathf.MoveTowards(speed, targetSpeed, acceleration * Time.deltaTime);
        transform.position += transform.forward * (speed * Time.deltaTime);

        // 3. The blend tree picks the matching animation
        animator.SetFloat("Speed", speed);
    }
}
