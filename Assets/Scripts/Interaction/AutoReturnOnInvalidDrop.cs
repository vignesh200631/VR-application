
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AutoReturnOnInvalidDrop : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private BoxCollider placementZone;

    [Header("Return Settings")]
    [SerializeField] private float returnDelay = 1.5f;
    [SerializeField] private float returnDuration = 0.5f;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private bool wasKinematic;
    private bool isPlaced;
    private bool isReturning;

    private Coroutine monitorCoroutine;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        originalPosition = transform.position;
        originalRotation = transform.rotation;

        wasKinematic = rb.isKinematic;
    }

    private void FixedUpdate()
    {
        if (isReturning || isPlaced)
            return;

        // Detect when Meta grabs the object.
        if (rb.isKinematic)
        {
            wasKinematic = true;
            return;
        }

        // Detect when Meta releases the object.
        if (wasKinematic)
        {
            wasKinematic = false;

            if (monitorCoroutine != null)
                StopCoroutine(monitorCoroutine);

            monitorCoroutine = StartCoroutine(MonitorObject());
        }
    }

    private IEnumerator MonitorObject()
    {
        float outsideTimer = 0f;

        while (!rb.isKinematic && !isPlaced)
        {
            if (IsInsidePlacementZone())
            {
                // Object is inside. Keep monitoring in case it rolls out.
                outsideTimer = 0f;
            }
            else
            {
                // Object is outside the zone.
                outsideTimer += Time.fixedDeltaTime;

                if (outsideTimer >= returnDelay)
                    break;
            }

            yield return new WaitForFixedUpdate();
        }

        // Object was grabbed again or successfully placed.
        if (rb.isKinematic || isPlaced)
        {
            monitorCoroutine = null;
            yield break;
        }

        yield return StartCoroutine(ReturnToOriginalPosition());

        monitorCoroutine = null;
    }

    private bool IsInsidePlacementZone()
    {
        if (placementZone == null)
            return false;

        Vector3 localPosition =
            placementZone.transform.InverseTransformPoint(transform.position);

        Vector3 center = placementZone.center;
        Vector3 halfSize = placementZone.size * 0.5f;

        return Mathf.Abs(localPosition.x - center.x) <= halfSize.x &&
               Mathf.Abs(localPosition.y - center.y) <= halfSize.y &&
               Mathf.Abs(localPosition.z - center.z) <= halfSize.z;
    }

    private IEnumerator ReturnToOriginalPosition()
    {
        isReturning = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;

        float elapsed = 0f;

        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / returnDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(
                startPosition, originalPosition, t);

            transform.rotation = Quaternion.Slerp(
                startRotation, originalRotation, t);

            yield return null;
        }

        transform.position = originalPosition;
        transform.rotation = originalRotation;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = false;

        wasKinematic = false;
        isReturning = false;
    }

    public void MarkPlaced()
    {
        isPlaced = true;

        if (monitorCoroutine != null)
        {
            StopCoroutine(monitorCoroutine);
            monitorCoroutine = null;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
