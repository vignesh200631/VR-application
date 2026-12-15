
using UnityEngine;

public class PuzzleSocketReset : MonoBehaviour
{
    [Header("Socket Visual")]
    [SerializeField] private Renderer socketRenderer;

    [Header("Original Color")]
    [SerializeField] private Color originalColor = Color.white;

    [Header("Socket Interaction Components")]
    [SerializeField] private Behaviour[] socketComponents;

    private Material socketMaterial;

    private void Awake()
    {
        if (socketRenderer != null)
        {
            socketMaterial = socketRenderer.material;
            originalColor = socketMaterial.color;
        }
    }

    public void ResetSocket()
    {
        // Restore socket color.
        if (socketMaterial != null)
        {
            socketMaterial.color = originalColor;
        }

        // Refresh socket interaction components.
        foreach (Behaviour component in socketComponents)
        {
            if (component == null)
                continue;

            component.enabled = false;
            component.enabled = true;
        }
    }
}
