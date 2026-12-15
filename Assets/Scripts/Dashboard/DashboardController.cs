
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class DashboardController : MonoBehaviour
{
    [Header("Dashboard UI")]
    [SerializeField] private TMP_Text objectsRemainingText;
    [SerializeField] private TMP_Text timerText;

    [Header("Puzzle References")]
    [SerializeField] private PuzzleResettableObject[] puzzleObjects;
    [SerializeField] private PuzzleSocketReset[] puzzleSockets;

    private int objectsPlaced;
    private float elapsedTime;
    private Coroutine timerCoroutine;

    private int TotalObjects => puzzleObjects.Length;

    private void Start()
    {
        ResetTask();
    }

    private IEnumerator TimerRoutine()
    {
        while (true)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();

            yield return new WaitForSeconds(0.1f);
        }
    }

    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void UpdateCountDisplay()
    {
        int remaining = TotalObjects - objectsPlaced;

        objectsRemainingText.text = remaining.ToString();
    }

    // Call this ONLY after a correct socket placement.
    public void RegisterCorrectPlacement()
    {
        if (objectsPlaced >= TotalObjects)
            return;

        objectsPlaced++;

        UpdateCountDisplay();

        Debug.Log("Correct placement! Remaining: " +
                  (TotalObjects - objectsPlaced));
    }

    // Reset all puzzle progress.
    public void ResetTask()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
        }

        elapsedTime = 0f;
        objectsPlaced = 0;

        foreach (PuzzleResettableObject puzzleObject in puzzleObjects)
        {
            if (puzzleObject != null)
                puzzleObject.ResetToStart();
        }

        foreach (PuzzleSocketReset socket in puzzleSockets)
        {
            if (socket != null)
                socket.ResetSocket();
        }

        UpdateCountDisplay();
        UpdateTimerDisplay();

        timerCoroutine = StartCoroutine(TimerRoutine());

        Debug.Log("Puzzle task reset.");
    }

    // Reload the current scene.
    public void RestartTask()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
