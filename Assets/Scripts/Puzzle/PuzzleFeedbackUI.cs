
using System.Collections;
using TMPro;
using UnityEngine;

public class PuzzleFeedbackUI : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float messageDuration = 2f;

    private Coroutine messageCoroutine;

    private void Start()
    {
        if (messageText != null)
            messageText.text = "";
    }

    public void ShowMessage(string message)
    {
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        messageCoroutine = StartCoroutine(DisplayMessage(message));
    }

    private IEnumerator DisplayMessage(string message)
    {
        messageText.text = message;
        messageText.gameObject.SetActive(true);

        yield return new WaitForSeconds(messageDuration);

        messageText.text = "";

        messageCoroutine = null;
    }
}
