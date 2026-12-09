using UnityEngine;
using UnityEngine.InputSystem;

public class ShowroomCameraController : MonoBehaviour
{
    [SerializeField] private Transform target;        // Inspector'dan CarRoot'u bağla
    [SerializeField] private float lookSpeed = 5f;
    [SerializeField] private float orthoSize = 3.5f;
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

        if (target != null)
        {
            Vector3 direction = target.position - transform.position;
            Quaternion targetRot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * lookSpeed);
        }
    }
}
