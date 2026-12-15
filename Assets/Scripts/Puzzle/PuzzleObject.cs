
using System.Collections;
using UnityEngine;

public enum PuzzleShape
{
    Cube,
    Sphere,
    Cylinder
}

public class PuzzleObject : MonoBehaviour
{
    [Header("Shape")]
    [SerializeField] private PuzzleShape shape;

    [Header("Components to disable after placement")]
    [SerializeField] private Behaviour[] interactionComponents;

    [Header("Placement")]
    [SerializeField] private float lockDelay = 0.75f;

    private Rigidbody rb;
    private AutoReturnOnInvalidDrop autoReturn;

    public PuzzleShape Shape => shape;
    public bool IsPlaced { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        autoReturn = GetComponent<AutoReturnOnInvalidDrop>();
    }

    public void LockInPlace()
    {
        if (IsPlaced)
            return;

        StartCoroutine(LockAfterSnap());
    }

    private IEnumerator LockAfterSnap()
    {
        // Allow Meta's snap movement to finish.
        yield return new WaitForSeconds(lockDelay);

        if (IsPlaced)
            yield break;

        IsPlaced = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        if (autoReturn != null)
            autoReturn.MarkPlaced();

        foreach (Behaviour component in interactionComponents)
        {
            if (component != null)
                component.enabled = false;
        }
    }
}
