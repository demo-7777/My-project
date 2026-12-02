using UnityEngine;

public class FlipPanel : MonoBehaviour
{
    public enum PanelColor
    {
        Blue,
        Red
    }

    public PanelColor panelColor;

    public Collider platformCollider;
    public Renderer platformRenderer;

    private void Start()
    {
        FlipPanelManager.Instance.RegisterPanel(this);
        SetState(FlipPanelManager.Instance.blueActive);
    }

    private void OnDestroy()
    {
        if (FlipPanelManager.Instance != null)
            FlipPanelManager.Instance.UnregisterPanel(this);
    }

    public void SetState(bool blueActive)
    {
        bool shouldBeActive =
            (panelColor == PanelColor.Blue && blueActive) ||
            (panelColor == PanelColor.Red && !blueActive);

        platformCollider.enabled = shouldBeActive;
        platformRenderer.enabled = shouldBeActive;
    }
}