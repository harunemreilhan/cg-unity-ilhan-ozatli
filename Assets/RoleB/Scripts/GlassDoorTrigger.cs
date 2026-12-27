using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class GlassDoorTrigger : MonoBehaviour
{
    public Animator doorAnimator;
    private readonly HashSet<Collider> visitors = new();

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody == null) return;

        visitors.Add(other);

        if (doorAnimator != null)
            doorAnimator.SetBool("IsOpen", true);
    }

    private void OnTriggerExit(Collider other)
    {
        visitors.Remove(other);

        if (doorAnimator != null && visitors.Count == 0)
            doorAnimator.SetBool("IsOpen", false);
    }

    private void OnDisable()
    {
        visitors.Clear();

        if (doorAnimator != null)
            doorAnimator.SetBool("IsOpen", false);
    }
}