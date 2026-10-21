using UnityEngine;

public class SkyboxChanger : MonoBehaviour
{
    public Material daySkybox;
    public Material nightSkybox;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T)) { // devkey T
            RenderSettings.skybox = daySkybox;
        }
        else if (Input.GetKeyDown(KeyCode.Y)) { //devkey Y
            RenderSettings.skybox = nightSkybox;
        }
    }
}
