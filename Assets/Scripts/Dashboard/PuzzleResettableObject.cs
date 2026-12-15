
using UnityEngine;

public class PuzzleResettableObject : MonoBehaviour
{
    [Header("Interaction Components")]
    [SerializeField] private Behaviour[] interactionComponents;

    private Rigidbody rb;

    private Transform originalParent;
    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private bool originalKinematic;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        originalParent = transform.parent;
        originalPosition = transform.position;
        originalRotation = transform.rotation;

        if (rb != null)
            originalKinematic = rb.isKinematic;
    }

    public void ResetToStart()
    {
        // Temporarily disable interactions.
        foreach (Behaviour component in interactionComponents)
        {
            if (component != null)
                component.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        // Restore original hierarchy and transform.
        transform.SetParent(originalParent);
        transform.position = originalPosition;
        transform.rotation = originalRotation;

        if (rb != null)
        {
            rb.position = originalPosition;
            rb.rotation = originalRotation;

            rb.isKinematic = originalKinematic;
        }

        // Enable interactions again.
        foreach (Behaviour component in interactionComponents)
        {
            if (component != null)
                component.enabled = true;
        }
    }
}
