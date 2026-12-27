using UnityEngine;

public class TurntableController : MonoBehaviour
{
        [SerializeField] private float rotationSpeed = 15f;
        [SerializeField] private Transform wheelHub;
        [SerializeField] private Transform wheelMesh;
        [SerializeField] private Transform floatingBadge;
        private Vector3 badgeStartPos;
        private Vector3 badgeStartScale;
            
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (floatingBadge != null)
        {
            badgeStartPos = floatingBadge.localPosition;
            badgeStartScale = floatingBadge.localScale;
        }



    }

    // Update is called once per frame
    void Update()
    {
        float dt = Time.deltaTime;
        Quaternion delta = Quaternion.AngleAxis(rotationSpeed * dt, Vector3.up);
        transform.localRotation *= delta;

        if (wheelHub != null)
        {
            float steerAngle = Mathf.Sin(Time.time) * 25f;
            wheelHub.localRotation = Quaternion.AngleAxis(steerAngle, Vector3.up);
        }

        if (wheelMesh != null)
        {
            wheelMesh.localRotation *= Quaternion.AngleAxis(90f * dt, Vector3.right);
        }

        if (floatingBadge != null)
            {
                float wave = Mathf.Sin(Time.time * 2f);

                // Move
                floatingBadge.localPosition = badgeStartPos + new Vector3(0f, wave * 0.1f, 0f);

                // Rotate
                floatingBadge.localRotation *= Quaternion.AngleAxis(45f * dt, Vector3.up);

                // Scale
                floatingBadge.localScale = badgeStartScale * (1f + wave * 0.08f);
            }
    }
}
