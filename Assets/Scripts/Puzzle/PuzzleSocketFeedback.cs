
using UnityEngine;

public class PuzzleSocketFeedback : MonoBehaviour
{
    [Header("Socket")]
    [SerializeField] private PuzzleShape acceptedShape;
    [SerializeField] private PuzzleObject acceptedObject;

    [Header("Visual")]
    [SerializeField] private Renderer socketRenderer;
    [SerializeField] private Color successColor = Color.green;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip successClip;

    [Header("UI")]
    [SerializeField] private PuzzleFeedbackUI feedbackUI;

    [Header("Puzzle Completion")]
    [SerializeField] private PuzzleCompletionManager completionManager;


    private bool completed;

    // Called by Meta's InteractableUnityEventWrapper.
    public void OnCorrectSnap()
    {
        if (completed)
            return;

        if (acceptedObject == null ||
            acceptedObject.Shape != acceptedShape)
        {
            Debug.LogError("Socket object configuration is incorrect: " + name);
            return;
        }

        completed = true;

        // Lock the correctly snapped object.
        acceptedObject.LockInPlace();

        // Change socket material to green.
        if (socketRenderer != null)
            socketRenderer.material.color = successColor;

        // Play success sound.
        if (audioSource != null && successClip != null)
            audioSource.PlayOneShot(successClip);

        if (feedbackUI != null)
            feedbackUI.ShowMessage("Correct Placement!");
        
        // Register this successfully completed socket.
        completionManager?.RegisterSocketCompleted(this);
    }
}
