using System.Collections.Generic;
using UnityEngine;

public class FlipPanelManager : MonoBehaviour
{
    public static FlipPanelManager Instance;

    private readonly List<FlipPanel> panels = new List<FlipPanel>();

    public bool blueActive = true;

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterPanel(FlipPanel panel)
    {
        if (!panels.Contains(panel))
            panels.Add(panel);
    }

    public void UnregisterPanel(FlipPanel panel)
    {
        panels.Remove(panel);
    }

    public void FlipAll()
    {
        blueActive = !blueActive;

        foreach (FlipPanel panel in panels)
        {
            panel.SetState(blueActive);
        }
    }
}
