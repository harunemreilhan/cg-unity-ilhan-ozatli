using UnityEngine;

/// <summary>
/// Controls the rigged Showroom Guide character patrolling between showroom waypoints
/// and driving the Animator Blend Tree ("Speed" parameter: Idle -> Walk -> Run).
/// </summary>
public class ShowroomGuidePatrol : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Vector3[] waypoints = new Vector3[]
    {
        new Vector3(-4.8f, 0f, -3.2f),
        new Vector3(-4.8f, 0f,  3.6f),
        new Vector3( 4.2f, 0f,  3.6f),
        new Vector3( 4.2f, 0f, -3.2f)
    };
    [SerializeField] private float walkSpeed = 1.4f;
    [SerializeField] private float runSpeed = 2.8f;
    [SerializeField] private float pauseDuration = 2.0f;

    private int _waypointIndex;
    private float _pauseTimer;
    private float _currentBlendSpeed;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        float targetBlend = 0f;
        if (_pauseTimer > 0f)
        {
            _pauseTimer -= Time.deltaTime;
            targetBlend = 0f; // Idle
        }
        else
        {
            Vector3 target = waypoints[_waypointIndex];
            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;
            float dist = toTarget.magnitude;

            if (dist < 0.2f)
            {
                _waypointIndex = (_waypointIndex + 1) % waypoints.Length;
                _pauseTimer = pauseDuration;
            }
            else
            {
                // Run on long stretches (> 3.5m), Walk when approaching waypoint
                bool isRunning = dist > 3.5f;
                float moveSpeed = isRunning ? runSpeed : walkSpeed;
                targetBlend = isRunning ? 1.0f : 0.5f;

                Vector3 dir = toTarget.normalized;
                transform.position += dir * (moveSpeed * Time.deltaTime);

                Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 6f);
            }
        }

        _currentBlendSpeed = Mathf.Lerp(_currentBlendSpeed, targetBlend, Time.deltaTime * 5f);
        if (animator != null)
        {
            animator.SetFloat("Speed", _currentBlendSpeed);
        }
    }
}
