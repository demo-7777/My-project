using UnityEngine;

public class MultiCameraManager : MonoBehaviour
{
    public Camera mainCamera; // ref to main camera
    public Camera mapCamera; // ref to minimap camera
    void Start()
    {
        SwitchToMainCamera(); // default to the main camera
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab)) {                 // If tab is pressed, toggle minimap view
            if (mainCamera.enabled) { SwitchToMapCamera(); } // Switch to minimap camera
            else { SwitchToMainCamera(); }                   // switch to main camera
        }
    }

    void SwitchToMainCamera() {
        mainCamera.enabled = true;
        mapCamera.enabled = false;
    }

    void SwitchToMapCamera() {
        mainCamera.enabled = false;
        mapCamera.enabled = true;
    }
}
