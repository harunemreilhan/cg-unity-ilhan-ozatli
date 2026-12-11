using UnityEngine;
using UnityEngine.InputSystem;

public class ShowroomCameraController : MonoBehaviour
{
    [SerializeField] private Transform target;    
    [SerializeField] private float lookSpeed = 5f;
    [SerializeField] private float orthoSize = 3.5f;
    [SerializeField] private BezierCurve cameraRail;
    [SerializeField] private float railSpeed = 0.1f;
    private bool followRail = false; 
    private float railT = 0f;
    private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
	    {
	        cam.orthographic = !cam.orthographic;
            cam.orthographicSize = orthoSize;
	    }

        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            followRail = !followRail;
        }

        if (followRail && cameraRail != null)
        {
            railT = (railT + railSpeed * Time.deltaTime) % 1f;
            transform.position = cameraRail.EvaluateWorld(railT);
        }

        if (target != null)
        {
            Vector3 direction = target.position - transform.position;
            Quaternion targetRot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * lookSpeed);
        }
    }
}
