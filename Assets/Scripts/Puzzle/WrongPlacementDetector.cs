
using System.Collections.Generic;
using UnityEngine;

public class WrongPlacementDetector : MonoBehaviour
{
    [Header("Socket")]
    [SerializeField] private PuzzleShape acceptedShape;

    [Header("Feedback")]
    [SerializeField] private PuzzleFeedbackUI feedbackUI;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip wrongClip;

    private readonly HashSet<PuzzleObject> reportedObjects =
        new HashSet<PuzzleObject>();

    private void OnTriggerStay(Collider other)
    {
        PuzzleObject puzzleObject =
            other.GetComponentInParent<PuzzleObject>();

        if (puzzleObject == null)
            return;

        if (puzzleObject.IsPlaced ||
            puzzleObject.Shape == acceptedShape)
            return;

        Rigidbody objectRb = puzzleObject.GetComponent<Rigidbody>();

        // Only report a dropped object, not one still being held.
        if (objectRb == null || objectRb.isKinematic)
            return;

        // Prevent repeated audio/message every physics frame.
        if (!reportedObjects.Add(puzzleObject))
            return;

        if (feedbackUI != null)
            feedbackUI.ShowMessage("Incorrect Shape! Try Again.");

        if (audioSource != null && wrongClip != null)
            audioSource.PlayOneShot(wrongClip);

        Debug.Log("Incorrect placement at " + acceptedShape + " socket.");
    }

    private void OnTriggerExit(Collider other)
    {
        PuzzleObject puzzleObject =
            other.GetComponentInParent<PuzzleObject>();

        if (puzzleObject != null)
            reportedObjects.Remove(puzzleObject);
    }
}
