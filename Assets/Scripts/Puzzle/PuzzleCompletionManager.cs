
using System.Collections.Generic;
using UnityEngine;

public class PuzzleCompletionManager : MonoBehaviour
{
    [Header("Puzzle Settings")]
    [SerializeField] private int totalSockets = 3;

    [Header("Door Animation")]
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private string openTrigger = "Open";

    [Header("Completion UI")]
    [SerializeField] private PuzzleFeedbackUI feedbackUI;

    private readonly HashSet<PuzzleSocketFeedback> completedSockets =
        new HashSet<PuzzleSocketFeedback>();

    private bool puzzleCompleted;

    public void RegisterSocketCompleted(PuzzleSocketFeedback socket)
    {
        if (puzzleCompleted || socket == null)
            return;

        // Prevent counting the same socket twice.
        if (!completedSockets.Add(socket))
            return;

        Debug.Log(
            "Puzzle Progress: " +
            completedSockets.Count + "/" + totalSockets
        );

        if (completedSockets.Count >= totalSockets)
        {
            CompletePuzzle();
        }
    }

    private void CompletePuzzle()
    {
        if (puzzleCompleted)
            return;

        puzzleCompleted = true;

        Debug.Log("ALL PUZZLES COMPLETED!");

        // Open the door.
        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger(openTrigger);
        }
        else
        {
            Debug.LogError("Door Animator is not assigned!");
        }

        // Display completion message.
        if (feedbackUI != null)
        {
            feedbackUI.ShowMessage("TASK COMPLETED!");
        }
    }
}
