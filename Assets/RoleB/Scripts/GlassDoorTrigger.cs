using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class GlassDoorTrigger : MonoBehaviour
{
    public Animator doorAnimator;
    public AudioSource doorAudio;
    public AudioClip openSound;
    public AudioClip closeSound;
    private readonly HashSet<Collider> visitors = new();

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody == null) return;

        bool wasClosed = visitors.Count == 0;
        visitors.Add(other);

        if (wasClosed && doorAudio != null && openSound != null)
            doorAudio.PlayOneShot(openSound);

        if (doorAnimator != null)
            doorAnimator.SetBool("IsOpen", true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!visitors.Remove(other)) return;

        if (visitors.Count == 0 && doorAudio != null && closeSound != null)
            doorAudio.PlayOneShot(closeSound);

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
