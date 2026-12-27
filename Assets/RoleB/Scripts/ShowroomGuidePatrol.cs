using UnityEngine;

[RequireComponent(typeof(Animator))]
public class ShowroomGuidePatrol : MonoBehaviour
{
    private Animator animator;
    private Vector3[] points;
    private int targetIndex = 1;
    private float waitTime = 2f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false;

        Vector3 start = transform.position;
        points = new Vector3[]
        {
            start,
            start + new Vector3(0, 0, 6),
            start + new Vector3(-6, 0, 6),
            start + new Vector3(-6, 0, 0)
        };
    }

    private void Update()
    {
        if (waitTime > 0f)
        {
            waitTime -= Time.deltaTime;
            animator.SetFloat("Speed", 0f, 0.2f, Time.deltaTime);
            return;
        }

        bool running = targetIndex % 2 == 0;
        float moveSpeed = running ? 2.4f : 1.2f;

        Vector3 direction = points[targetIndex] - transform.position;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, rotation, 360f * Time.deltaTime);
        }

        transform.position = Vector3.MoveTowards(
            transform.position, points[targetIndex],
            moveSpeed * Time.deltaTime);

        animator.SetFloat("Speed", running ? 2f : 1f,
            0.2f, Time.deltaTime);

        if (Vector3.Distance(transform.position, points[targetIndex]) < 0.05f)
        {
            targetIndex = (targetIndex + 1) % points.Length;
            waitTime = 2f;
        }
    }
}
